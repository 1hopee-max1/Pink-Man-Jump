using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointFollower : MonoBehaviour
{
    [SerializeField] private GameObject[] waypoints; //路点数组
    private int currentWaypointIndex = 0; //正在前往第几个路点

    [SerializeField] private float speed = 2f; //移动速度
    // Update is called once per frame
    void Update()//每桢的逻辑
    {
        if (Vector2.Distance(waypoints[currentWaypointIndex].transform.position, transform.position)< .1f)
        {
            currentWaypointIndex++; //到达路点后前往下一个路点
            if(currentWaypointIndex >= waypoints.Length)//如果走到最后一个回到第一个
            {
                currentWaypointIndex = 0;
            }
        }
        //自身位置，目标路点位置，每帧移动距离
        transform.position = Vector2.MoveTowards(transform.position, waypoints[currentWaypointIndex].transform.position, Time.deltaTime * speed);//让物体向路点移动
    }
}
