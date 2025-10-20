using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SpriteShelf : MonoBehaviour
{
    public Material material;              // Material with your sprite atlas
    public Sprite[] layers;                // Drag your sprites here (in order, front to back)
    public float depthSpacing = 0.01f;     // Distance between each layer

    void Start()
    {
        if (layers == null || layers.Length == 0) return;

        Mesh mesh = new Mesh();
        mesh.name = "SpriteShelf";

        Vector3[] vertices = new Vector3[layers.Length * 4];
        Vector2[] uvs = new Vector2[layers.Length * 4];
        int[] triangles = new int[layers.Length * 6];

        for (int i = 0; i < layers.Length; i++)
        {
            Sprite s = layers[i];
            Rect r = s.textureRect;
            Vector2 texSize = s.texture.texelSize;

            // Normalized UVs
            float uMin = r.xMin * texSize.x;
            float vMin = r.yMin * texSize.y;
            float uMax = r.xMax * texSize.x;
            float vMax = r.yMax * texSize.y;

            int vIndex = i * 4;
            int tIndex = i * 6;

            // Layer Z offset
            float z = -i * depthSpacing;

            // Quad vertices (centered around pivot)
            Vector2 size = s.bounds.size;
            Vector2 pivot = s.pivot / s.pixelsPerUnit;

            Vector3 bl = new Vector3(-pivot.x, -pivot.y, z);
            Vector3 br = new Vector3(-pivot.x + size.x, -pivot.y, z);
            Vector3 tr = new Vector3(-pivot.x + size.x, -pivot.y + size.y, z);
            Vector3 tl = new Vector3(-pivot.x, -pivot.y + size.y, z);

            vertices[vIndex + 0] = bl;
            vertices[vIndex + 1] = br;
            vertices[vIndex + 2] = tr;
            vertices[vIndex + 3] = tl;

            uvs[vIndex + 0] = new Vector2(uMin, vMin);
            uvs[vIndex + 1] = new Vector2(uMax, vMin);
            uvs[vIndex + 2] = new Vector2(uMax, vMax);
            uvs[vIndex + 3] = new Vector2(uMin, vMax);

            triangles[tIndex + 0] = vIndex + 0;
            triangles[tIndex + 1] = vIndex + 2;
            triangles[tIndex + 2] = vIndex + 1;
            triangles[tIndex + 3] = vIndex + 0;
            triangles[tIndex + 4] = vIndex + 3;
            triangles[tIndex + 5] = vIndex + 2;
        }

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshRenderer>().material = material;
    }
}
