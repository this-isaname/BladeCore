using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifecycleProbe : MonoBehaviour
{
    bool permission;
    private void Awake()
    {
        Debug.Log($"{gameObject.name}执行了Awake");
    }

    private void OnEnable()
    {
        Debug.Log($"{gameObject.name}执行了OnEnable");
        permission = true;
    }

    private void Start()
    {
        Debug.Log($"{gameObject.name}执行了Start");
    }

    private void Update()
    {
        if (permission)
        {
            Debug.Log($"{gameObject.name}执行了Update，当前帧号{Time.frameCount}");
            permission = false;
        }
    }

    private void OnDisable()
    {
        Debug.Log($"{gameObject.name}执行了OnDisable");
    }

    private void OnDestroy()
    {
        Debug.Log($"{gameObject.name}执行了OnDestroy");
    }
}
