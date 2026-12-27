extends Control

# Places the background and Kirby relative to the SCREEN (not to this container, which the game scales and moves),
# re-done every frame so window resizes and the screen's slide-in animation can't throw them off.
# The info panel is on the left and the character buttons at the bottom: Kirby stands on the right, above them.

@export var kirby_height := 0.5           # Share of the screen height
@export var kirby_feet := Vector2(0.7, 0.8)  # Where his feet are, in shares of the screen
@export var overscan := 1.02              # The background sticks out a little, to hide its edges

@onready var background: TextureRect = $Background
@onready var kirby: TextureRect = $Kirby

func _process(_delta: float) -> void:
	var screen := get_viewport_rect().size
	var art := background.texture.get_size()
	var cover := art * maxf(screen.x / art.x, screen.y / art.y) * overscan
	_place(background, (screen - cover) * 0.5, cover)
	var sprite := kirby.texture.get_size()
	var body := sprite * (screen.y * kirby_height / sprite.y)
	_place(kirby, screen * kirby_feet - Vector2(body.x * 0.5, body.y), body)

func _place(rect: TextureRect, at: Vector2, dimensions: Vector2) -> void:
	var to_local := get_global_transform().affine_inverse()
	rect.position = to_local * at
	rect.size = to_local.basis_xform(dimensions)
