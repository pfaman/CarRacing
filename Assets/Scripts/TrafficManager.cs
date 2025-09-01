using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    [SerializeField] Transform[] m_lanes;
    [SerializeField] GameObject[] m_trafficvehicles;


    private void Start()
    {
        StartCoroutine(TrafficSpawner());
    }
    IEnumerator TrafficSpawner()
    {
        yield return new WaitForSeconds(2f);
        while (true)
        {
            int l_randomLaneIndex = Random.Range(0, m_lanes.Length);
            int l_randomVehicleIndex = Random.Range(0, m_lanes.Length);
            Instantiate(m_trafficvehicles[l_randomVehicleIndex], m_lanes[l_randomLaneIndex].position, Quaternion.identity);
            yield return new WaitForSeconds(2f);

        }
    }
}
