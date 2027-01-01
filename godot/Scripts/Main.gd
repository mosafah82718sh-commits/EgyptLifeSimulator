extends Node3D

@onready var car: CarController = $Car
@onready var wheel: SteeringWheel = $HUD/SteeringWheel
@onready var speed_label: Label = $HUD/SpeedLabel
@onready var mode_button: Button = $HUD/ModeButton
@onready var throttle_button: Button = $HUD/ThrottleButton
@onready var brake_button: Button = $HUD/BrakeButton
var tilt_mode := false
var tilt_steering := 0.0
var throttle_pressed := false
var brake_pressed := false

func _ready() -> void:
    wheel.steering_changed.connect(_on_wheel_steering)
    mode_button.pressed.connect(_toggle_mode)
    throttle_button.button_down.connect(func(): throttle_pressed = true)
    throttle_button.button_up.connect(func(): throttle_pressed = false)
    brake_button.button_down.connect(func(): brake_pressed = true)
    brake_button.button_up.connect(func(): brake_pressed = false)

func _process(_delta: float) -> void:
    if tilt_mode:
        tilt_steering = clampf(Input.get_accelerometer().x * 1.8, -1.0, 1.0)
        car.steering = tilt_steering
        wheel.modulate.a = 0.45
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
    mode_button.text = "التحكم: ميل الهاتف" if tilt_mode else "التحكم: الطارة"
