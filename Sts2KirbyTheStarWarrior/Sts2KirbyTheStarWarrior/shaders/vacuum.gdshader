shader_type canvas_item;
render_mode unshaded;

// The screen sucked out through its left side (Visuals/VacuumTransition.cs), on a picture of it. Black where nothing is left.

// 0: untouched, 1: all gone. Goes up steadily, the pull gets stronger by itself
uniform float progress : hint_range(0.0, 1.0) = 0.0;
// Width / height of the screen
uniform float aspect = 1.778;

const int SAMPLES = 14;

float hash(vec2 p) {
	return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

// What was at that place before it was pulled
vec2 source(vec2 uv, float pull) {
	float near = 1.0 - uv.x;
	// Faster close to the left, so everything stretches on its way out...
	float x = uv.x + pull * (0.35 + 1.1 * near);
	// ...through a narrower and narrower opening
	float y = 0.5 + (uv.y - 0.5) * (1.0 + 7.0 * pull * near * near);
	return vec2(x, y);
}

void fragment() {
	float pull = pow(progress, 2.6) * 2.9;
	vec2 uv = UV;
	// It shakes before it gives way
	uv.y += sin(progress * 160.0) * 0.004 * smoothstep(0.0, 0.35, progress);

	// Blurred along the way
	float blur = 0.22 * progress * progress * progress;
	vec3 color = vec3(0.0);
	for (int i = 0; i < SAMPLES; i++) {
		vec2 from = source(uv, max(pull - blur * float(i) / float(SAMPLES), 0.0));
		if (from.x <= 1.0 && from.y >= 0.0 && from.y <= 1.0) color += textureLod(TEXTURE, from, 0.0).rgb;
	}
	color /= float(SAMPLES);

	// Streaks of air, all headed for the opening
	float near = 1.0 - UV.x;
	float lane = (UV.y - 0.5) * (1.0 + 2.5 * near * near) * 46.0;
	float row = floor(lane);
	float along = UV.x * aspect * 0.55 + progress * progress * (4.0 + 5.0 * hash(vec2(row, 1.0))) + hash(vec2(row, 2.0));
	float streak = step(0.72, hash(vec2(row, floor(along)))) * smoothstep(0.0, 0.1, fract(along)) * smoothstep(0.75, 0.1, fract(along));
	streak *= smoothstep(0.5, 0.15, abs(fract(lane) - 0.5));
	color += streak * 0.55 * smoothstep(0.1, 0.5, progress) * smoothstep(1.0, 0.8, progress);

	COLOR = vec4(color, 1.0);
}
