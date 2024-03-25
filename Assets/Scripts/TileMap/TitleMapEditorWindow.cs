using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using Object = UnityEngine.Object;

public class TitleMapEditorWindow : EditorWindow
{
    private const int gridSize = 50; // グリッドサイズ
    private const int WINDOWSIZE_WIDTH = 1200;
    private const int WINDOWSIZE_HEIGHT = 1000;
    
    private Vector2Int m_GridCount = new(10, 10);
    private Vector2 m_ScrollPos = Vector2.zero;
    
    private Texture2D[] tiles; 
    private long[][] m_GridData = null;
    private Dictionary<string, Texture> m_AssetTableDictionary = new();
    
    private int m_TargetPiece = 0;
    private DefaultTileMapDataTable m_TileAssetData;
    private const string DEFAULT_ASSET_PATH = "Assets/ScriptableObject/DefaultTileMapDataTable.asset";

    private static TileAssetEditorWindow m_TileAssetEditorWindow=null;
    
    [MenuItem("Tools/TileMapEditor")]
    public static void ShowWindow()
    {
        Rect rect = new Rect(0, 0, WINDOWSIZE_WIDTH, WINDOWSIZE_HEIGHT);
        var mapWindow=GetWindow(typeof(TitleMapEditorWindow), false, "Tilemap Editor",true);
        mapWindow.position = rect;
        
        m_TileAssetEditorWindow = (TileAssetEditorWindow)GetWindow(typeof(TileAssetEditorWindow), false, "TileMap Asset", true);
        (m_TileAssetEditorWindow as EditorWindow).position = new Rect(WINDOWSIZE_WIDTH, 0,WINDOWSIZE_WIDTH,WINDOWSIZE_HEIGHT);
    }

    private void CreateGUI()
    {
        InitializeGridData();
        m_TileAssetData = AssetDatabase.LoadAssetAtPath<DefaultTileMapDataTable>(DEFAULT_ASSET_PATH);
    }

    private void OnEnable()
    {
        
    }

    private void OnGUI()
    {
        Event e = Event.current;
        Vector2 mousePos = e.mousePosition;
        int x = Mathf.FloorToInt(mousePos.x / gridSize);
        int y = Mathf.FloorToInt(mousePos.y / gridSize);

        GUILayout.BeginVertical(); // レイアウトグループを開始
        GridController();
        var mapGrid = CreateMapEditorGrid();

        if (e.type == EventType.MouseDown && e.button == 0 && x >= 0 && x < gridSize && y >= 0 && y < gridSize)
        {
            if (GetClickRectIndex(mapGrid, out var index))
            {
                UpdateGrid(index);
                Debug.Log($"Touch:{index.x},{index.y}\nTarget:{m_GridData[index.y][index.x]}");
            }
        }
        GUILayout.EndVertical(); // レイアウトグループを終了
    }

    private void InitializeGridData()
    {
        m_GridData = new long[m_GridCount.y][];
        for (int y = 0; y < m_GridCount.y; ++y)
        {
            m_GridData[y] = new long[m_GridCount.x];
        }
    }

    private void GridController()
    {
        m_TileAssetData = (DefaultTileMapDataTable)EditorGUILayout.ObjectField("", m_TileAssetData, typeof(DefaultAsset), false);
        
        using (EditorGUI.ChangeCheckScope change=new())
        {
            m_GridCount = Vector2Int.Max(EditorGUILayout.Vector2IntField("グリッド数", m_GridCount, GUILayout.MaxWidth(250)), Vector2Int.one);

            if (change.changed)
            {
                ReSizeGrid();
            }
        }
        
        m_TargetPiece = EditorGUILayout.IntField("選択要素", m_TargetPiece);
        
    }
    
    private void UpdateGrid(Vector2Int index)
    {
        if(m_TileAssetData is null) return;
        
        long num = m_TileAssetEditorWindow.TargetId;
        Texture tex = null;
        m_AssetTableDictionary[num.ToString()] = m_TileAssetEditorWindow.m_MapAssetDates[num];
        m_GridData[index.y][index.x] = num;
        
    }
    
    /// <summary>
    /// マップエディタのグリッドをBox上に描画する
    /// </summary>
    private Rect[][] CreateMapEditorGrid()
    {
        Rect[][] mapGrid = CreateGrid(m_GridCount, gridSize);

        EditorGUILayout.Space(10);
        using (EditorGUILayout.ScrollViewScope scroll = new(m_ScrollPos, false, true, GUILayout.MaxWidth(gridSize * m_GridCount.x + gridSize + 25)))
        {
            GUILayout.Box("", GUILayout.Width(gridSize * m_GridCount.x + gridSize), GUILayout.Height(gridSize * m_GridCount.y + gridSize));
            m_ScrollPos = scroll.scrollPosition;
            DrawRectMap(mapGrid);
        }

        return mapGrid;
    }

    /// <summary>
    /// グリッドデータ生成
    /// </summary>
    /// <param name="gridCount"></param>
    /// <param name="gridCellSize"></param>
    /// <returns></returns>
    private Rect[][] CreateGrid(Vector2Int gridCount, float gridCellSize)
    {
        Rect[][] createRect = new Rect[gridCount.y][];

        for (int y = 0; y < gridCount.y; ++y)
        {
            createRect[y] = new Rect[gridCount.x];

            for (int x = 0; x < gridCount.x; ++x)
            {
                Vector2 pos = new Vector2(x, y) * gridCellSize;
                pos += new Vector2(gridSize,gridSize);
                Rect gridRect = new(pos, new Vector2(gridSize, gridSize));
                createRect[y][x] = gridRect;
            }
        }

        return createRect;
    }
    
    private void DrawRectMap(Rect[][] rects)
    {
        if (rects.Length == 0 || rects[0].Length == 0)
        {
            return;
        }
        GUIStyle rowLabelStyle = new(EditorStyles.label);
        rowLabelStyle.alignment = TextAnchor.MiddleRight;

        GUIStyle columnLabelStyle = new(EditorStyles.label);
        columnLabelStyle.alignment = TextAnchor.LowerCenter;

        for (int y = 0; y < rects.Length; ++y)
        {
            Rect rowLabel = rects[y][0];
            rowLabel.width = gridSize;
            rowLabel.x -= rowLabel.width;

            for (int x = 0; x < rects[y].Length; ++x)
            {
                DrawRect(rects[y][x]);

                if (m_GridData[y][x] != 0)
                {
                    if (!m_AssetTableDictionary.TryGetValue(m_GridData[y][x].ToString(), out var texture))
                    {
                        continue;
                    }

                    GUI.DrawTexture(rects[y][x], texture);
                    Repaint();
                }

                if (y != 0)
                {
                    continue;
                }
                Rect columnLabel = rects[0][x];
                columnLabel.height = gridSize;
                columnLabel.y -= columnLabel.height;
            }
        }
    }
    
    /// <summary>
    /// Rectの境界線
    /// </summary>
    /// <param name="rect"></param>
    private void DrawRect(Rect rect)
    {
        Vector2[] verts = new Vector2[4]
        {
            new Vector2(rect.position.x, rect.position.y),
            new Vector2((rect.position.x + rect.width), rect.position.y),
            new Vector2((rect.position.x + rect.width), (rect.position.y + rect.height)),
            new Vector2(rect.position.x, (rect.position.y + rect.height))
        };

        Handles.color = Color.gray;

        for (int i = 0; i < verts.Length; ++i)
        {
            Handles.DrawLine(verts[i], (i + 1 < verts.Length) ? verts[i + 1] : verts[0]);
        }
    }
    
    private bool GetClickRectIndex(Rect[][] rects, out Vector2Int clickRectIndex)
    {
        clickRectIndex = new(-1, -1);

        if (rects == null ||
            rects.Length == 0 ||
            rects[0].Length == 0)
        {
            return false;
        }

        var ev = Event.current;
        if (ev.type != EventType.MouseDown &&
            ev.type != EventType.MouseDrag)
        {
            return false;
        }

        Vector2 mousePos = ev.mousePosition;

        for (int x = 0; x < rects[0].Length; ++x)
        {
            Rect horizontalRect = rects[0][x];

            if (mousePos.x >= (horizontalRect.x-m_ScrollPos.x)&&
                mousePos.x < (horizontalRect.xMax-m_ScrollPos.x))
            {
                clickRectIndex.x = x;
                break;
            }
        }

        if (clickRectIndex.x == -1)
        {
            return false;
        }
        int yPosOffset = 90;
        for (int y = 0; y < rects.Length; ++y)
        {
            Rect verticalRect = rects[y][0];

            if (mousePos.y >= (verticalRect.y + yPosOffset - m_ScrollPos.y) &&
                mousePos.y < (verticalRect.yMax + yPosOffset - m_ScrollPos.y))
            {
                clickRectIndex.y = y;
                break;
            }
        }

        return clickRectIndex.y > -1;
    }
    private void ReSizeGrid() {
        long[][] data = new long[m_GridCount.y][];

        for (int y = 0; y < m_GridCount.y; ++y)
        {
            data[y] = new long[m_GridCount.x];

            if (y >= m_GridData.Length)
            {
                continue;
            }

            for (int x = 0; x < Mathf.Min(m_GridData[y].Length, m_GridCount.x); ++x)
            {
                data[y][x] = m_GridData[y][x];
                UpdateGrid(new Vector2Int(x, y));
            }
        }
        m_GridData = data;
    }
    
    
    //これはStaticでよさげ?
    private Texture2D TextureField(string name, Texture2D texture)
    {
        EditorGUI.BeginChangeCheck();
        
        GUILayout.BeginVertical();
        var style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.UpperCenter;
        style.fixedWidth = 70;
        GUILayout.Label(name, style);
        var result = (Texture2D)EditorGUILayout.ObjectField(texture, typeof(Texture2D), false, GUILayout.Width(70), GUILayout.Height(70));
        GUILayout.EndVertical();

        if (EditorGUI.EndChangeCheck())
        {
            Repaint();
        }
        
        return result;
    }
    
}
