using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCar : MonoBehaviour
{
    [SerializeField] Transform m_carTransform;
    //[SerializeField] Transform m_cameraPointTransform;
    void Update()
    {
        transform.LookAt(m_carTransform);
        // transform.position = m_cameraPointTransform.position;
    }
}
