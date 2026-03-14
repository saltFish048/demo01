using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathTrail : MonoBehaviour
{
    // LineRenderer组件（用于绘制红线）
    private LineRenderer lineRenderer;
    // 存储路径顶点的列表
    private List<Vector3> pathPoints = new List<Vector3>();
    // 顶点之间的最小距离（小于此距离不新增顶点，避免过多顶点影响性能）
    public float minDistanceBetweenPoints = 0.5f;
    // 红线的宽度
    public float lineWidth = 0.1f;
    // 红线的颜色
    public Color lineColor = Color.red;
    // 材质（可选，若需自定义红线外观）
    public Material lineMaterial;

    void Start()
    {
        // 为当前对象添加LineRenderer组件
        lineRenderer = gameObject.AddComponent<LineRenderer>();

        // 配置LineRenderer的基础属性
        lineRenderer.widthMultiplier = lineWidth;
        lineRenderer.positionCount = 0; // 初始顶点数为0
        lineRenderer.useWorldSpace = true; // 使用世界坐标（适配场景位置）

        // 若指定了材质，使用自定义材质；否则用默认材质
        if (lineMaterial != null)
        {
            lineRenderer.material = lineMaterial;
        }
        else
        {
            // 创建临时材质（默认红色）
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.material.color = lineColor;
        }
    }

    void Update()
    {
        // 记录当前角色位置（Y轴设为0，确保线在地面）
        Vector3 currentPos = new Vector3(transform.position.x, 0, transform.position.z);

        // 首次添加顶点，或与最后一个顶点距离足够大时，才新增顶点
        if (pathPoints.Count == 0 ||
            Vector3.Distance(currentPos, pathPoints[pathPoints.Count - 1]) > minDistanceBetweenPoints)
        {
            pathPoints.Add(currentPos);
            lineRenderer.positionCount = pathPoints.Count;
            lineRenderer.SetPositions(pathPoints.ToArray());
        }
    }
}
