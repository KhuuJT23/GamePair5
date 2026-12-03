using System.Collections;
using UnityEngine;

public class Molotov : MonoBehaviour
{
    public int count = 0;
    public int max = 100;
   
    public GameObject phase1;
    public GameObject phase2;
    public GameObject phase3;
    public GameObject phase4;
    public GameObject phase5;

    public bool playerBad;
    public bool playerGood;
    public bool playerAmazing;
   
   
    public float speed = 1;
    public Transform[] waypoint;
    public int current = 0;
    public MolotovButton button;

    public bool MolotovgameFinish;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        
    }

    // Update is called once per frame
    void Update()
    {
        Transform point = waypoint[current];
        if(button.mouseInput && playerBad)
        {
            count += 0;
            
        }else if(button.mouseInput && playerGood)
        {
            count += 10;
            
        }
        else if(button.mouseInput && playerAmazing)
        {
            count += 20;
            
        }
        
       if(count < 30)
       {
            phase1.SetActive(true);
            transform.position = Vector2.MoveTowards(transform.position, point.position, (2 + speed)* Time.deltaTime);
            if(Vector2.Distance(transform.position, point.position) < 0.1f)
            {
                current = (current + 1) % waypoint.Length;
            }
       }
        if (count < 50 && count >= 30 )
        {
            phase1.SetActive(false);
            phase2.SetActive(true);
            transform.position = Vector2.MoveTowards(transform.position, point.position, (5 + speed) * Time.deltaTime);
            if (Vector2.Distance(transform.position, point.position) < 0.1f)
            {
                current = (current + 1) % waypoint.Length;
            }
        }
        if (count < 70 && count >= 50)
        {
            phase3.SetActive(true);
            phase2.SetActive(false);
            transform.position = Vector2.MoveTowards(transform.position, point.position, (7 + speed)* Time.deltaTime);
            if (Vector2.Distance(transform.position, point.position) < 0.1f)
            {
                current = (current + 1) % waypoint.Length;
            }
        }
        if (70 <= count && count < max)
        {
            phase3.SetActive(false);
            phase4.SetActive(true);
            transform.position = Vector2.MoveTowards(transform.position, point.position, (speed + 10) * Time.deltaTime);
            if(Vector2.Distance(transform.position, point.position) < 0.1f)
            {
                current = (current + 1) % waypoint.Length;
            }

        }

       if(count >= max)
       {
            phase4.SetActive(false);
            phase5.SetActive(true);
       }
       
    }
    private void OnTriggerEnter2D(Collider2D collsion)
    {
        if(collsion.CompareTag("BadMolotov"))
        {
            playerBad = true;
            playerGood = false;
            playerAmazing = false;
        }
        else if(collsion.CompareTag("GoodMolotov"))
        {
            playerGood = true;
            playerBad = false;
            playerAmazing = false;

        }
        else if(collsion.CompareTag("AmazingMolotov"))
        {
            playerAmazing = true;
            playerBad = false;
            playerGood = false;

        }
        
       
    }
    IEnumerator DoSomethingAfterDelay (float delaySec)
    {
        yield return new WaitForSeconds(delaySec);
    }
   
   /* private void OnTriggerExit2D(Collider2D collison)
    {
        if(collision.CompareTag("BadMolotov"))
        {
            playerBad = true;
        }
    }
    */

}
