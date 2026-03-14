using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MatchCameraTexture : MonoBehaviour
{
    public Camera photoCamera; // 拖拽赋值：PhotoCamera
    public RawImage photoScreen; // 拖拽赋值：PhotoScreen

    void Start()
    {
        // 获取相机的目标渲染纹理
        RenderTexture renderTexture = photoCamera.targetTexture;
        if (renderTexture != null)
        {
            // 调整RawImage的RectTransform尺寸为渲染纹理的宽高
            RectTransform rt = photoScreen.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(renderTexture.width, renderTexture.height);
        }
    }
}
