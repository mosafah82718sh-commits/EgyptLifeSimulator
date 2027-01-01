extends Control
class_name SteeringWheel

signal steering_changed(value: float)
var dragging := false
var center := Vector2.ZERO
var value := 0.0
var radius := 86.0

func _ready() -> void:
    custom_minimum_size = Vector2(210, 210)
    mouse_filter = Control.MOUSE_FILTER_STOP

func _draw() -> void:
    center = size * 0.5
    draw_circle(center, radius, Color(0.04, 0.05, 0.07, 0.82))
    draw_arc(center, radius, 0.0, TAU, 72, Color(0.82, 0.85, 0.9), 9.0, true)
    draw_arc(center, radius - 13.0, 0.0, TAU, 72, Color(0.24, 0.29, 0.36), 3.0, true)
    var angle := value * 1.05
    var spoke_end := center + Vector2(sin(angle), -cos(angle)) * (radius - 18.0)
    draw_line(center, spoke_end, Color(0.9, 0.43, 0.13), 8.0, true)
    draw_circle(center, 13.0, Color(0.9, 0.43, 0.13))

func _gui_input(event: InputEvent) -> void:
    if event is InputEventScreenTouch:
        dragging = event.pressed
        if dragging:
            _update_steering(event.position)
        else:
            value = move_toward(value, 0.0, 0.15)
            steering_changed.emit(value)
            queue_redraw()
    elif event is InputEventScreenDrag and dragging:
        _update_steering(event.position)
    elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
        dragging = event.pressed
        if dragging:
            _update_steering(event.position)
        else:
            value = 0.0
            steering_changed.emit(value)
            queue_redraw()
    elif event is InputEventMouseMotion and dragging:
        _update_steering(event.position)

func _update_steering(point: Vector2) -> void:
    var delta := point - size * 0.5
    value = clampf(delta.x / radius, -1.0, 1.0)
    steering_changed.emit(value)
    queue_redraw()
