#version 330
in vec2 uv;
in vec3 worldPosition;
in vec3 normal;

uniform sampler2D texture0;

out vec4 finalColor;

void main()
{
    vec3 toSun = normalize(-worldPosition);
    float light = max(dot(normalize(normal), toSun), 0.0);
    vec4 texel = texture(texture0, uv);
    vec3 surface = texel.rgb;
    finalColor = vec4(surface * (0.08 + light), texel.a);
}