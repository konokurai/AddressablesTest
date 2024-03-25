using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "TileMapDataTable")]
public class DefaultTileMapDataTable : ScriptableObject
{
    public List<MapAssetData> MapAssetDates;
}

[System.Serializable]
public class MapAssetData
{
    public long Id;
    public Texture2D TileTexture;
} 