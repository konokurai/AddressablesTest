using UnityEditor;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;

public class CustomAddressablesBuild
{
    
    /// <summary>
    /// Editor上でもビルド出来るように
    /// </summary>
    [MenuItem("Tools/AddressableBuild")]
    public static void EditorAddressableBuild()
    {
        BuildAddressable();
    }
    
    /// <summary>
    /// CIツール用
    /// </summary>
    public static void BuildAddressables()
    {
        BuildAddressable();
    }

    private static void BuildAddressable()
    {
           
        // Addressablesのビルド
        AddressableAssetSettings.BuildPlayerContent();
        
        //後片付け
        CleanContent();
    }

    private static void CleanContent()
    {
        
        AddressableAssetSettings.CleanPlayerContent();
    }
    
}
