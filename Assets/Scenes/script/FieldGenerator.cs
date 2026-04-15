using System;
using UnityEngine;

/// <Summary>
/// パーリンノイズを使ってフィールドを生成するクラスです。
/// FieldMeshGeneratorと協働してメッシュ生成、チャンク分割、削除処理を管理します。
/// </Summary>
public class FieldGenerator : MonoBehaviour
{
    /// <Summary>フィールドパーツのプリハブです。各チャンク生成時に複製されます。</Summary>
    public GameObject fieldParts;

    /// <Summary>生成されたフィールドパーツの親オブジェクトのTransformです。</Summary>
    public Transform fieldParent;

    /// <Summary>フィールドの横方向サイズ（ユニット）です。</Summary>
    public int fieldSizeX = 50;

    /// <Summary>フィールドの奥行方向サイズ（ユニット）です。</Summary>
    public int fieldSizeZ = 50;

    /// <Summary>生成されるフィールドの最大高さです。パーリンノイズに乗算されます。</Summary>
    public int fieldHeight = 50;

    /// <Summary>フィールド生成開始時のX座標オフセットです。</Summary>
    public float xOrigin;

    /// <Summary>フィールド生成開始時のZ座標オフセットです。</Summary>
    public float zOrigin;

    /// <Summary>メッシュの頂点スケーリング係数です（現在未使用）。</Summary>
    public float scale = 0.01f;

    /// <Summary>パーリンノイズの周波数スケールです。値が大きいほどノイズが細かくなります。</Summary>
    public float pr_scale = 0.1f;

    /// <Summary>フィールドメッシュに適用するマテリアルです。</Summary>
    public Material material;

    /// <Summary>パーリンノイズ生成用のシード値です。ランダム性を制御します。</Summary>
    public int seed_value;

    /// <Summary>フィールドを分割するチャンク数です。数が大きいほど処理負荷が高くなります。</Summary>
    public int chunk = 1;

    /// <Summary>メッシュ生成処理を実行するジェネレーターのインスタンスです。</Summary>
    private FieldMeshGenerator meshGenerator;
    private MeshCombiner meshCombiner;

    /// <Summary>
    /// ゲーム開始時に呼ばれます。
    /// ランダムシードを初期化し、メッシュジェネレーターを生成します。
    /// </Summary>
    void Start()
    {
        // RandomUtilからランダムなシード値を取得（ノイズの多様性を確保）
        seed_value = RandomUtil.RandFunc();
        
        // メッシュ生成処理を管理するジェネレーターを初期化
        meshGenerator = new FieldMeshGenerator(this);
    }

    /// <Summary>
    /// 指定された数のチャンクを生成します。
    /// 各チャンクは独立したメッシュとして生成されます。
    /// </Summary>
    /// <param name="chunk">生成するチャンク数です。縦横のチャンク分割数として使用されます。</param>
    public void chunk_Value(int chunk)
    {
        // chunkの数だけループしてメッシュを生成
        // 例：chunk=2の場合、2x2=4個のメッシュが生成されます
        for (int i = 0; i < chunk * chunk; i++)
        {
            meshGenerator.GenerateFieldParts(chunk);
        }
    }

    /// <Summary>
    /// 「生成」ボタン押下時に呼ばれるコールバックメソッドです。
    /// フィールドを生成し、新しいシード値を取得します。
    /// </Summary>
    public void OnPressedGenerateButton()
    {
        // 指定されたチャンク数でフィールドを生成
        chunk_Value(chunk);
        
        // 次回生成時用に新しいシード値を取得
        seed_value = RandomUtil.RandFunc();
    }

    /// <Summary>
    /// 「削除」ボタン押下時に呼ばれるコールバックメソッドです。
    /// 生成されたフィールドパーツをすべて削除します。
    /// </Summary>
    public void OnPressedRemoveButton()
    {
        // メッシュジェネレーターに削除処理を委譲
        meshGenerator.RemoveFieldParts();
    }
    public void OnPressedCombineButton()
    {
        meshCombiner.CombineMesh();
    }
}
