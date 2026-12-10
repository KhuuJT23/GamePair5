using UnityEngine;

public class Torture : MonoBehaviour
{
    public Rigidbody2D cutBody;
    public int point;
    public GameObject weapon;
    public Rigidbody2D weaponRB;
    
    public Transform[] waypoints;
    public int speed;
    public int current;

    public bool mouseInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (mouseInput)
        {
            //cutBody.gravityScale = 1;
            weapon.SetActive(true);
            Invoke("weaponInAction", 1.5f);


        }
        
    }
    private void OnMouseDown()
    {
        mouseInput = true;
        
    }
    void weaponInAction()
    {
        weaponRB.gravityScale = 1;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("cut"))
        {
            cutBody.gravityScale = 1; 
        }
    }

}
