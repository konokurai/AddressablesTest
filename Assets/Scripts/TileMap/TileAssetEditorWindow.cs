using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.Linq;

public class TileAssetEditorWindow : EditorWindow
{

    private const int SHOW_BUTTON_Columns = 4;

    private TileMapData m_TileMapData=null;
    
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
        MapDataButtons();
        EditorGUILayout.Space(40);
        ShowDeleteButton();
        EditorGUILayout.Space(30);
        ShowAssetButtons();
    }

    private void MapDataButtons()
    {
        EditorGUILayout.LabelField("編集中のマップデータ");
        m_TileMapData=(TileMapData)EditorGUILayout.ObjectField("", m_TileMapData, typeof(DefaultAsset), false);
        EditorGUILayout.Space(20);
        GUILayout.BeginHorizontal();
        //新規作成
        if(GUILayout.Button("CreateMapData",GUILayout.Width(200), GUILayout.Height(100)))
        {
            CreateMapDataEvent();
        }
        
        //既存のLoad
        if (GUILayout.Button("LoadMapData", GUILayout.Width(200), GUILayout.Height(100)))
        {
            
        }
        GUILayout.EndHorizontal();
    }
    
    private void CreateMapDataEvent()
    {
        m_TileMapData = ScriptableObject.CreateInstance<TileMapData>();
        string path = EditorUtility.SaveFilePanel("Save ScriptableObject", "Assets", "NewScriptableObject", "asset");
        if (string.IsNullOrEmpty(path)) return;
        if (!path.StartsWith(Application.dataPath))
        {
            Debug.LogError("ScriptableObject must be saved within the Assets folder.");
            return;
        }
        string relativePath = "Assets" + path.Substring(Application.dataPath.Length);
        AssetDatabase.CreateAsset(m_TileMapData, relativePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        m_TileAssetDataTable = m_TileMapData.m_TargetTileAssetData;
        Debug.Log("ScriptableObject created at: " + relativePath);
    }
    
    
    
    private void ShowAssetButtons()
    {
        EditorGUILayout.LabelField("ピース");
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
