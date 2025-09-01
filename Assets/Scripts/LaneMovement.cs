using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaneMovement : MonoBehaviour
{
    [SerializeField] Transform m_playerCarTransform;
    [SerializeField] float offset = -5f;


    private void LateUpdate()
    {
        Vector3 l_cameraPos = transform.position;
        l_cameraPos.z = m_playerCarTransform.position.z + offset;
        transform.position = l_cameraPos;
    }


}
