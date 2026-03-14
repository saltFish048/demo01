using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JPhotoController : MonoBehaviour
{
    [Header("相机设置")]
    public Camera photoCamera; // 拍照专用相机
    public float moveSpeed = 5f; // 相机移动速度

    [Header("UI引用")]
    public RawImage photoScreen; // 拍照预览屏幕
    public GameObject galleryPanel; // 图库面板
    public Transform thumbnailParent; // 缩略图父物体（GalleryPanel内的Grid）
    public Button thumbnailPrefab; // 缩略图预制体

    private List<Texture2D> savedPhotos = new List<Texture2D>(); // 存储拍过的照片
    private RenderTexture photoRT; // 相机渲染纹理


    void Start()
    {
        // 初始化渲染纹理（如果未在Inspector赋值）
        photoRT = photoCamera.targetTexture;
        if (photoRT == null)
        {
            photoRT = new RenderTexture(1024, 768, 24);
            photoCamera.targetTexture = photoRT;
            photoScreen.texture = photoRT;
        }

        // 隐藏图库面板
        galleryPanel.SetActive(false);
    }

    void Update()
    {
        // 1. WASD控制相机移动
        float h = Input.GetAxis("Horizontal"); // A/D左右
        float v = Input.GetAxis("Vertical");   // W/S上下
        Vector3 moveDir = new Vector3(h, v, 0) * moveSpeed * Time.deltaTime;
        photoCamera.transform.Translate(moveDir);


        // 2. 空格拍照
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakePhoto();
        }
    }

    // 拍照逻辑：将RenderTexture转为Texture2D并保存
    void TakePhoto()
    {
        // 1. 读取RenderTexture的像素数据
        RenderTexture.active = photoRT;
        Texture2D photo = new Texture2D(photoRT.width, photoRT.height, TextureFormat.RGB24, false);
        photo.ReadPixels(new Rect(0, 0, photoRT.width, photoRT.height), 0, 0);
        photo.Apply();
        RenderTexture.active = null; // 重置

        // 2. 保存照片到列表
        savedPhotos.Add(photo);
        Debug.Log("拍照成功！已保存 " + savedPhotos.Count + " 张照片");

        // 3. 生成缩略图到图库
        CreateThumbnail(photo);
    }

    // 创建缩略图并添加到图库
    void CreateThumbnail(Texture2D photo)
    {
        // 实例化缩略图按钮
        Button thumbnail = Instantiate(thumbnailPrefab, thumbnailParent);
        thumbnail.gameObject.SetActive(true);

        // 设置缩略图图片
        Image img = thumbnail.GetComponent<Image>();
        img.sprite = Sprite.Create(
            photo,
            new Rect(0, 0, photo.width, photo.height),
            new Vector2(0.5f, 0.5f)
        );

        // 点击缩略图可放大查看（可选）
        thumbnail.onClick.AddListener(() =>
        {
            // 这里可以打开一个大图面板显示照片，简化版可跳过
        });
    }

    // 打开/关闭图库（绑定到GalleryButton的OnClick）
    public void ToggleGallery()
    {
        galleryPanel.SetActive(!galleryPanel.activeSelf);
    }
}

