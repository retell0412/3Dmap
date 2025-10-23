using UnityEngine;
using System.Collections.Generic;

public enum ChunkType
{
    Plain,
    Hill,
    Mountain
}

public class FieldMeshGenerator
{
    private FieldGenerator generator;

    public FieldMeshGenerator(FieldGenerator generator)
    {
        this.generator = generator;
    }

    // chunkCountは「分割数」なので、X/Z両方向に分割
    public void GenerateFieldParts(int chunkCount)
    {
        int chunkSizeX = generator.fieldSizeX / chunkCount;
        int chunkSizeZ = generator.fieldSizeZ / chunkCount;

        for (int cx = 0; cx < chunkCount; cx++)
        {
            for (int cz = 0; cz < chunkCount; cz++)
            {
                // 端のチャンクは余り分を加算
                int sizeX = (cx == chunkCount - 1) ? generator.fieldSizeX - chunkSizeX * cx : chunkSizeX;
                int sizeZ = (cz == chunkCount - 1) ? generator.fieldSizeZ - chunkSizeZ * cz : chunkSizeZ;

                int startX = cx * chunkSizeX;
                int startZ = cz * chunkSizeZ;

                ChunkType type = DecideChunkTypeRandom();
                float heightMultiplier = GetHeightMultiplier(type);
                int seed = Random.Range(0, 100000);

                CreateChunkMesh(startX, startZ, sizeX, sizeZ, heightMultiplier, type, seed, cx, cz);
            }
        }
    }

    private ChunkType DecideChunkTypeRandom()
    {
        int val = Random.Range(0, 3);
        return (ChunkType)val;
    }

    private float GetHeightMultiplier(ChunkType type)
    {
        switch (type)
        {
            case ChunkType.Plain: return 0.3f;
            case ChunkType.Hill: return 0.6f;
            case ChunkType.Mountain: return 1.0f;
            default: return 0.5f;
        }
    }

    private void CreateChunkMesh(int startX, int startZ, int sizeX, int sizeZ, float heightMultiplier, ChunkType type, int seed, int cx, int cz)
    {
        var vertices = new List<Vector3>();
        var triangles = new List<int>();

        for (int z = 0; z < sizeZ; z++)
        {
            for (int x = 0; x < sizeX; x++)
            {
                float xPos = generator.xOrigin + startX + x;
                float zPos = generator.zOrigin + startZ + z;
                float perlin = Mathf.PerlinNoise((xPos + seed) * generator.pr_scale, (zPos + seed) * generator.pr_scale);
                float height = generator.fieldHeight * perlin * heightMultiplier;

                vertices.Add(new Vector3(xPos, height, zPos));
            }
        }

        for (int x = 0; x < sizeX - 1; x++)
        {
            for (int z = 0; z < sizeZ - 1; z++)
            {
                int start = x * sizeZ + z;
                triangles.AddRange(new int[] {
                    start,
                    start + sizeZ,
                    start + 1,
                    start + 1,
                    start + sizeZ,
                    start + sizeZ + 1
                });
            }
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();

        GameObject chunkObj = new GameObject("Chunk_" + cx + "_" + cz + "_" + type.ToString());
        chunkObj.transform.SetParent(generator.fieldParent);

        var mf = chunkObj.AddComponent<MeshFilter>();
        var mr = chunkObj.AddComponent<MeshRenderer>();
        mf.mesh = mesh;

        if (generator.material != null)
        {
            mr.material = new Material(generator.material);
            switch (type)
            {
                case ChunkType.Plain:
                    mr.material.color = Color.green;
                    break;
                case ChunkType.Hill:
                    mr.material.color = Color.Lerp(Color.green, Color.yellow, 0.5f);
                    break;
                case ChunkType.Mountain:
                    mr.material.color = Color.gray;
                    break;
            }
        }
    }

    public void RemoveFieldParts()
    {
        foreach (Transform child in generator.fieldParent)
        {
            GameObject.Destroy(child.gameObject);
        }
    }
}