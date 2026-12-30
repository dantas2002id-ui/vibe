# Called from Build.py after neutralizing the bind pose. Units are metres.
import bmesh,random
random.seed(23)
def sat(x):return min(1,max(0,x))
names={g.index:g.name for g in body.vertex_groups if g.name in rig.data.bones}
adj=[[] for v in body.data.vertices]
for e in body.data.edges:
    i,j=e.vertices
    adj[i].append(j);adj[j].append(i)
weights=[{g.group:g.weight for g in v.groups if g.group in names and g.weight>1e-5} for v in body.data.vertices]
changed=0
for v in body.data.vertices:
    x,y,z=v.co
    w=weights[v.index].copy()
    # Only smooth within local hinge rings. Avoid bleeding across nearby surfaces.
    t=max(sat(1-abs(abs(x)-.410)/.069)*sat((z-1.19)*20),
          sat(1-abs(z-.472)/.082),sat(1-abs(abs(x)-.176)/.08)*sat((z-1.17)*15))
    if t and adj[v.index]:
        for k in w:w[k]*=1-.48*t
        for j in adj[v.index]:
            for k,value in weights[j].items():w[k]=w.get(k,0)+value*.48*t/len(adj[v.index])
        changed+=1
    best=sorted(w,key=w.get,reverse=True)[:4]
    total=sum(w[k] for k in best)
    assert total>0
    for k in weights[v.index]:body.vertex_groups[k].remove([v.index])
    for k in best:body.vertex_groups[k].add([v.index],w[k]/total,'REPLACE')
    # Ease the fit at thigh, ankle and torso; keep the underlying surface connected.
    if .17<z<.88:v.co+=v.normal*(.006+.004*sin(44*z+7*x))
    if .9<z<1.31 and abs(x)<.16:v.co+=v.normal*.005
    if 1.12<z<1.27 and y<-.09 and abs(x)<.16:v.co.y=max(v.co.y,-.108-.02*sat(1-abs(z-1.195)*12))
    if z<.085:
        v.co.x=.101*(1 if x>0 else -1)+.73*(x-.101*(1 if x>0 else -1))
        v.co.y*=.84
print('WEIGHTS',changed,max(len([g for g in v.groups if g.group in names]) for v in body.data.vertices))
body.name='Wayfarer'
body.data.materials.clear()
def mat(label):
    return bpy.data.materials.get(label) or bpy.data.materials.new(label)
for label in ['Hemp','Hide','Boot','Skin']:body.data.materials.append(mat(label))
for f in body.data.polygons:
    x,y,z=f.center
    f.material_index=3 if z>1.35 or (abs(x)>.408 and z>1.15) else 2 if z<.276 else 1 if z<.919 else 0
    f.use_smooth=True
parts=[]
def garment(name,label,condition,thick):
    obj=body.copy();obj.data=body.data.copy()
    b.collection.objects.link(obj);obj.name=name
    bm=bmesh.new();bm.from_mesh(obj.data)
    bmesh.ops.delete(bm,geom=[f for f in bm.faces if not condition(*f.calc_center_median())],context='FACES')
    if name=="Jerkin":
        for _ in range(9):
            region=[v for v in bm.verts if 1.085<v.co.z<1.27 and v.co.y<-.05 and not v.is_boundary]
            bmesh.ops.smooth_vert(bm,verts=region,factor=.72,use_axis_x=True,use_axis_y=True,use_axis_z=True)
            for v in region:v.co.y=min(-.119,v.co.y)
    bm.normal_update()
    for v in bm.verts:v.co+=v.normal*thick
    for f in bm.faces:f.material_index=0
    for i in range(3):
        pts=[v for v in bm.verts if v.is_boundary]
        for v in pts:
            nbr=[e.other_vert(v).co for e in v.link_edges if e.is_boundary]
            if nbr:v.co=v.co.lerp(sum(nbr,Vector())/len(nbr),.42)
    bm.to_mesh(obj.data);bm.free()
    obj.data.materials.clear();obj.data.materials.append(mat(label))
    select(obj)
    mod=obj.modifiers.new('Hem','SOLIDIFY');mod.thickness=.004
    bpy.ops.object.modifier_move_to_index(modifier=mod.name,index=0)
    bpy.ops.object.modifier_apply(modifier=mod.name)
    parts.append(obj)
garment('Jerkin','Chestnut',lambda x,y,z:.91<z<1.365 and abs(x)<.164 and (y>-.06 or abs(x)>.012+max(0,z-1.15)*.32),.014)
garment('Sash','Moss',lambda x,y,z:.875<z<.966+.14*x,.024)
garment('Cuffs','Hemp',lambda x,y,z:.322<abs(x)<.407 and z>1.13,.012)
garment('Gaiters','Boot',lambda x,y,z:.09<z<.30,.012)
garment('Pauldron','Bronze',lambda x,y,z:.134<x<.258 and z>1.305,.024)
# Elliptic sweeps along hand-authored guide curves, attached to a single bone.
def sweep(name,label,curves,parent):
    verts=[];faces=[]
    for path in curves:
        base=len(verts)
        previous=None
        for i,(x,y,z,w,d) in enumerate(path):
            tangent=(Vector(path[min(i+1,len(path)-1)][:3])-Vector(path[max(0,i-1)][:3])).normalized()
            axis=tangent.cross(Vector((0,0,1)) if abs(tangent.z)<.9 else Vector((0,1,0))).normalized()
            if previous is not None:axis=(previous-tangent*previous.dot(tangent)).normalized()
            previous=axis
            up=tangent.cross(axis)
            for j in range(10):
                a=j*pi/5
                verts.append(Vector((x,y,z))+axis*(cos(a)*w)+up*(sin(a)*d))
                if i:
                    k=base+10*i+j;l=base+10*i+(j+1)%10
                    faces.append((k-10,l-10,l,k))
    data=bpy.data.meshes.new(name);data.from_pydata(verts,[],faces)
    obj=bpy.data.objects.new(name,data);b.collection.objects.link(obj)
    obj.data.materials.append(mat(label))
    for f in data.polygons:f.use_smooth=True
    obj.vertex_groups.new(name='mixamorig:'+parent).add(list(range(len(verts))),1,'REPLACE')
    obj.modifiers.new('Skin','ARMATURE').object=rig
    parts.append(obj)
# Scalp and broken, swept locks. Individual tips cross the hairline.
garment('Crown','Umber',lambda x,y,z:z>1.56-.12*sat((y+.112)*7)-.038*sat((abs(x)-.05)*40),.009)
locks=[]
for i in range(24):
    t=i/11.5-1
    x=t*.073
    drop=t*t*.045
    v=random.uniform(-.01,.013)
    locks.append([(x-.028,-.135+.038*t*t,1.57-drop+v,.001,.001),
                  (x-.019,-.14+.03*t*t,1.602-drop+v,.016,.012),
                  (x+.012,-.105,1.626-drop+v,.022,.022),
                  (x+.019,-.046,1.645-drop+v,.027,.019),
                  (x+.007,.025,1.625-drop+v,.024,.024),
                  (x,.052,1.547-drop+v,.018,.014),
                  (x*.83,.052,1.447+v,.001,.001)])
for i in range(12):
    x=random.uniform(-.063,.046)
    v=random.uniform(-.01,.011)
    locks.append([(x-.023,-.161+abs(x)*.38,1.538+v+abs(x)*.3,.0003,.001),
                  (x-.031,-.156+abs(x)*.31,1.58+v,.011,.009),
                  (x,-.148+abs(x)*.23,1.608+v,.019,.014),
                  (x+.039,-.096,1.646+v,.023,.018),
                  (x+.042,-.039,1.664+v,.013,.01),
                  (x+.020,.008,1.651+v,.001,.001)])
sweep('Hair','Umber',locks,'Head')
for sign in [1,-1]:
    side=[]
    for i in range(9):
        y=-.102+i*.014
        side.append([(.079*sign,y+.053,1.49+random.uniform(-.02,.044),.001,.001),
                     (.077*sign,y+.02,1.555,.016,.011),
                     (.066*sign,y-.007,1.594,.018,.012),
                     (.038*sign,y-.006,1.623,.004,.003)])
    sweep('Temple','Umber',side,'Head')
for sign,side in [(1,'Left'),(-1,'Right')]:
    x=.029*sign
    sweep('Brow'+side,'Umber',[[(sign*.009,-.148,1.542,.001,.001),(x,-.146,1.548,.005,.004),(sign*.053,-.129,1.545,.001,.001)]],'Head')
    for label,depth,w,h in [('Ivory',-.144,.013,.005),('Iris',-.147,.004,.004)]:
        sweep(label+side,label,[[(x,-.132,1.529,.001,.001),(x,depth+.003,1.529,w,h),(x,depth,1.529,.0005,.0005)]],side+'Eye')
select(rig)
for obj in parts+[body]:obj.select_set(True)
# Each boot has a shaped last, with a broader forefoot, toe cap and flat outsole.
for sign,side in [(1,'Left'),(-1,'Right')]:
    for sole in [True,False]:
        pts=[];faces=[]
        for i,(y,w,h) in enumerate([(.077,.009,.08),(.058,.048,.138),(.012,.061,.165),(-.045,.059,.132),(-.104,.063,.083),(-.164,.064,.065),(-.204,.05,.051),(-.218,.007,.038)]):
            for j in range(16):
                t=2*pi*j/16
                x=sign*(.101-.008*i/7)+w*cos(t)*(1.06 if sole else 1)
                z=(-.026+.009*max(0,i-5)+.012*sin(t)) if sole else -.023+(h+.023)*max(0,.28+.72*sin(t))
                pts.append((x,y,z))
                if i:
                    a=16*i+j;end=16*i+(j+1)%16
                    faces.append((a-16,end-16,end,a))
        faces.extend([tuple(reversed(range(16))),tuple(range(112,128))])
        mesh=bpy.data.meshes.new('Last');mesh.from_pydata(pts,[],faces)
        obj=bpy.data.objects.new(('Sole' if sole else 'Boot')+side,mesh);b.collection.objects.link(obj)
        mesh.materials.append(mat('Umber' if sole else 'Boot'))
        for f in mesh.polygons:f.use_smooth=True
        obj.vertex_groups.new(name='mixamorig:'+side+'Foot').add(list(range(len(pts))),1,'REPLACE')
        obj.modifiers.new('Skin','ARMATURE').object=rig
        parts.append(obj);obj.select_set(True)
for obj in parts:
    if obj.name.startswith(('Hair','Iris','Ivory','Sash')):
        obj.shape_key_add(name='Basis')
        key=obj.shape_key_add(name='Flex')
        for p in key.data:
            x,y,z=p.co
            if obj.name.startswith('Hair'):
                p.co.y+=.023*sat((1.55-z)*10)
                p.co.x+=.008*sat((z-1.58)*10)
            elif obj.name.startswith('Sash'):p.co.y+=.01*sat((.94-z)*18)
            else:p.co.z=1.529+(z-1.529)*.02
select(rig)
for obj in parts+[body]:obj.select_set(True)


# Relax local edge strain in a reference bend and map the displacement back to bind space.
for obj in [body]+[o for o in parts if o.name in ['Cuffs','Jerkin','Pauldron']]:
    obj.shape_key_add(name='Basis')
    for side in ['Left','Right']:
        for limb,axis,angle in [('ForeArm','Z',-105 if side=='Left' else 105),('Leg','X',110),('Arm','Y',75 if side=='Left' else -75)]:
            if obj!=body and limb!=('ForeArm' if obj.name=='Cuffs' else 'Arm'):continue
            if obj.name=='Pauldron' and side=='Right':continue
            joint=rig.data.bones['mixamorig:'+side+limb]
            c=joint.head_local
            k=obj.shape_key_add(name=side+limb)
            R=Matrix.Rotation(radians(angle),3,axis)
            I=Matrix.Identity(3)
            vg=obj.vertex_groups['mixamorig:'+side+limb].index
            orig={};pose={};inv={};fall={}
            for v in obj.data.vertices:
                if (v.co-c).length>.155:continue
                w=sum(g.weight for g in v.groups if g.group==vg)
                m=I*(1-w)+R*w
                orig[v.index]=v.co.copy()
                pose[v.index]=c+m@(v.co-c)
                inv[v.index]=m.inverted()
                fall[v.index]=sat((.135-(v.co-c).length)/.062)
            rest={i:p.copy() for i,p in pose.items()}
            edges=[(a,b,(orig[a]-orig[b]).length) for a,b in (tuple(e.vertices) for e in obj.data.edges) if a in pose and b in pose]
            for _ in range(18):
                delta={i:Vector() for i in pose}
                for i,j,d in edges:
                    vec=pose[i]-pose[j]
                    step=.135*vec*(d/max(vec.length,.000001)-1)
                    delta[i]+=step;delta[j]-=step
                for i in pose:pose[i]+=fall[i]*delta[i]+.035*(rest[i]-pose[i])
            for i in pose:
                disp=inv[i]@(pose[i]-rest[i])
                k.data[i].co+=disp*min(1,.016/max(disp.length,.00001))



