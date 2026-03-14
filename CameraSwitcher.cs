using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    // 引用场景中的两个相机
    public Camera mainCamera;   // 上帝视角相机
    public Camera sightCamera;  // 第一人称视角相机

    void Start()
    {
        // 初始状态：启用“上帝视角”，禁用“第一人称视角”
        mainCamera.gameObject.SetActive(true);
        sightCamera.gameObject.SetActive(false);
    }

    void Update()
    {
        // 检测【J键】按下（仅在按键“按下的瞬间”触发一次）
        if (Input.GetKeyDown(KeyCode.J))
        {
            // 切换两个相机的“激活状态”（A激活则B禁用，反之亦然）
            mainCamera.gameObject.SetActive(!mainCamera.gameObject.activeSelf);
            sightCamera.gameObject.SetActive(!sightCamera.gameObject.activeSelf);
        }
    }
}
