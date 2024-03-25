using System.IO;
using UnityEngine;

public class LocalLoadManager : MonoBehaviour
{
    [SerializeField] private LocalLoadCell m_LocalLoadCellOrigin = null;
    [SerializeField] private Transform m_CreateContent = null;
    
    private void Awake()
    {
        string folderPath = UnityEngine.AddressableAssets.Addressables.RuntimePath+"/Asset";
        string[] files = Directory.GetFiles(folderPath);
        foreach (string file in files)
        {
            string fileName = Path.GetFileNameWithoutExtension(file);
            var instance = Instantiate(m_LocalLoadCellOrigin, m_CreateContent);
            instance.SetUp(fileName);
        }
    }
}
