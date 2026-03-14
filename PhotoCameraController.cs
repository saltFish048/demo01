using UnityEngine;
using System.IO;
using System.Collections;

public class PhotoCameraController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public string photoPrefix = "Photo_";
    private string albumDir; // 持久化路径下的“album”文件夹

    private Camera photoCamera;
    private RenderTexture renderTexture;
    public GameObject photoFrame; // 拍照时隐藏的相框（Inspector拖入）

    // 【关键】拖入挂载“PhotoGalleryHandler”脚本的GameObject
    public PhotoGalleryHandler photoGallery;

    // 【新增】拍照音效相关
    public AudioClip shutterSound; // 拍照音效片段（Inspector拖入）
    private AudioSource audioSource; // 播放音效的组件


    void Start()
    {
        // 初始化拍照相机和RenderTexture
        photoCamera = GetComponent<Camera>();
        renderTexture = new RenderTexture(photoCamera.pixelWidth, photoCamera.pixelHeight, 24);
        photoCamera.targetTexture = renderTexture;

        // 初始化“持久化路径/album”文件夹
        albumDir = Path.Combine(Application.persistentDataPath, "album");
        if (!Directory.Exists(albumDir))
        {
            Directory.CreateDirectory(albumDir); // 自动创建文件夹
        }
        // 【新增】初始化AudioSource组件（用于播放音效）
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            // 如果没有AudioSource组件，自动添加
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        // 配置AudioSource（不循环、不自动播放）
        audioSource.loop = false;
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        // WASD移动逻辑（保持不变）
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(horizontal, vertical, 0) * moveSpeed * Time.deltaTime);

        // 空格键拍照
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(TakePhoto());
        }
    }

    IEnumerator TakePhoto()
    {
        // 1. 隐藏相框（拍照时更美观）
        if (photoFrame != null)
        {
            photoFrame.SetActive(false);
        }
        // 【新增】播放拍照音效（在拍照瞬间触发）
        if (shutterSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shutterSound); // 用PlayOneShot播放一次性音效
        }

        // 2. 等待一帧，确保相机渲染完成
        yield return new WaitForEndOfFrame();

        // 3. 生成照片纹理
        Texture2D tex = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
        RenderTexture.active = renderTexture;
        tex.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        tex.Apply();
        RenderTexture.active = null;

        // 4. 拼接“持久化路径/album/唯一文件名.png”
        string fileName = photoPrefix + System.DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".png";
        string fullPath = Path.Combine(albumDir, fileName);

        // 5. 保存照片为PNG
        File.WriteAllBytes(fullPath, tex.EncodeToPNG());
        Debug.Log("照片保存到：" + fullPath);
        Destroy(tex); // 释放Texture内存，避免泄漏

        // 6. 恢复显示相框
        if (photoFrame != null)
        {
            photoFrame.SetActive(true);
        }

        // 7. 通知画廊“新增照片”，实时刷新缩略图
        if (photoGallery != null)
        {
            photoGallery.AddNewPhoto(fullPath);
        }
    }

    void OnDestroy()
    {
        // 释放RenderTexture资源
        if (renderTexture != null)
        {
            renderTexture.Release();
            renderTexture = null;
        }
    }
}