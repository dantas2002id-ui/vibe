import bpy
from mathutils import Matrix
from math import radians
from statistics import median
obj=max((o for o in bpy.context.scene.objects if o.type=='MESH'),key=lambda o:len(o.data.vertices))
rig=obj.find_armature()
rig.animation_data_clear()
for p in rig.pose.bones:p.matrix_basis=Matrix.Identity(4)
for name,axis,angle in [('LeftForeArm','Z',-105),('LeftLeg','X',110),('LeftArm','Y',75)]:
    p=rig.pose.bones['mixamorig:'+name]
    if obj.data.shape_keys:
        for key in obj.data.shape_keys.key_blocks:key.value=1 if key.name==name else 0
    center=p.bone.head_local
    faces=[f for f in obj.data.polygons if (f.center-center).length<.095 and f.area>1e-9]
    rot=p.bone.matrix_local.to_3x3()
    p.matrix_basis=(rot.inverted()@Matrix.Rotation(radians(angle),3,axis)@rot).to_4x4()
    bpy.context.view_layer.update()
    deform=obj.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    ratios=sorted(deform.polygons[f.index].area/f.area for f in faces)
    print('BEND',name,len(faces),round(ratios[len(faces)//10],3),round(median(ratios),3),round(ratios[9*len(faces)//10],3))
    p.matrix_basis=Matrix.Identity(4)

