using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Linq;

public class TileAssetEditorWindow : EditorWindow
{

    private const int SHOW_BUTTON_Columns = 4;
    
    private DefaultTileMapDataTable m_TileAssetDataTable;
    private const string DEFAULT_ASSET_PATH="Assets/ScriptableObject/DefaultTileMapDataTable.asset";
    
    public long TargetId { get; set; }
    private bool m_IsLoadComplete = false;
    
    public Dictionary<long,Texture> m_MapAssetDates = new();
    
    private void CreateGUI()
    {
        m_TileAssetDataTable = AssetDatabase.LoadAssetAtPath<DefaultTileMapDataTable>(DEFAULT_ASSET_PATH);
        LoadButtonTexture();
    }

    private void OnEnable()
    {
        
    }

    private void OnGUI()
    {
        ShowDeleteButton();
        ShowAssetButtons();
    }

    private void ShowAssetButtons()
    {
        if(!m_IsLoadComplete)return;
        
        var rows = m_MapAssetDates.Count / SHOW_BUTTON_Columns;
        GUILayout.BeginVertical();
        var dataTable = m_TileAssetDataTable.MapAssetDates;
        
        for (int i = 0; i <=rows; ++i)
        {
            GUILayout.BeginHorizontal();
            for (int j = 0; j < SHOW_BUTTON_Columns; ++j)
            {
                if(dataTable.Count<=j*(i+1))break;
                var data=m_MapAssetDates[dataTable[j * (i+1)].Id];
                CreateAssetButton(dataTable[j * (i+1)].Id,data);
            }
            GUILayout.EndHorizontal();
        }
        GUILayout.EndVertical();
    }

    private void ShowDeleteButton()
    {
        if (GUILayout.Button("無し\n(ランダム生成)",GUILayout.Width(120), GUILayout.Height(120)))
        {
            TargetId = 0;
        }
    }
    
    private void CreateAssetButton(long id,Texture texture)
    {
        if (GUILayout.Button(texture,GUILayout.Width(100), GUILayout.Height(100)))
        {
            TargetId = id;
        }
        
    }

    private void LoadButtonTexture()
    {
        foreach (var mapAssetData in m_TileAssetDataTable.MapAssetDates)
        {
            AddressableTest.GetOperationHandle<Texture2D>(mapAssetData.KeyName).AsyncOperationHandle.Completed+= (_handle) =>
            {
                m_MapAssetDates.Add(mapAssetData.Id,_handle.Result);
            };
        }

        m_IsLoadComplete = true;
    }
}
