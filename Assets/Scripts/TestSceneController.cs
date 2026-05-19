using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace myproject
{
    public class TestSceneController : MonoBehaviour
    {
        [SerializeField]
        private Button m_LoadButton = null;

        [SerializeField]
        private Image m_Image = null;

        [SerializeField]
        private string m_KeyName = "";

        private void OnEnable()
        {
            m_LoadButton.onClick.AddListener(OnLoad);
        }

        private void OnDisable()
        {
            m_LoadButton.onClick.RemoveListener(OnLoad);
        }

        private void OnLoad()
        {
            AddressableTest.GetOperationHandle<Sprite>(m_KeyName).AsyncOperationHandle.Completed += (_handle) =>
            {
                m_Image.sprite = _handle.Result;
            };
        }

    }
}

