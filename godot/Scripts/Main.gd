extends Node3D

@onready var car: CarController = $Car
@onready var wheel: SteeringWheel = $HUD/SteeringWheel
@onready var speed_label: Label = $HUD/SpeedLabel
@onready var mode_button: Button = $HUD/ModeButton
@onready var throttle_button: Button = $HUD/ThrottleButton
@onready var brake_button: Button = $HUD/BrakeButton

var tilt_mode := false
var tilt_steering := 0.0
var tilt_center := 0.0
var throttle_pressed := false
var brake_pressed := false

func _ready() -> void:
    _build_egypt_street()
    _build_car_details()
    wheel.steering_changed.connect(_on_wheel_steering)
    mode_button.pressed.connect(_toggle_mode)
    throttle_button.button_down.connect(func(): throttle_pressed = true)
    throttle_button.button_up.connect(func(): throttle_pressed = false)
    brake_button.button_down.connect(func(): brake_pressed = true)
    brake_button.button_up.connect(func(): brake_pressed = false)
    tilt_center = Input.get_accelerometer().x

func _process(_delta: float) -> void:
    if tilt_mode:
        tilt_steering = clampf((Input.get_accelerometer().x - tilt_center) * 2.0, -1.0, 1.0)
        car.steering = tilt_steering
        wheel.modulate.a = 0.42
    else:
        wheel.modulate.a = 1.0
        car.steering = wheel.value
    car.throttle = 1.0 if throttle_pressed else (-1.0 if brake_pressed else 0.0)
    speed_label.text = "%03d km/h" % int(absf(car.speed) * 3.6)

func _on_wheel_steering(value: float) -> void:
    if not tilt_mode:
        car.steering = value

func _toggle_mode() -> void:
    tilt_mode = not tilt_mode
    if tilt_mode:
        tilt_center = Input.get_accelerometer().x
    mode_button.text = "التحكم: ميل الهاتف" if tilt_mode else "التحكم: الطارة"

func _build_egypt_street() -> void:
    var asphalt := _material(Color(0.105, 0.11, 0.115))
    var pavement := _material(Color(0.58, 0.54, 0.46))
    var sand := _material(Color(0.53, 0.43, 0.30))
    var concrete := _material(Color(0.66, 0.61, 0.51))
    var glass := _material(Color(0.10, 0.20, 0.25))
    var shop_sign := _material(Color(0.46, 0.15, 0.045))
    _box("Asphalt road", Vector3(0, -0.48, 0), Vector3(24, 0.25, 500), asphalt)
    _box("Left pavement", Vector3(-15.5, -0.30, 0), Vector3(7, 0.42, 500), pavement)
    _box("Right pavement", Vector3(15.5, -0.30, 0), Vector3(7, 0.42, 500), pavement)
    _box("Left sandy verge", Vector3(-24, -0.38, 0), Vector3(10, 0.35, 500), sand)
    _box("Right sandy verge", Vector3(24, -0.38, 0), Vector3(10, 0.35, 500), sand)
    var lane_paint := _material(Color(0.88, 0.78, 0.52))
    for z in range(-240, 250, 14):
        _box("Broken lane marking", Vector3(0, -0.335, z), Vector3(0.16, 0.025, 5.5), lane_paint)

    var facade_colors := [Color(0.68, 0.57, 0.43), Color(0.72, 0.66, 0.54), Color(0.58, 0.52, 0.43), Color(0.76, 0.69, 0.57)]
    for block in range(7):
        var z := -210.0 + float(block) * 62.0
        for side in [-1.0, 1.0]:
            var wall := _material(facade_colors[(block + int(side)) % facade_colors.size()])
            var x := side * 28.0
            _box("Egyptian apartment block", Vector3(x, 5.0, z), Vector3(11, 11, 34), wall)
            for floor in range(1, 5):
                for wi in range(3):
                    var wz := z - 11.0 + float(wi) * 10.5
                    _box("Apartment window", Vector3(side * 22.43, float(floor) * 2.0 + 0.3, wz), Vector3(0.08, 1.15, 1.65), glass)
                    _box("Window sill", Vector3(side * 22.34, float(floor) * 2.0 - 0.32, wz), Vector3(0.32, 0.12, 1.9), concrete)
                _box("Balcony slab", Vector3(side * 22.15, float(floor) * 2.0 - 0.55, z + 5.5), Vector3(0.75, 0.13, 5.2), concrete)
            _box("Shop sign", Vector3(side * 22.2, 1.0, z - 13.0), Vector3(0.22, 1.25, 7.0), shop_sign)
            _palm(Vector3(side * 17.2, -0.08, z + 20.0), concrete)
            _street_lamp(Vector3(side * 18.0, -0.05, z - 20.0), concrete)

func _material(color: Color) -> StandardMaterial3D:
    var material := StandardMaterial3D.new()
    material.albedo_color = color
    material.roughness = 0.92
    return material

func _box(label: String, pos: Vector3, dimensions: Vector3, material: Material) -> MeshInstance3D:
    var instance := MeshInstance3D.new()
    instance.name = label
    var mesh := BoxMesh.new()
    mesh.size = dimensions
    instance.mesh = mesh
    instance.material_override = material
    instance.position = pos
    add_child(instance)
    return instance

func _palm(pos: Vector3, trunk_material: Material) -> void:
    var trunk := MeshInstance3D.new()
    var trunk_mesh := CylinderMesh.new()
    trunk_mesh.top_radius = 0.18
    trunk_mesh.bottom_radius = 0.28
    trunk_mesh.height = 4.2
    trunk.mesh = trunk_mesh
    trunk.material_override = trunk_material
    trunk.position = pos + Vector3(0, 2.0, 0)
    add_child(trunk)
    var leaves_material := _material(Color(0.12, 0.25, 0.10))
    for leaf in range(7):
        var frond := MeshInstance3D.new()
        var frond_mesh := BoxMesh.new()
        frond_mesh.size = Vector3(0.22, 0.12, 3.2)
        frond.mesh = frond_mesh
        frond.material_override = leaves_material
        frond.position = pos + Vector3(0, 4.0, 0)
        frond.rotation.y = TAU * float(leaf) / 7.0
        frond.rotation.x = -0.24
        add_child(frond)

func _street_lamp(pos: Vector3, pole_material: Material) -> void:
    var pole := MeshInstance3D.new()
    var pole_mesh := CylinderMesh.new()
    pole_mesh.top_radius = 0.055
    pole_mesh.bottom_radius = 0.09
    pole_mesh.height = 5.5
    pole.mesh = pole_mesh
    pole.material_override = pole_material
    pole.position = pos + Vector3(0, 2.7, 0)
    add_child(pole)
    var lamp := MeshInstance3D.new()
    var lamp_mesh := BoxMesh.new()
    lamp_mesh.size = Vector3(0.5, 0.18, 0.35)
    lamp.mesh = lamp_mesh
    var lamp_material := StandardMaterial3D.new()
    lamp_material.albedo_color = Color(0.95, 0.78, 0.48)
    lamp_material.emission_enabled = true
    lamp_material.emission = Color(0.8, 0.48, 0.2)
    lamp.material_override = lamp_material
    lamp.position = pos + Vector3(0, 5.45, 0)
    add_child(lamp)

func _build_car_details() -> void:
    var glass := _material(Color(0.045, 0.12, 0.17))
    var cabin := MeshInstance3D.new()
    var cabin_mesh := BoxMesh.new()
    cabin_mesh.size = Vector3(1.52, 0.58, 1.9)
    cabin.mesh = cabin_mesh
    cabin.material_override = glass
    cabin.position = Vector3(0, 0.58, -0.12)
    $Car.add_child(cabin)
    var rubber := _material(Color(0.025, 0.028, 0.03))
    for x in [-0.98, 0.98]:
        for z in [-1.28, 1.28]:
            var wheel_mesh := CylinderMesh.new()
            wheel_mesh.top_radius = 0.36
            wheel_mesh.bottom_radius = 0.36
            wheel_mesh.height = 0.22
            var wheel_node := MeshInstance3D.new()
            wheel_node.mesh = wheel_mesh
            wheel_node.material_override = rubber
            wheel_node.position = Vector3(x, -0.2, z)
            wheel_node.rotation.z = PI / 2.0
            $Car.add_child(wheel_node)
    var headlamp_material := StandardMaterial3D.new()
    headlamp_material.albedo_color = Color(1.0, 0.86, 0.55)
    headlamp_material.emission_enabled = true
    headlamp_material.emission = Color(0.7, 0.55, 0.28)
    for x in [-0.66, 0.66]:
        var headlamp := MeshInstance3D.new()
        var lamp_mesh := BoxMesh.new()
        lamp_mesh.size = Vector3(0.38, 0.2, 0.08)
        headlamp.mesh = lamp_mesh
        headlamp.material_override = headlamp_material
        headlamp.position = Vector3(x, 0.02, -2.02)
        $Car.add_child(headlamp)
