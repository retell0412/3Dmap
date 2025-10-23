using System;
using System.Collections.Generic;
using UnityEngine;

public struct mesh_Value
{
    public int chunk, seed_value, fieldSizeZ, fieldSizeX;
    public float xOrigin, zOrigin, pr_scale, fieldHeight;
};

public class mesh_create : MonoBehaviour
{
    private MeshFilter meshFilter;
    public Material material;

    public int randFunc(int seed)
    {
        UnityEngine.Random.InitState(seed);
        int rand = UnityEngine.Random.Range(0, 100000);
        return rand;
    }

    public int RandFunc()
    {
        int rand = UnityEngine.Random.Range(0, 100000);
        return rand;
    }

    // チャンクが重ならないように、chunkIndexで範囲を分割
    public void GenerateMesh(mesh_Value p, int chunkIndex, int chunkCount)
    {
        int newNoise = randFunc(p.seed_value);

        int chunkSizeX = p.fieldSizeX / chunkCount;
        int chunkSizeZ = p.fieldSizeZ / chunkCount;

        int startX = chunkSizeX * (chunkIndex % chunkCount);
        int startZ = chunkSizeZ * (chunkIndex / chunkCount);

        List<Vector3> vertices = new List<Vector3>();

        // チャンク範囲のみ頂点生成
        for (int z = 0; z < chunkSizeZ; z++)
        {
            for (int x = 0; x < chunkSizeX; x++)
            {
                float xValue = p.xOrigin + startX + x;
                float zValue = p.zOrigin + startZ + z;
                float perlinValue = Mathf.PerlinNoise((xValue) * p.pr_scale + newNoise, (zValue) * p.pr_scale + newNoise);
                float height = p.fieldHeight * perlinValue;

                Vector3 pos = new Vector3(xValue, height, zValue);
                vertices.Add(pos);
            }
        }

        List<int> triangles = new List<int>();
        for (int x = 0; x < chunkSizeX - 1; x++)
        {
            for (int z = 0; z < chunkSizeZ - 1; z++)
            {
                int idx = x * chunkSizeZ + z;
                triangles.AddRange(new List<int>{
                    idx,
                    idx + chunkSizeZ,
                    idx + 1,
                    idx + 1,
                    idx + chunkSizeZ,
                    idx + chunkSizeZ + 1
                });
            }
        }

        Mesh n_mesh = new Mesh();
        n_mesh.vertices = vertices.ToArray();
        n_mesh.triangles = triangles.ToArray();
        n_mesh.RecalculateNormals();

        meshFilter = gameObject.GetComponent<MeshFilter>();
        if (!meshFilter) meshFilter = gameObject.AddComponent<MeshFilter>();

        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
        if (!meshRenderer) meshRenderer = gameObject.AddComponent<MeshRenderer>();

        meshFilter.mesh = n_mesh;
        meshRenderer.sharedMaterial = material;
    }
}