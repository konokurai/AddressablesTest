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
        private Button m_LoadButton2 = null;

        [SerializeField]
        private Image m_Image2 = null;

        [SerializeField]
        private string m_KeyName = "";

        [SerializeField]
        private Button m_ReleaseButton = null;

        private AddressableTest.CustomAsyncOperation<Sprite> m_Op1;
        private AddressableTest.CustomAsyncOperation<Sprite> m_Op2;

        private void OnEnable()
        {
            m_LoadButton.onClick.AddListener(() => OnLoad(m_Image, ref m_Op1));
            m_LoadButton2.onClick.AddListener(() => OnLoad(m_Image2, ref m_Op2));
            m_ReleaseButton.onClick.AddListener(OnRelease);
        }

        private void OnDisable()
        {
            m_LoadButton.onClick.RemoveAllListeners();
            m_LoadButton2.onClick.RemoveAllListeners();
            m_ReleaseButton.onClick.RemoveAllListeners();
        }

        private void OnLoad(Image image, ref AddressableTest.CustomAsyncOperation<Sprite> op)
        {
            // 既に読んでいたら先に解放
            op?.Release();
            op = AddressableTest.GetOperationHandle<Sprite>(m_KeyName);

            var currentOp = op;

            op.AsyncOperationHandle.Completed += handle =>
            {
                if (handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                {
                    image.sprite = handle.Result;
                }
            };
        }

        private void OnRelease()
        {
            m_Image.sprite = null;
            m_Image2.sprite = null;

            m_Op1?.Release();
            m_Op1 = null;

            m_Op2?.Release();
            m_Op2 = null;
        }

    }
}

