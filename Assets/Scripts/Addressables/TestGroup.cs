using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestGroup : MonoBehaviour
{
    [SerializeField] private Button m_GetAssetButton = null;
    [SerializeField] private TextMeshProUGUI m_ButtonText = null;
    [SerializeField] private Image m_StoreImage = null;
    [SerializeField] private Image m_RamLoadImage = null;
    [SerializeField] private Image m_LoaclSprite = null; 
    [SerializeField] private string m_KeyName = null;
    
    public Button GetAssetButton => m_GetAssetButton;
    public Image StoreImage =>m_StoreImage;
    public string KeyName => m_KeyName;
    
    
    private void OnEnable()
    {
        m_GetAssetButton.onClick.AddListener(OnLoadAction);
        m_ButtonText.text = $"{m_KeyName}";
    }

    private void OnDisable()
    {
        m_GetAssetButton.onClick.RemoveListener(OnLoadAction);
    }
        
    private void OnLoadAction()
    {
        AddressableTest.GetOperationHandle<Sprite>(m_KeyName).AsyncOperationHandle.Completed+= (_handle) =>
        {
            m_StoreImage.sprite = _handle.Result;
            AddressableTest.LoadSprite(m_RamLoadImage,m_KeyName, () => { m_RamLoadImage.sprite = _handle.Result;});
            AddressableTest.CacheLoadImageAsset(_handle,m_KeyName);

            m_LoaclSprite.sprite=AddressableTest.LoadSpriteFormFile(m_KeyName);
            
        };
    }
}
