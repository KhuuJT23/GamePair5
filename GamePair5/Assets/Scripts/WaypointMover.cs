using UnityEngine;
using System.Collections;
public class waypointmover : MonoBehaviour
{
    public Transform wayPointParent;
    public float moveSpeed = 2f;
    public float waitTime = 2f;
    public bool loopWayPoint = true;
    public bool canFlip = false;


    private Transform[] waypoints;
    private int currentWaypointIndex;
    private bool isWaiting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waypoints = new Transform[wayPointParent.childCount];

        for (int i = 0; i < wayPointParent.childCount; i++)
        {
            waypoints[i] = wayPointParent.GetChild(i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isWaiting)
        {
            return;
        }
        MoveToWaypoint();
    }

    void MoveToWaypoint()
    {
        Transform target = waypoints[currentWaypointIndex];

        transform.position = Vector2.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            StartCoroutine(WaitAtWaypoint());


        }
    }

    IEnumerator WaitAtWaypoint()
    {
        if (canFlip)
        {
            Vector3 Is = transform.localScale;
            Is.x *= -1f;
            transform.localScale = Is;
        }
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);

        currentWaypointIndex = loopWayPoint ? (currentWaypointIndex + 1) % waypoints.Length : Mathf.Min(currentWaypointIndex + 1, waypoints.Length - 1);

        isWaiting = false;
    }

}
