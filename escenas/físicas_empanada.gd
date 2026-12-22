extends RigidBody2D

var dragging := false
var offset := Vector2.ZERO
var velocidad := Vector2.ZERO

func _input(event):
	if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		if event.pressed and global_position.distance_to(get_global_mouse_position()) < 100:
			dragging = true
			offset = global_position - get_global_mouse_position()
			velocidad = Vector2.ZERO
			freeze = true
		elif not event.pressed and dragging:
			dragging = false
			freeze = false
			linear_velocity = velocidad # aquí sale disparada

func _physics_process(delta):
	if dragging:
		var nueva = get_global_mouse_position() + offset
		velocidad = (nueva - global_position) / delta
		global_position = nueva
	
