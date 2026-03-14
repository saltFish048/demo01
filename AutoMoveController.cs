using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoMoveController : MonoBehaviour
{
    // 移动相关参数
    public float moveSpeed = 2f;
    public float horizontalRange = 5f;
    public float verticalRange = 3f;
    public float pauseTime = 2f;

    // 动画相关参数（需与Animator的参数/动画名匹配）
    public Animator animator; // 角色的Animator组件（Inspector拖入）
    public string upAnimName = "PlayerUp";    // 向上动画名
    public string downAnimName = "PlayerDown";// 向下动画名
    public string rightAnimName = "PlayerRight";// 向右动画名
    public string leftAnimName = "PlayerLeft"; // 向左动画名
    public string idleAnimName = "PlayerStop";// 待机动画名

    private Vector3 initialPos;
    private Vector3 targetForward;
    private Vector3 targetBack;
    private bool isMovingForward = true;
    private float pauseStart;
    private bool isPausing = false;
    private string currentAnim = ""; // 当前播放的动画名


    void Start()
    {
        initialPos = transform.position;
        targetForward = new Vector3(
            initialPos.x + horizontalRange,
            initialPos.y + verticalRange,
            initialPos.z
        );
        targetBack = initialPos;

        // 自动获取Animator（若Inspector未拖入）
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (isPausing)
        {
            // 暂停阶段：播放待机动画
            PlayAnimation(idleAnimName);
            if (Time.time - pauseStart >= pauseTime)
            {
                isPausing = false;
                isMovingForward = !isMovingForward;
            }
            return;
        }

        Vector3 target = isMovingForward ? targetForward : targetBack;
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );

        // 计算移动方向，触发对应动画
        Vector3 moveDir = (target - transform.position).normalized;
        UpdateAnimation(moveDir);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            isPausing = true;
            pauseStart = Time.time;
        }
    }

    // 根据移动方向更新动画
    void UpdateAnimation(Vector3 moveDir)
    {
        string animToPlay = idleAnimName; // 默认待机

        // 判断移动方向，选择对应动画
        if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
        {
            // 水平移动优先（左右）
            animToPlay = moveDir.x > 0 ? rightAnimName : leftAnimName;
        }
        else
        {
            // 垂直移动优先（上下）
            animToPlay = moveDir.y > 0 ? upAnimName : downAnimName;
        }

        PlayAnimation(animToPlay);
    }

    // 播放动画（避免重复触发相同动画）
    void PlayAnimation(string animName)
    {
        if (currentAnim != animName && animator != null)
        {
            currentAnim = animName;
            animator.Play(animName);
        }
    }
}