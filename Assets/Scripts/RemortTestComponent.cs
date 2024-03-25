using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RemortTestComponent : MonoBehaviour
{
    [SerializeField] private RectTransform m_RectTransform = null;

    private Vector3 MoveValue = new Vector3(-10, 0,0); 
    
    void Start()
    {
        StartCoroutine(MoveCoroutine());
    }

    private IEnumerator MoveCoroutine()
    {
        while (true)
        {
            m_RectTransform.position += MoveValue;
            yield return new WaitForSeconds(0.1f);
        }
        yield break;
    }
    
}
