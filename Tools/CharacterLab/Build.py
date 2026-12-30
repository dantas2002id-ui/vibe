import bpy,os,math,pathlib
from mathutils import Vector
root=pathlib.Path(__file__).resolve().parents[2]
b=bpy.context
for mod in ['rigify','io_scene_fbx','io_scene_gltf2','bl_ext.user_default.mpfb']:
    if mod not in b.preferences.addons: bpy.ops.preferences.addon_enable(module=mod)
    assert mod in b.preferences.addons,mod
from bl_ext.user_default.mpfb.services import HumanService
cp=b.preferences.addons['cycles'].preferences
for backend in ['OPTIX','CUDA']:
    cp.compute_device_type=backend
    cp.refresh_devices()
    if any(d.type==backend for d in cp.devices):
        for d in cp.devices:d.use=d.type==backend
        print('GPU',backend,[d.name for d in cp.devices if d.use])
        b.scene.cycles.device='GPU'
        break
bpy.ops.wm.save_userpref()
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()
from bl_ext.user_default.mpfb.services import TargetService
params=TargetService.get_default_macro_info_dict()
params.update(gender=1.0,muscle=.65,age=.42)
body=HumanService.create_human(macro_detail_dict=params)
HumanService.add_builtin_rig(body,'mixamo_unity')
rig=body.find_armature()
print('RIG',[x.name for x in rig.data.bones][:32])
print('BODY',body.dimensions,body.location,[(x.name,x.type) for x in body.modifiers],len(body.data.vertices))
from mathutils import Matrix
from math import sin,cos,pi,radians
def bone(name): return rig.pose.bones['mixamorig:'+name]
def rotate(name,axis,degrees):
    p=bone(name)
    m=p.bone.matrix_local.to_3x3()
    p.rotation_quaternion=(m.inverted() @ Matrix.Rotation(radians(degrees),3,axis) @ m).to_quaternion()
def select(obj):
    bpy.ops.object.select_all(action='DESELECT')
    obj.select_set(True)
    b.view_layer.objects.active=obj
select(body)
if body.data.shape_keys:bpy.ops.object.shape_key_remove(all=True,apply_mix=True)
bpy.ops.object.modifier_move_to_index(modifier="Hide helpers",index=0)
bpy.ops.object.modifier_apply(modifier="Hide helpers")
for side in ['Left','Right']:
    print(side,[(n,tuple(round(t,3) for t in bone(side+n).vector)) for n in ['Arm','ForeArm','UpLeg','Leg']])
print('geometry',len(body.data.vertices),len(body.data.uv_layers),body.dimensions)
# Normalize the deformation skeleton to a T pose before baking the clips.
for side,sign in [('Left',1),('Right',-1)]:
    for n in ['Arm','ForeArm','Hand','UpLeg','Leg']:
        p=bone(side+n)
        v=Vector((0,0,-1) if 'Leg' in n else (sign,0,0))
        m=p.matrix.copy()
        q=p.vector.rotation_difference(v)
        p.matrix=Matrix.LocRotScale(m.translation,q @ m.to_quaternion(),m.to_scale())
        b.view_layer.update()
bpy.ops.object.modifier_apply(modifier='Armature')
select(rig)
bpy.ops.object.mode_set(mode='POSE')
bpy.ops.pose.armature_apply()
bpy.ops.object.mode_set(mode='OBJECT')
body.modifiers.new('Skin','ARMATURE').object=rig
body.data.materials.clear()
for label,color in [('Canvas',(.055,.13,.17)),('Leather',(.068,.032,.017)),('Brass',(.54,.26,.068)),('Porcelain',(.54,.47,.36))]:
    mat=bpy.data.materials.new(label)
    mat.diffuse_color=(*color,1)
    body.data.materials.append(mat)
height=body.dimensions.z
for f in body.data.polygons:
    x,y,z=f.center
    h=z/height
    f.material_index=3 if h>.87 else 2 if .555<h<.577 or .827<h<.842 else 1 if h<.17 or h<.55 or abs(x)>.61 else 0
    f.use_smooth=True
print("SLOTS",list(dict.fromkeys(f.material_index for f in body.data.polygons)))
select(rig)
body.select_set(True)
s=b.scene
s.render.fps=30
s.frame_start=1
s.frame_end=169
for p in rig.pose.bones:p.rotation_mode='QUATERNION'
for start,count,power in [(1,60,0),(62,32,1),(95,20,1.65),(116,53,.52)]:
    for i in range(count+1):
        a=i*2*pi/count
        turn=20*sin(a) if start==116 else 0
        rotate('Hips','Z',5*power*sin(a))
        rotate('Spine','X',2+power**3*2+1.2*sin(a))
        rotate('Spine1','Z',turn-10*power*sin(a))
        rotate('Head','Z',turn*.35+4*power*sin(a))
        for side,sign in [('Left',1),('Right',-1)]:
            phase=a if sign==1 else a+pi
            swing=sin(phase)*power
            bend=power*max(0,cos(phase))**2
            rotate(side+'UpLeg','X',-4-23*swing-12*bend)
            rotate(side+'Leg','X',7+40*bend+6*max(0,swing))
            rotate(side+'Foot','X',-3-13*bend)
            rotate(side+'Arm','Y',sign*(78-2*power+sin(a)))
            p=bone(side+'Arm')
            m=p.bone.matrix_local.to_3x3()
            p.rotation_quaternion=(m.inverted() @ Matrix.Rotation(radians(15*swing+7*power),3,'X') @ m).to_quaternion() @ p.rotation_quaternion
            rotate(side+'ForeArm','Z',-sign*(12+20*power**2-6*swing))
        for p in rig.pose.bones:
            if p.rotation_mode!='QUATERNION':raise RuntimeError(p.name)
            p.keyframe_insert('rotation_quaternion',frame=start+i)
s.frame_set(1)
out=root/'Assets'/'CharacterLab'
out.mkdir(exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Library'/'Lab.blend'))
bpy.ops.export_scene.fbx(filepath=str(out/'Lab.fbx'),use_selection=True,add_leaf_bones=False,bake_anim_use_all_actions=False,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0,axis_forward='-Z',axis_up='Y',use_custom_props=False)
print('FBX OK')


