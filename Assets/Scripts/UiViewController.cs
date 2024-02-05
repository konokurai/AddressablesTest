using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UiViewController : MonoBehaviour
{
    [SerializeField] private List<TestGroup> m_TestGroups = new();

    [SerializeField] private Button m_CacheClearButton = null;

    [SerializeField] private Transform m_PrefabContent = null;

    [SerializeField] private TextMeshProUGUI m_CounterText = null;
    
    private void Awake()
    {
        //LoadCountSystem();
        StartCoroutine(TestShowText.CounterCorutine(m_CounterText));
    }

    private void OnEnable()
    {
        m_CacheClearButton.onClick.AddListener(OnCacheClearAction);
    }

    private void OnDisable()
    {
        m_CacheClearButton.onClick.RemoveListener(OnCacheClearAction);
    }

    private void OnCacheClearAction()
    {
        AddressableTest.CacheClear();
    }

    private void LoadCountSystem()
    {
        AddressableTest.GetOperationHandle<GameObject>("CountObject").AsyncOperationHandle.Completed+= (_handle) =>
        {
            Instantiate(_handle.Result,m_PrefabContent);
        };

    }
    
    
}
