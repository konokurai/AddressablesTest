using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RemortTestComponent : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_Text = null;

    void Start()
    {
        StartCoroutine(TestCroutine());
    }
    
    private IEnumerator TestCroutine()
    {
        long count = 0; 
        
        while (true)
        {
            count++;
            m_Text.text = $"Count:{count}";
            yield return new WaitForSeconds(1.0f);
        }
        
    }

}
