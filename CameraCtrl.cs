using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//挂载到摄像机上
//功能包括截图控制 缩放 ,截取图片的开关,
//QE控制摄像机缩放 空格截图
public class CameraCtrl : MonoBehaviour
{
    [Header("截图参数")]
    //拖入动画资源
    //动画名 合成
    //[SerializeField] private animation synthesis;  fack
    //拖入一个摄像头资源
    //[SerializeField] private Camera camera; //fack
    public int captureWidth =200;  // 截图宽度
    public int captureHeight = 200; // 截图高度
    public int tileSize = 50; // 瓦片尺寸（像素），需能被截图宽高整除//fack 需要根据瓦片尺寸修改
    public string targetTag = "Target"; // 要检测的Tag //fack需要修改Tag
    private Texture2D texture;//所截取的图片的Texture2D资源

    private bool isCapture=true;//是否正在截图
    private bool isShow=false;//是否已经显示
    private bool isCheck=false;//是否检测到所截取的图片是否含有目标对象
    private RenderTexture captureRT; // 用于存储摄像机渲染结果的纹理
    public SpriteRenderer imageUI;   // 用于显示截图的UI
    void Start()
    {
        // 创建与截图尺寸匹配的RenderTexture
        captureRT = new RenderTexture(captureWidth, captureHeight, 24);
    }
    //显示图片
    void showCapture(){
        //此处需要调用拖拽的摄像头 fack
        imageUI.gameObject.SetActive(true);
        // 临时保存当前激活的RenderTexture，避免影响后续渲染
        RenderTexture currentRT = RenderTexture.active;
        
        // 将摄像机的渲染目标设置为我们创建的captureRT（如果需要截取当前相机画面，这步很重要）
        GetComponent<Camera>().targetTexture = captureRT;
        // 手动渲染一帧到captureRT
        GetComponent<Camera>().Render();
        // 将激活的RenderTexture切换到captureRT，以便读取像素
        RenderTexture.active = captureRT;

        // 创建Texture2D来存储像素数据
        Texture2D texture2D = new Texture2D(captureWidth, captureHeight, TextureFormat.RGB24, false);
        texture=texture2D;
        // 从RenderTexture读取像素数据（此时读取的是captureRT中的内容）
        texture2D.ReadPixels(new Rect(0, 0, captureWidth, captureHeight), 0, 0);
        texture2D.Apply(); // 应用像素数据（必须调用，否则纹理可能为空）

        // 将Texture2D转换为Sprite
        Sprite captureSprite = Sprite.Create(
            texture2D,
            new Rect(0, 0, texture2D.width, texture2D.height), // 显示整个纹理
            new Vector2(0.5f, 0.5f) // 中心点设为中心
        );

        // 赋值给SpriteRenderer
        imageUI.sprite = captureSprite;

        // 恢复原始的RenderTexture设置，避免影响相机正常渲染
        GetComponent<Camera>().targetTexture = null;
        RenderTexture.active = currentRT;

        Debug.Log("截图显示成功！");
    }
    // 检测所有瓦片区域是否包含指定Tag的物体
    private bool CheckTilesForTag(Camera camera, Texture2D texture)
    {
        int tileCountX = captureWidth / tileSize; // X方向瓦片数量
        int tileCountY = captureHeight / tileSize; // Y方向瓦片数量

        for (int y = 0; y < tileCountY; y++)
        {
            for (int x = 0; x < tileCountX; x++)
            {
                // 计算瓦片在图片中的像素坐标（左下角为原点）
                int pixelX = x * tileSize;
                int pixelY = y * tileSize;

                // 将图片像素坐标转换为场景中的世界坐标
                Vector3 worldPoint = PixelToWorldPoint(camera, pixelX, pixelY, texture);

                // 检测该瓦片中心区域是否有目标Tag物体（可根据需要调整检测范围）
                Collider2D[] colliders = Physics2D.OverlapCircleAll(worldPoint, tileSize * 0.5f);
                foreach (var collider in colliders)
                {
                    //targetTag填写添加的Tag
                    if (collider.CompareTag(targetTag))
                    {
                        return true; // 找到目标，直接返回true
                    }
                }
            }
        }
        return false; // 所有瓦片都不包含目标
    }
    // 将图片像素坐标转换为场景世界坐标
    private Vector3 PixelToWorldPoint(Camera camera, int pixelX, int pixelY, Texture2D texture)
    {
        // 计算像素在屏幕上的归一化坐标（0~1）
        float normalizedX = (pixelX + tileSize * 0.5f) / texture.width; // 瓦片中心点X
        float normalizedY = (pixelY + tileSize * 0.5f) / texture.height; // 瓦片中心点Y

        // 将归一化坐标转换为世界坐标（使用相机的近平面）
        return camera.ViewportToWorldPoint(new Vector3(normalizedX, normalizedY, camera.nearClipPlane));
    }
    //关闭图片
    void hideCapture(){
        imageUI.gameObject.SetActive(false);
    }
    // 摄像机缩放 Q E控制摄像机大小
    private void CameraSizeCtrl()
    {
        //Q缩小 E放大
        KeyCode Ekey = KeyCode.E;
        KeyCode Qkey = KeyCode.Q;
        //检查到按下指定按键
        if(Input.GetKeyDown(Ekey)){
            transform.localScale += Vector3.one * 0.1f;
        }else if(Input.GetKeyDown(Qkey)){
            transform.localScale -= Vector3.one * 0.1f;
        }
    }
    void Update(){
        //检测是否在拍照这个状态
        if(isCapture){
            CameraSizeCtrl();
        }
        //检测有没有按下空格截图按键
        if (Input.GetKeyDown(KeyCode.Space)){
            //如果没显示图片
            if(!isShow){
                showCapture();
                isShow=true;
                isCheck=CheckTilesForTag(GetComponent<Camera>(),texture);
                if(isCheck){
                    //已经检查到有目标像素
                    //播放梯子合成的动画 fack
                }
            }else{
                //已显示要关闭图片
                hideCapture();
                isShow=false;
            }
        }
    }
    void OnDisable()
    {
        // 释放RenderTexture资源
        if (captureRT != null)
            Destroy(captureRT);
    }
}