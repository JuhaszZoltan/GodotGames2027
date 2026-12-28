shader_type canvas_item;

uniform sampler2D noise : repeat_enable;
uniform vec4 color : source_color;
uniform vec2 cells;
uniform float speed;

void fragment() {
	float thickness = texture(TEXTURE, UV).r;
	vec2 place = UV * cells * 0.06;
	float slow = texture(noise, place + vec2(TIME * speed, 0.0)).r;
	float fast = texture(noise, place * 1.7 - vec2(TIME * speed * 2.0, 0.0)).r;
	float swirl = slow + fast - 1.0;
	float edge = thickness * (1.0 - thickness);
	COLOR = vec4(color.rgb + swirl * 0.12, clamp(thickness + swirl * edge * 2.0, 0.0, 1.0));
}
