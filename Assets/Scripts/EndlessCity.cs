using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndlessCity : MonoBehaviour
{
    [SerializeField] Transform m_playerCarTransform;
    [SerializeField] Transform m_otherCityTransform;
    [SerializeField] float m_halfLength;
    
    void Update()
    {
        if(m_playerCarTransform.transform.position.z > transform.position.z + m_halfLength + 10f)
        {
            transform.position = new Vector3(0, 0, m_otherCityTransform.transform.position.z + m_halfLength * 2);
        }
    }
}
