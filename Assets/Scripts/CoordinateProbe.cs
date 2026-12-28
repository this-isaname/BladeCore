using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CoordinateProbe : MonoBehaviour
{
    private void Start()
    {
        Debug.Log($"Vector3.forward{Vector3.forward}");
        Debug.Log($"transform.forward{transform.forward}");
        Debug.Log($"transform.TransformDirection(Vector3.forward){transform.TransformDirection(Vector3.forward)}");
        Debug.Log($"transform.TransformVector(Vector3.forward){transform.TransformVector(Vector3.forward)}");
        Debug.Log($"transform.TransformPoint(Vector3.forward){transform.TransformPoint(Vector3.forward)}");
        Debug.Log($"transform.InverseTransformPoint(transform.position){transform.InverseTransformPoint(transform.position)}");
    }
}
