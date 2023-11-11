shader_type spatial;

uniform sampler2D noise_img;
uniform float speed = 1.0;
uniform vec4 color : source_color;
uniform float b_color;

void vertex()
{
	//VERTEX.y += sin(TIME * 5.0 + VERTEX.x * 10.0) * 0.2;
}

void fragment() 
{
	vec2 uv1 = vec2(UV.x + TIME * speed, UV.y);
	vec2 uv2 = vec2(UV.x - TIME * speed, UV.y);
	vec2 uv3 = vec2(UV.x, UV.y + TIME * speed);
	
	float noise_r = texture(noise_img, uv1).r;
	float noise_g = texture(noise_img, uv2).g;
	float noise_b = texture(noise_img, uv3).b;
	
	vec3 new_color = vec3(color.r, noise_g, color.b);
	
	float new_alpha = noise_r * noise_g * noise_b;
	
	ALBEDO = new_color;
	//ALPHA = clamp(new_alpha * 0.5 * texture(noise_img, UV).a, 0.0, 1.0);
	ALPHA = clamp(new_alpha * 0.5 * 20.0, 0.0, 1.0);
	/*if (UV.x > 0.5) 
	{
		ALBEDO = vec3(0, 0.2, 1);
		ROUGHNESS = 1.0;
		RIM = 3.0;
	}
	else
	{
		ALBEDO = vec3(1, 0.5, 0);
		ROUGHNESS = 0.2;
		RIM = 1.0;
	}*/
}
