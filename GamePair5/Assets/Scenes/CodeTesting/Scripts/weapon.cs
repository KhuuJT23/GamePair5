using UnityEngine;

public class weapon : MonoBehaviour
{
    public Torture input;
    public int current = 0;
    public int speed;
    public Transform[] waypoint;
    public int delay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Invoke("weaponMove", delay);
        
           
        
    }
    void weaponMove()
    {
        Transform point = waypoint[current];
        transform.position = Vector2.MoveTowards(transform.position, point.position, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, point.position) < 0.1f)
        {
            current = (current + 1) % waypoint.Length;
        }
       
    }
}
