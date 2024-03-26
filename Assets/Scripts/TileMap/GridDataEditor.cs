using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(TileMapData))]
public class GridDataEditor : Editor
{

    public override void OnInspectorGUI()
    {
        var mapData = (TileMapData)target;
        var gridMap = mapData.m_GridMap;
        
    }
    
}
