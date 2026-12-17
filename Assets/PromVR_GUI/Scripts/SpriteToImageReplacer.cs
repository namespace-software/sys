using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpriteToImageReplacer : MonoBehaviour
{
    [ContextMenu("Replace")]
    public void Replace()
    {
        var spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var spriteRenderer in spriteRenderers)
        {
            Image image = spriteRenderer.gameObject.AddComponent<Image>();
            image.sprite = spriteRenderer.sprite;
            image.color = spriteRenderer.color;
            DestroyImmediate(spriteRenderer);
        }
    }
}
