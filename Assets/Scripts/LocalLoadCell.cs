using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocalLoadCell : MonoBehaviour
{
    [SerializeField] private Button m_Button = null;
    [SerializeField] private TextMeshProUGUI m_LoadNameText = null;
    [SerializeField] private Image m_LoadImage = null;

    private string m_TargetKeyName = "";
    
    private const string CACHE_PATH = "/Asset/";
    
    private void OnEnable()
    {
        m_Button.onClick.AddListener(OnClickLoadEvent);
    }

    private void OnDisable()
    {
        m_Button.onClick.RemoveListener(OnClickLoadEvent);
    }

    public void SetUp(string fileName)
    {
        m_TargetKeyName = fileName;
        m_LoadNameText.text = m_TargetKeyName;
    }
    
    private void OnClickLoadEvent()
    {
        m_LoadImage.sprite=LoadSpriteFormFile(m_TargetKeyName);
    }
    
    public static Sprite LoadSpriteFormFile(string key)
    {
        string filePath = UnityEngine.AddressableAssets.Addressables.RuntimePath + CACHE_PATH + key + ".bytes";
        
        if (File.Exists(filePath))
        {
            // ファイルからバイナリデータを読み込んでSpriteに変換
            byte[] spriteData = File.ReadAllBytes(filePath);
            return AddressableTest.DeserializeSprite(spriteData);
        }
        else
        {
            Debug.LogError("Sprite file not found: " + filePath);
            return null;
        }
    }
    
}
