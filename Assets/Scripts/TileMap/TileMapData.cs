using UnityEngine;


[CreateAssetMenu(fileName = "NewGridData",menuName = "GridData",order = 51)]
public class TileMapData : ScriptableObject
{
    private const string DEFAULT_ASSET_PATH="Assets/ScriptableObject/DefaultTileMapDataTable.asset";
    
    public DefaultTileMapDataTable m_TargetTileAssetData;

    public long[][] m_GridMap { get; set; }
    
    private void OnEnable()
    {
        m_TargetTileAssetData = UnityEditor.AssetDatabase.LoadAssetAtPath<DefaultTileMapDataTable>(DEFAULT_ASSET_PATH);
    }
}
