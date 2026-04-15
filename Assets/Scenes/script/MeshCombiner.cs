using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <Summary>
/// メッシュを結合するクラスです。
/// 複数の子メッシュを1つの結合メッシュに統合し、パフォーマンスを改善します。
/// </Summary>
public class MeshCombiner : MonoBehaviour
{
    /// フィールドパーツの親オブジェクトのTransformです。
    public Transform fieldParent;

    /// 結合したメッシュのマテリアルです。
    public Material combinedMat;

    /// <Summary>
    /// 結合ボタンが押された時のメソッドです。
    /// </Summary>
    

    /// <Summary>
    /// メッシュを結合します。
    /// 子オブジェクトの全メッシュを1つに統合し、元のメッシュオブジェクトは非表示にします。
    /// </Summary>
    public void CombineMesh()
    {
        // 親オブジェクトにMeshFilterコンポーネントが存在するか確認し、
        // なければ新規作成します。
        MeshFilter parentMeshFilter = CheckParentComponent<MeshFilter>(fieldParent.gameObject);

        // 親オブジェクトにMeshRendererコンポーネントが存在するか確認し、
        // なければ新規作成します。
        MeshRenderer parentMeshRenderer = CheckParentComponent<MeshRenderer>(fieldParent.gameObject);

        // 子オブジェクトのMeshFilterを取得します。
        // GetComponentsInChildrenは親オブジェクト自身も含むため、
        // インデックス1以降の子オブジェクトのみをリストに追加します。
        MeshFilter[] meshFilters = fieldParent.GetComponentsInChildren<MeshFilter>();
        List<MeshFilter> meshFilterList = new List<MeshFilter>();
        for (int i = 1; i < meshFilters.Length; i++)
        {
            meshFilterList.Add(meshFilters[i]);
        }

        // 結合するメッシュの情報を格納する配列を作成します。
        CombineInstance[] combine = new CombineInstance[meshFilterList.Count];

        // 各メッシュの情報をCombineInstanceに設定します。
        // メッシュ、ワールド座標系での変換行列を記録し、元のメッシュは非表示にします。
        for (int i = 0; i < meshFilterList.Count; i++)
        {
            combine[i].mesh = meshFilterList[i].sharedMesh;
            // localToWorldMatrixを使用してワールド座標系でのメッシュ配置を保持
            combine[i].transform = meshFilterList[i].transform.localToWorldMatrix;
            // 結合後は元のメッシュオブジェクトを非表示
            meshFilterList[i].gameObject.SetActive(false);
        }

        // 新しいメッシュを作成し、全てのメッシュを結合します。
        parentMeshFilter.mesh = new Mesh();
        parentMeshFilter.mesh.CombineMeshes(combine);

        // 結合したメッシュに指定されたマテリアルを適用します。
        parentMeshRenderer.material = combinedMat;

        // 結合完了後、親オブジェクトを表示します。
        fieldParent.gameObject.SetActive(true);
    }

    /// <Summary>
    /// 指定されたコンポーネントを親オブジェクトから取得します。
    /// コンポーネントが存在しない場合は新規に追加します。
    /// </Summary>
    /// <typeparam name="T">取得または追加するコンポーネントの型</typeparam>
    /// <param name="obj">対象のGameObject</param>
    /// <returns>取得または作成されたコンポーネント</returns>
    T CheckParentComponent<T>(GameObject obj) where T : Component
    {
        // 指定された型のコンポーネントを取得します。
        var targetComp = obj.GetComponent<T>();
        
        // コンポーネントが存在しない場合は新規作成します。
        if (targetComp == null)
        {
            targetComp = obj.AddComponent<T>();
        }
        return targetComp;
    }

    /// <Summary>
    /// 削除ボタンが押された時のメソッドです。
    /// </Summary>
    public void OnPressedRemoveButton()
    {
        RemoveMeshes(fieldParent.gameObject);
    }

    /// <Summary>
    /// 指定されたオブジェクトから、Transform以外の全コンポーネントを削除します。
    /// これにより、結合されたメッシュと関連コンポーネントをリセットします。
    /// </Summary>
    /// <param name="obj">コンポーネント削除対象のGameObject</param>
    void RemoveMeshes(GameObject obj)
    {
        // 親オブジェクトの全コンポーネントを列挙します。
        foreach (Component comp in obj.GetComponents<Component>())
        {
            // Transform以外のコンポーネントを削除します。
            // Transformはゲームオブジェクトの基本情報のため削除不可です。
            if (comp.GetType() != typeof(Transform))
            {
                Destroy(comp);
            }
        }
    }
}