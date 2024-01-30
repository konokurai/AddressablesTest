using System.IO;
using System;
using Microsoft.CodeAnalysis;
using Microsoft.CSharp;
using Microsoft.CodeAnalysis;
using UnityEngine;

public class StreamIO
{
    public static Texture2D DuplicateTexture(Texture2D original)
    {
        RenderTexture rt = RenderTexture.GetTemporary(original.width, original.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
        Graphics.Blit(original, rt);

        Texture2D duplicate = new Texture2D(original.width, original.height, TextureFormat.RGBA32, original.mipmapCount > 1);
        RenderTexture.active = rt;
        duplicate.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        duplicate.Apply();
        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(rt);

        return duplicate;
    }
}
