using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhoneCtrl : MonoBehaviour
{
    [Header("UI控制设置")]
    [SerializeField] private GameObject Phone;          // 要控制的手机对象
    [SerializeField] private KeyCode toggleKey = KeyCode.E; // 切换按键 控制手机开关的按键 
    [SerializeField] private bool isOpen = false;      // 初始状态 开关

    [Header("音频反馈")]
    [SerializeField] private AudioClip toggleSound;        // 切换音效

    private AudioSource audioSource;

    void Start()
    {
        // 初始化开关状态
        if (Phone != null)
            Phone.SetActive(isOpen);
        
        // 获取或创建音频源组件
        if (!TryGetComponent<AudioSource>(out audioSource))
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        // 检测按键输入
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleUI();
        }
        //不是打开状态
        if(isOpen==false){
            ShowPhone();
        }else{
            HidePhone();
        }
    }

    /// <summary>
    /// 切换UI显示状态
    /// </summary>
    public void ToggleUI()
    {
        if (Phone == null) return;

        bool newState = !Phone.activeSelf;
        Phone.SetActive(newState);
        
        PlayToggleSound();
        Debug.Log($"UI状态切换为: {newState}");
    }

    /// <summary>
    /// 显示手机
    /// </summary>
    public void ShowPhone()
    {
        if (Phone != null)
        {
            Phone.SetActive(true);
            PlayToggleSound();
        }
    }

    /// <summary>
    /// 隐藏手机
    /// </summary>
    public void HidePhone()
    {
        if (Phone != null)
        {
            Phone.SetActive(false);
            PlayToggleSound();
        }
    }

    /// <summary>
    /// 设置特定状态
    /// </summary>
    public void SetPhoneActive(bool state)
    {
        if (Phone != null)
        {
            Phone.SetActive(state);
            if (state) PlayToggleSound();
        }
    }

    private void PlayToggleSound()
    {
        if (toggleSound != null && audioSource != null)
        {
            //只播放一次
            audioSource.PlayOneShot(toggleSound);
        }
    }

    // 用于按钮事件的简化方法
    public void OnButtonToggle()
    {
        ToggleUI();
    }
}