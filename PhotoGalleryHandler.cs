using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections.Generic;

public class PhotoGalleryHandler : MonoBehaviour
{
    [Header("UI引用")]
    public Transform thumbnailContent;   // 缩略图容器（ScrollView的Content）
    public GameObject thumbnailPrefab;  // 缩略图预制体（含Image+Button）
    public GameObject fullsizePrefab;   // 大图预制体（含Image+Button）
    private string photoSavePath;       // 照片保存路径（运行时动态设置）

    // 图库面板与Toggle
    public GameObject galleryPanel;     // 图库根面板
    public Toggle galleryToggle;        // 控制显隐的Toggle

    private List<string> photoPaths = new List<string>(); // 照片路径列表
    private GameObject currentFullsize; // 当前显示的大图

    void Start()
    {
        // 1. 设置“持久化路径/album”为保存目录
        photoSavePath = Path.Combine(Application.persistentDataPath, "album");

        // 2. 确保“album”文件夹存在（不存在则创建）
        if (!Directory.Exists(photoSavePath))
        {
            Directory.CreateDirectory(photoSavePath);
        }
        else
        {
            // 【新增】如果文件夹已存在，删除其中所有照片（实现“每次启动清空图库”）
            string[] oldPhotos = Directory.GetFiles(photoSavePath);
            foreach (string photoPath in oldPhotos)
            {
                File.Delete(photoPath);
            }
        }

        // 绑定Toggle事件 + 初始显隐（原有逻辑保持不变）
        if (galleryToggle != null)
        {
            galleryToggle.onValueChanged.AddListener(OnGalleryToggle);
            galleryPanel.SetActive(galleryToggle.isOn);
        }

        // 初始显示时刷新缩略图（原有逻辑保持不变）
        if (galleryPanel.activeSelf)
        {
            RefreshThumbnails();
        }
    }

    // Toggle状态变化回调
    private void OnGalleryToggle(bool isOn)
    {
        galleryPanel.SetActive(isOn);
        if (isOn) RefreshThumbnails(); // 显示时刷新
        else HideFullsizeImage();      // 隐藏时关闭大图
    }

    // 刷新所有缩略图
    public void RefreshThumbnails()
    {
        // 清除旧缩略图
        foreach (Transform child in thumbnailContent) Destroy(child.gameObject);
        photoPaths.Clear();

        // 读取持久化路径下的所有照片
        if (Directory.Exists(photoSavePath))
        {
            foreach (string file in Directory.GetFiles(photoSavePath))
            {
                if (file.EndsWith(".png") || file.EndsWith(".jpg"))
                {
                    photoPaths.Add(file);
                    CreateThumbnail(file);
                }
            }
        }
    }

    // 创建单个缩略图 + 绑定点击事件
    private void CreateThumbnail(string photoPath)
    {
        GameObject thumbnail = Instantiate(thumbnailPrefab, thumbnailContent);
        thumbnail.name = "Thumbnail_" + Path.GetFileName(photoPath);

        // 加载图片到缩略图
        Image thumbImg = thumbnail.GetComponent<Image>();
        if (thumbImg != null && File.Exists(photoPath))
        {
            byte[] data = File.ReadAllBytes(photoPath);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(data);
            thumbImg.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }

        // 绑定“点击显示大图”
        Button btn = thumbnail.GetComponent<Button>();
        if (btn != null)
        {
            string path = photoPath;
            btn.onClick.AddListener(() => ShowFullsizeImage(path));
        }
    }

    // 显示大图（居中+加载原图+层级设置）
    private void ShowFullsizeImage(string photoPath)
    {
        // 销毁旧大图
        if (currentFullsize != null) Destroy(currentFullsize);

        // 实例化新大图（父级为Canvas，确保最上层）
        currentFullsize = Instantiate(fullsizePrefab, FindObjectOfType<Canvas>().transform);
        currentFullsize.name = "FullsizeImage";

        // 调整位置为Canvas中心
        RectTransform rt = currentFullsize.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(1788, 950); // 可自定义尺寸
        }

        // 加载原图
        Image fullImg = currentFullsize.GetComponent<Image>();
        if (fullImg != null && File.Exists(photoPath))
        {
            byte[] data = File.ReadAllBytes(photoPath);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(data);
            fullImg.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }

        // 设置大图层级（最上层）
        Canvas canvas = currentFullsize.GetComponent<Canvas>();
        if (canvas == null) canvas = currentFullsize.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = 100;

        // 绑定“关闭大图”按钮
        Button closeBtn = currentFullsize.GetComponent<Button>();
        if (closeBtn != null)
        {
            closeBtn.onClick.AddListener(HideFullsizeImage);
        }
    }

    // 隐藏大图
    private void HideFullsizeImage()
    {
        if (currentFullsize != null)
        {
            Destroy(currentFullsize);
            currentFullsize = null;
        }
    }

    // 外部调用：新增照片后刷新画廊
    public void AddNewPhoto(string newPhotoPath)
    {
        photoPaths.Add(newPhotoPath);
        if (galleryPanel.activeSelf) RefreshThumbnails();
    }

    // 鼠标左键点击关闭大图
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) HideFullsizeImage();
    }
}