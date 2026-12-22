using Godot;

public partial class movimiento_empanada : RigidBody2D
{
	private bool dragging = false;
	private Vector2 offset;

	public override void _Ready()
	{
		GD.Print("Script cargado");

		// En los cuerpos físicos viene desactivado por defecto
		InputPickable = true;
	}

	// Detecta el mouse SOBRE la empanada
	public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
	{
		GD.Print("Mouse sobre la empanada");

		if (@event is InputEventMouseButton mouseButton
			&& mouseButton.ButtonIndex == MouseButton.Left
			&& mouseButton.Pressed)
		{
			dragging = true;
			offset = GlobalPosition - GetGlobalMousePosition();
			Freeze = true;
		}
	}

	// Detecta cuando sueltas el clic
	public override void _Input(InputEvent @event)
	{
		if (dragging
			&& @event is InputEventMouseButton mouseButton
			&& mouseButton.ButtonIndex == MouseButton.Left
			&& !mouseButton.Pressed)
		{
			dragging = false;
			LinearVelocity = Vector2.Zero;
			AngularVelocity = 0;
			Freeze = false;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (dragging)
		{
			GlobalPosition = GetGlobalMousePosition() + offset;
		}
	}
}
