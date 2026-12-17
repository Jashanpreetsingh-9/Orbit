#version 330
in vec3 vertexPosition;
in vec2 vertexTexCoord;
in vec3 vertexNormal;

uniform mat4 mvp;
uniform mat4 matModel;

out vec2 uv;
out vec3 worldPosition;
out vec3 normal;

void main()
{
    uv = vertexTexCoord;
    worldPosition = vec3(matModel * vec4(vertexPosition, 1.0));
    normal = mat3(matModel) * vertexNormal;
    gl_Position = mvp * vec4(vertexPosition, 1.0);
}