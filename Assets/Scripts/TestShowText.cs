using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TestShowText
{

    public static IEnumerator CounterCorutine(TextMeshProUGUI text)
    {
        int count = 0;

        while (true)
        {
            text.text = $"Count:{count}";
            count++;
            yield return new WaitForSeconds(1.0f);
        }
        yield break;
    }
    
}
