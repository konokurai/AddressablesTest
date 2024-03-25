using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadPrefab:MonoBehaviour
{
    [SerializeField] private string m_KeyName = "";
    [SerializeField] private Transform m_CreatePosition = null;
    [SerializeField] private Button m_Button = null;
    
    public GameObject LoadObject { get; set; }
    public string KeyName => m_KeyName;

    private void OnEnable()
    {
        m_Button.onClick.AddListener(Load);
    }

    private void OnDisable()
    {
        m_Button.onClick.RemoveListener(Load);
    }

    public void Load()
    {
        AddressableTest.GetOperationHandle<GameObject>(m_KeyName).AsyncOperationHandle.Completed+= (_handle) =>
        {
            var instance = Instantiate(_handle.Result, m_CreatePosition);
            LoadObject = instance;
            Debug.Log($"{m_KeyName}をロードしました！");
        };
    }
}
