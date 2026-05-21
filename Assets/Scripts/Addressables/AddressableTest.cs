using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;

using UnityEngine.ResourceManagement.AsyncOperations;
using Image = UnityEngine.UI.Image;

public class AddressableTest : MonoBehaviour
{
    public class CustomAsyncOperation<T>
    {
        public AsyncOperationHandle<T> AsyncOperationHandle { get; }


        public CustomAsyncOperation(AsyncOperationHandle<T> handle)
        {
            AsyncOperationHandle = handle;
            handle.Completed += (_handle) =>
            {
                // 読み込み失敗
                if (_handle.Status == AsyncOperationStatus.Failed)
                {
                    throw new InvalidOperationException("アドレッサブルアセットが読み込めませんでした。", _handle.OperationException);
                }
            };
        }

        public void Release()
        {
            if (AsyncOperationHandle.IsValid())
            {
                Addressables.Release(AsyncOperationHandle);//ハンドルの解放
            }
        }
    }


    private const string HTTPS = "https://dev01.scn-hbc-arrow.net/downloadresources/Test/Addressables/";

    private const string ResourceFileName = "catalog_Data.json";

    private const string CACHE_PATH = "/Asset/";

    private static Dictionary<string, Sprite> m_SpriteCache = new();

    private void Start()
    {
        StartCoroutine(ChangeRemoteCatalog());
    }

    public static CustomAsyncOperation<T> GetOperationHandle<T>(string key)
    {
        var handle = Addressables.LoadAssetAsync<T>(key);
        return new CustomAsyncOperation<T>(handle);
    }

    public static void CacheLoadImageAsset(AsyncOperationHandle<Sprite> handle, string Key)
    {
        string filePath = UnityEngine.AddressableAssets.Addressables.RuntimePath + CACHE_PATH + Key + ".bytes";
        SaveAssetToFile(handle.Result, filePath);
    }

    /// <summary>
    /// ROMにCacheする
    /// </summary>
    /// <param name="imageAsset"></param>
    /// <param name="filePath"></param>
    private static void SaveAssetToFile(Sprite imageAsset, string filePath)
    {
        Texture2D texture = imageAsset.texture;

        Texture2D uncompressedTexture = StreamIO.DuplicateTexture(texture);

        byte[] pngData = uncompressedTexture.EncodeToPNG();

        //ファイルの生成等
        string directory = Path.GetDirectoryName(filePath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // ファイルにバイナリデータを保存
        File.WriteAllBytes(filePath, pngData);

        Debug.Log("Texture saved to: " + filePath);
    }

    /// <summary>
    /// RAMにCacheする
    /// </summary>
    public static void LoadSprite(Image targetImage, string key, Action callBack)
    {
        if (m_SpriteCache.ContainsKey(key))
        {
            targetImage.sprite = m_SpriteCache[key];
        }
        else
        {
            callBack?.Invoke();
        }

    }



    public static void CacheClear()
    {
        /*var res = UnityEngine.Caching.ClearCache();
        if (res)
        {
            Debug.Log($"Clear cache!");
        }
        else
        {
            Debug.Log($"Cache clear failed.");
        }*/
    }

    /// <summary>
    /// カタログの取得
    /// </summary>
    /// <returns></returns>
    private IEnumerator ChangeRemoteCatalog()
    {
        Debug.Log($"ResourceURL {HTTPS}");

        var newPath = HTTPS + ResourceFileName;
        var handle = Addressables.LoadContentCatalogAsync(newPath, true);
        handle.Completed += (_handle) =>
        {
            if (_handle.Status == AsyncOperationStatus.Succeeded)
            {
                Debug.Log($"Add RemoteCatalog Paht : {newPath}");
                Debug.Log($"{UnityEngine.AddressableAssets.Addressables.RuntimePath}");
                OnCatalogLoaded(_handle);
            }
            else
            {
                Debug.Log("通らなかった");
            }
        };
        yield return handle;
    }

    private void OnCatalogLoaded(AsyncOperationHandle<IResourceLocator> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            IResourceLocator resourceLocator = handle.Result;

            // カタログ内のすべてのKeyを取得
            foreach (var key in resourceLocator.Keys)
            {
                Debug.Log("Asset Key: " + key);
            }
        }
        else
        {
            Debug.LogError("Failed to load catalog: " + handle.OperationException);
        }
    }

    public static Sprite LoadSpriteFormFile(string key)
    {
        string filePath = UnityEngine.AddressableAssets.Addressables.RuntimePath + CACHE_PATH + key + ".bytes";

        if (File.Exists(filePath))
        {
            // ファイルからバイナリデータを読み込んでSpriteに変換
            byte[] spriteData = File.ReadAllBytes(filePath);
            return DeserializeSprite(spriteData);
        }
        else
        {
            Debug.LogError("Sprite file not found: " + filePath);
            return null;
        }
    }

    public static Sprite DeserializeSprite(byte[] spriteData)
    {
        // バイトデータをTexture2Dに変換
        Texture2D texture = LoadTextureFromBytes(spriteData);

        // Texture2DからSpriteを作成
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

        return sprite;

    }

    private static Texture2D LoadTextureFromBytes(byte[] textureData)
    {
        // バイトデータをTexture2Dに変換
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(textureData); // LoadImageメソッドはPNG, JPEG, GIFなどに対応

        return texture;
    }

}
