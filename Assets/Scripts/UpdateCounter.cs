using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateCounter : MonoBehaviour
{
    bool isCounting;
    int updateCount, fixedUpdateCount, lateUpdateCount;
    float elapsedTime;

    private void Awake()
    {
        isCounting = true;
    }
    private void Update()
    {
        if (isCounting)
        {
            elapsedTime += Time.deltaTime;
            updateCount++;
        }
        if(Time.frameCount <= 10)
        {
            Debug.Log($"第{Time.frameCount}帧，Update执行次数：{updateCount}");
        }
    }

    private void FixedUpdate()
    {
        if (isCounting)
        {
            fixedUpdateCount++;
        }
        if (Time.frameCount <= 10)
        {
            Debug.Log($"第{Time.frameCount}帧，FixedUpdate执行次数：{fixedUpdateCount}");
        }
    }

    private void LateUpdate()
    {
        if (isCounting)
        {
            lateUpdateCount++;
        }
        if (Time.frameCount <= 10)
        {
            Debug.Log($"第{Time.frameCount}帧，LateUpdate执行次数：{lateUpdateCount}");
        }
        if (isCounting && elapsedTime >= 2)
        {
            isCounting = false;
            Debug.Log($"实际运行时间：{elapsedTime}");
            Debug.Log($"Update执行次数：{updateCount}");
            Debug.Log($"FixedUpdate执行次数：{fixedUpdateCount}");
            Debug.Log($"LateUpdate执行次数：{lateUpdateCount}");
            Debug.Log($"平均FPS：{updateCount/elapsedTime}");
        }
    }
}
