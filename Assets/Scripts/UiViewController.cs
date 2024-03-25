using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiViewController : MonoBehaviour
{
    [SerializeField] private Button m_CacheClearButton = null;
    [SerializeField] private Button m_NextPageButton = null;
    [SerializeField] private Button m_PrevPageButton = null;

    [SerializeField] private List<GameObject> m_PageGroup = null;

    private int m_PageCount = 0;

    private void OnEnable()
    {
        UpdatePageButtonState();
        m_CacheClearButton.onClick.AddListener(OnCacheClearAction);
        m_NextPageButton.onClick.AddListener(OnClickNextEvent);
        m_PrevPageButton.onClick.AddListener(OnClickPrevEvent);
    }

    private void OnDisable()
    {
        m_CacheClearButton.onClick.RemoveListener(OnCacheClearAction);
        m_NextPageButton.onClick.RemoveListener(OnClickNextEvent);
        m_PrevPageButton.onClick.RemoveListener(OnClickPrevEvent);
    }

    private void OnCacheClearAction()
    {
        AddressableTest.CacheClear();
    }

    private void OnClickNextEvent()
    {
        m_PageCount++;
        UpdatePageButtonState();
    }

    private void OnClickPrevEvent()
    {
        m_PageCount--;
        UpdatePageButtonState();
    }

    private void UpdatePageButtonState()
    {
        for (int i = 0; i < m_PageGroup.Count; i++)
        {
            m_PageGroup[i].SetActive(i==m_PageCount);
        }
        m_NextPageButton.interactable = m_PageCount < m_PageGroup.Count-1;
        m_PrevPageButton.interactable = m_PageCount > 0;
    }
    
}
