shader_type canvas_item;

uniform sampler2D noise : repeat_enable;
uniform vec4 color : source_color;
uniform float speed;

void fragment() {
	float slow = texture(noise, UV * vec2(2.0, 1.0) + vec2(TIME * speed, 0.0)).r;
	float fast = texture(noise, UV * vec2(3.0, 1.5) - vec2(TIME * speed * 2.0, 0.0)).r;
	float edge = smoothstep(0.0, 0.5, UV.y);
	COLOR = vec4(color.rgb, slow * fast * edge * color.a);
}
