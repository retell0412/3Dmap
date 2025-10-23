
using System;
using UnityEngine;
// 分割したクラスのusing
// using Unity.VisualScripting; // 不要なので削除
// using UnityEditor.Media; // 不要なので削除


///<Summary>
/// パーリンノイズを使ってフィールドを生成するクラスです
/// </Summary>
public class FieldGenerator : MonoBehaviour
{
    public GameObject fieldParts;
    public Transform fieldParent;

    public int fieldSizeX = 50;
    public int fieldSizeZ = 50;
    public int fieldHeight = 50;
    public float xOrigin;
    public float zOrigin;
    public float scale = 0.01f;
    public float pr_scale = 0.1f;
    public Material material;
    public int seed_value;
    public int chunk = 1;

    private FieldMeshGenerator meshGenerator;

    void Start()
    {
        seed_value = RandomUtil.RandFunc();
        meshGenerator = new FieldMeshGenerator(this);
    }

    public void chunk_Value(int chunk)
    {
        for (int i = 0; i < chunk; i++)
        {
            meshGenerator.GenerateFieldParts(chunk);
        }
    }

    public void OnPressedGenerateButton()
    {
        chunk_Value(chunk);
        seed_value = RandomUtil.RandFunc();
    }

    public void OnPressedRemoveButton()
    {
        meshGenerator.RemoveFieldParts();
    }
}
