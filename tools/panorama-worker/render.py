"""Render the embedded room and camera in a private, per-job directory with Cycles."""
import math
import sys
import bpy
from mathutils import Vector

source, output = sys.argv[-2:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=source)
scene = bpy.context.scene
camera = next(obj for obj in scene.objects if obj.type == "CAMERA")
scene.camera = camera
camera.data.type = "PANO"
camera.data.panorama_type = "EQUIRECTANGULAR"
# glTF cameras face -Z in the plan. Blender's panoramic camera looks along its local -Z.
camera.rotation_euler = (math.pi / 2, 0, 0)
# Only the exporter supplies surface and fixture roles. Older packages use a soft fill.
def bounds(objects):
    """World-space bounds include the parent transforms of glTF groups."""
    points = [obj.matrix_world @ Vector(corner) for obj in objects if obj.type == "MESH" for corner in obj.bound_box]
    if not points:
        raise ValueError("No renderable room surfaces")
    return [Vector([f(v[i] for v in points) for i in range(3)]) for f in (min, max)]


def panel(name, position, direction, size, power, tint):
    """Aim a rectangular emitter into the room, or up at the ceiling for indirect light."""
    light = bpy.data.lights.new(name, "AREA")
    light.shape = "RECTANGLE"
    light.size, light.size_y = size
    light.energy, light.color = power, tint
    obj = bpy.data.objects.new(name, light)
    scene.collection.objects.link(obj)
    obj.location = position
    obj.rotation_euler = Vector(direction).to_track_quat("-Z", "Y").to_euler()


def finish(material, stone):
    """Keep the original paint or tile grid. Add subtle mineral grain in world units."""
    if not material or not material.use_nodes:
        return
    tree = material.node_tree
    shader = next((node for node in tree.nodes if node.type == "BSDF_PRINCIPLED"), None)
    if not shader:
        return
    sockets = shader.inputs
    base = sockets["Base Color"]
    coordinates = tree.nodes.new("ShaderNodeTexCoord")
    noise = tree.nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = 17 if stone else 5
    noise.inputs["Detail"].default_value = 6
    tree.links.new(coordinates.outputs["Object"], noise.inputs["Vector"])
    tone = tree.nodes.new("ShaderNodeMixRGB")
    tone.blend_type = "MULTIPLY"
    tone.inputs[0].default_value = .58 if stone else .32
    tone.inputs[1].default_value = base.default_value
    if base.links:
        tree.links.new(base.links[0].from_socket, tone.inputs[1])
    tree.links.new(noise.outputs["Fac"], tone.inputs[2])
    tree.links.new(tone.outputs[0], base)
    grain = tree.nodes.new("ShaderNodeTexNoise")
    grain.inputs["Scale"].default_value = 210 if stone else 135
    tree.links.new(coordinates.outputs["Object"], grain.inputs["Vector"])
    bump = tree.nodes.new("ShaderNodeBump")
    bump.inputs["Strength"].default_value = .24 if stone else .14
    bump.inputs["Distance"].default_value = .0008
    tree.links.new(grain.outputs["Fac"], bump.inputs["Height"])
    if sockets["Normal"].links:
        tree.links.new(sockets["Normal"].links[0].from_socket, bump.inputs["Normal"])
    tree.links.new(bump.outputs[0], sockets["Normal"])
    if stone:
        sockets["Roughness"].default_value = .4


def light_room():
    """Size the daylight budget by room area and distribute it across the real windows."""
    objects = list(scene.objects)
    floors = [o for o in objects if o.get("floor") and o.type == "MESH"]
    lo, hi = bounds(floors or objects)
    ceiling = bounds(objects)[1].z
    span = hi - lo
    area = max(2, min(120, span.x * span.y))
    sky = max(.12, min(1.3, float(floors[0].get("sky", 1)))) if floors else 1
    # Limit visible sky independently of diffuse daylight so dark rooms retain detail.
    reflectance = float(floors[0].get("wallLightness", .65)) if floors else .65
    daylight = min(1, sky) * (.22 + .78 * max(0, min(1, reflectance / .65)))
    windows = [o for o in objects if o.get("windowPane")][:16]
    for window in windows:
        # Blender converts glTF's inward local +Z to -Y. Keep the emitter inside the wall.
        axis = window.matrix_world.to_quaternion() @ Vector((0, -1, 0))
        panes = [o for o in window.children_recursive if o.type == "MESH" and o.active_material
                 and o.active_material.use_nodes and any(n.type == "BSDF_PRINCIPLED" and
                 n.inputs["Emission Strength"].default_value > 0 for n in o.active_material.node_tree.nodes)]
        lower, upper = bounds(panes or [window, *window.children_recursive])
        size = upper - lower
        width, height = max(.2, math.hypot(size.x, size.y)), max(.2, size.z)
        power = min(170 * width * height, 15 * area / len(windows)) * sky * (.64 + .36 * daylight)
        panel("Sky", (upper + lower) / 2 + axis * .1, axis + Vector((0, 0, -.2)),
              (width, height), power, (.86, .94, 1))
        for pane in panes:
            for node in pane.active_material.node_tree.nodes:
                if node.type == "BSDF_PRINCIPLED":
                    node.inputs["Emission Strength"].default_value = .04 + 3.6 * daylight ** 1.6
                    node.inputs["Base Color"].default_value = (.58 * daylight, .76 * daylight, daylight, 1)
    # The camera is guaranteed inside the footprint even on L-shaped plans.
    center = (hi + lo) / 2
    center = center.lerp(camera.matrix_world.translation, .25)
    center.z = ceiling - .55
    bounce = 5 if windows else 8
    panel("Ceiling bounce", center, (0, 0, 1), (.65 * span.x, .55 * span.y),
          area * bounce, (1, .94, .84))
    panel("Diffuse fill", center, (0, 0, -1), (.55 * span.x, .5 * span.y),
          area * (1.5 if windows else 4), (1, .91, .79))
    for lamp in [o for o in objects if o.get("pendant")][:12]:
        low, high = bounds([lamp, *lamp.children_recursive])
        point = (low + high) / 2
        point.z = low.z - .015
        panel("Pendant", point, (0, 0, -1), (.24, .24), 6, (1, .76, .52))


light_room()
treated = set()
for obj in list(scene.objects):
    if obj.type == "MESH" and (obj.get("plaster") or obj.get("stone")):
        if obj.active_material not in treated:
            finish(obj.active_material, bool(obj.get("stone")))
            treated.add(obj.active_material)
scene.view_settings.look = "AgX - Medium High Contrast"
scene.view_settings.exposure = -.45

scene.render.engine = "CYCLES"
devices = bpy.context.preferences.addons["cycles"].preferences
devices.compute_device_type = "OPTIX"
devices.refresh_devices()
if not any(d.type == "OPTIX" for d in devices.devices):
    raise RuntimeError("The panorama worker requires an OptiX GPU")
for device in devices.devices:
    device.use = device.type == "OPTIX"
scene.cycles.device = "GPU"
scene.cycles.samples = 16
scene.cycles.use_denoising = True
scene.cycles.max_bounces = 6
scene.render.resolution_x, scene.render.resolution_y = 4096, 2048
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = "JPEG"
scene.render.image_settings.quality = 96
scene.render.filepath = output
bpy.ops.render.render(write_still=True)
