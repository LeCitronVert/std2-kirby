shader_type canvas_item;

// Kirby's sprites with another of his palettes (Friends/FriendColors.cs): the same swap as swap_palette() in
// tools/build_assets.py. Colours that aren't in the first palette stay.

// A palette per row, a colour per column
uniform sampler2D palettes : filter_nearest;
uniform int from_row = 0;
uniform int to_row = 0;

const float TOLERANCE = 12.5 / 255.0; // Per channel
const vec3 HAT_SHADOW = vec3(232.0, 88.0, 136.0) / 255.0; // The shade under some hats: in no palette, follows this one
const int HAT_SHADOW_SLOT = 4;

varying vec4 tint;

void vertex() {
	tint = COLOR;
}

float difference(vec3 a, vec3 b) {
	vec3 d = abs(a - b);
	return max(d.r, max(d.g, d.b));
}

void fragment() {
	vec4 pixel = texture(TEXTURE, UV);
	vec3 swapped = pixel.rgb;
	if (difference(pixel.rgb, HAT_SHADOW) < 0.5 / 255.0) {
		swapped = texelFetch(palettes, ivec2(HAT_SHADOW_SLOT, to_row), 0).rgb;
	} else {
		float closest = TOLERANCE;
		for (int slot = 0; slot < textureSize(palettes, 0).x; slot++) {
			float distance_to_slot = difference(pixel.rgb, texelFetch(palettes, ivec2(slot, from_row), 0).rgb);
			if (distance_to_slot < closest) {
				closest = distance_to_slot;
				swapped = texelFetch(palettes, ivec2(slot, to_row), 0).rgb;
			}
		}
	}
	COLOR = vec4(swapped, pixel.a) * tint;
}
