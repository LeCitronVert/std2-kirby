extends AnimatedSprite2D

# What Kirby goes back to once a one-shot animation (attack, cast, hit...) ends: "idle", or "full" with an enemy in his
# mouth (set by KirbyBody.cs). "die" loops while the AnimationPlayer throws him off the screen; "revive" brings him back.
var resting := &"idle"

func _ready() -> void:
	animation_finished.connect(_on_animation_finished)

func _on_animation_finished() -> void:
	play(resting)
