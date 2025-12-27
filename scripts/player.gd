extends CharacterBody2D

@export var SPEED: float = 300.0
@export var JUMP_VELOCITY: float = -400.0
@export var push_impulse: float = 250
@export var enable_gravity: bool = true

var current_gravity = Vector2(0.0, 0.0)

func _gravity_check():
	if enable_gravity:
		current_gravity = get_gravity()
	else:
		current_gravity = Vector2(0.0, 0.0)

func handle_movement(delta: float):
	_gravity_check()
	# Add the gravity.
	if not is_on_floor():
		velocity += current_gravity * delta

	# Handle jump.
	if Input.is_action_just_pressed("up") and is_on_floor():
		velocity.y = JUMP_VELOCITY

	# Get the input direction and handle the movement/deceleration.
	var direction := Input.get_axis("left", "right")
	if direction:
		velocity.x = direction * SPEED
	else:
		velocity.x = move_toward(velocity.x, 0, SPEED)

	move_and_slide()

func handle_pushing():
	for i in get_slide_collision_count():
		var collision = get_slide_collision(i)
		var collider = collision.get_collider()
		if collider is RigidBody2D:
			# Direction to push the body
			var push_dir = -collision.get_normal()
			
			# Optional: only push horizontally / prevent downward impulse
			if push_dir.y > 0:
				continue
			push_dir = push_dir.normalized()
			
			collider.apply_impulse(push_dir * push_impulse)

func _physics_process(delta: float) -> void:
	handle_movement(delta)
	handle_pushing()
