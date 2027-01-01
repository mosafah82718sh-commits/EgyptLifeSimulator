extends CharacterBody3D
class_name CarController

@export var acceleration := 18.0
@export var reverse_acceleration := 9.0
@export var max_speed := 34.0
@export var steering_rate := 1.7
@export var drag := 7.0
var throttle := 0.0
var steering := 0.0
var speed := 0.0

func _physics_process(delta: float) -> void:
    var target_speed := max_speed * throttle if throttle >= 0.0 else reverse_acceleration * throttle
    speed = move_toward(speed, target_speed, acceleration * delta)
    if absf(throttle) < 0.01:
        speed = move_toward(speed, 0.0, drag * delta)
    var steer_factor := clampf(absf(speed) / 7.0, 0.0, 1.0)
    rotate_y(-steering * steering_rate * steer_factor * delta)
    var forward := -global_transform.basis.z
    velocity.x = forward.x * speed
    velocity.z = forward.z * speed
    velocity.y -= 24.0 * delta
    move_and_slide()
