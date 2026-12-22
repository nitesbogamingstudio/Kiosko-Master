extends RigidBody2D

var dragging := false

func _ready():
	print("Script cargado en: ", name)

func _input(event):
	if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		var distancia = global_position.distance_to(get_global_mouse_position())
		print("Clic a distancia: ", distancia)
		if event.pressed and distancia < 100:
			dragging = true
			freeze = true
		elif not event.pressed:
			dragging = false
			freeze = false

func _physics_process(_delta):
	if dragging:
		global_position = get_global_mouse_position()
