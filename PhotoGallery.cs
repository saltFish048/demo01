using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PhotoGallery : MonoBehaviour
{
    public GameObject galleryPanel;
    public Toggle galleryToggle;
    public Transform content;
    public GameObject photoPrefab;
    // 显示大图的预制体
    public GameObject fullSizePhotoPrefab;
    // 存储当前显示的大图对象
    private GameObject currentFullSizePhoto;

    private string photoSavePath;
    private List<string> currentSessionPhotos = new List<string>();

    void Start()
    {
        photoSavePath = "Assets/album/";
        galleryPanel.SetActive(false);
        galleryToggle.isOn = false;
        galleryToggle.onValueChanged.AddListener(OnGalleryToggle);
    }

    private void OnGalleryToggle(bool isOn)
    {
        galleryPanel.SetActive(isOn);
        if (isOn)
        {
            RefreshGallery();
        }
    }

    public void RefreshGallery()
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        foreach (string photoPath in currentSessionPhotos)
        {
            if (File.Exists(photoPath))
            {
                CreatePhotoThumbnail(photoPath);
            }
        }
    }

    private void CreatePhotoThumbnail(string photoPath)
    {
        GameObject thumbnail = Instantiate(photoPrefab, content);
        Image img = thumbnail.GetComponent<Image>();

        // 加载图片（原有逻辑）
        byte[] fileData = File.ReadAllBytes(photoPath);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(fileData);
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
        img.sprite = sprite;

        // 设置缩略图的显示层级为99
        // 获取或添加Canvas组件（确保UI元素有Canvas控制层级）
        Canvas canvas = thumbnail.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = thumbnail.AddComponent<Canvas>();
            canvas.overrideSorting = true; // 允许覆盖父级Canvas的层级设置
        }
        canvas.sortingOrder = 99; // 层级设为99

        // 缩略图按钮逻辑（原有）
        Button btn = thumbnail.GetComponent<Button>();
        if (btn != null)
        {
            string path = photoPath;
            btn.onClick.AddListener(() => ShowFullSizePhoto(path));
        }
    }

    public void ShowFullSizePhoto(string photoPath)
        
    {
        Debug.Log("点击缩略图，进入 ShowFullSizePhoto，路径：" + photoPath);
        if (currentFullSizePhoto != null)
        {
            Destroy(currentFullSizePhoto);
        }

        // 实例化大图
        Debug.Log("Before instantiate full size photo prefab");
        currentFullSizePhoto = Instantiate(fullSizePhotoPrefab, transform.parent);
        Debug.Log("After instantiate full size photo prefab");
        Image fullSizeImg = currentFullSizePhoto.GetComponent<Image>();

        // 加载图片（原有逻辑）
        byte[] fileData = File.ReadAllBytes(photoPath);
        Texture2D tex = new Texture2D(2, 2);
        tex.LoadImage(fileData);
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
        fullSizeImg.sprite = sprite;

        // 设置大图的显示层级为99
        Canvas canvas = currentFullSizePhoto.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = currentFullSizePhoto.AddComponent<Canvas>();
            canvas.overrideSorting = true; // 覆盖父级层级
        }
        canvas.sortingOrder = 99; // 层级设为99

        // 显示大图（原有逻辑）
        currentFullSizePhoto.SetActive(true);
        CanvasGroup canvasGroup = currentFullSizePhoto.GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1;
        }

        // 关闭按钮逻辑（原有）
        Button closeBtn = currentFullSizePhoto.GetComponent<Button>();
        if (closeBtn != null)
        {
            closeBtn.onClick.AddListener(HideFullSizePhoto);
        }

        Debug.Log("Show full size photo: " + photoPath);
    }
    private void HideFullSizePhoto()
    {
        if (currentFullSizePhoto != null)
        {
            Destroy(currentFullSizePhoto);
            currentFullSizePhoto = null;
        }
    }

    public void AddNewPhoto(string photoPath)
    {
        currentSessionPhotos.Add(photoPath);
    }
}