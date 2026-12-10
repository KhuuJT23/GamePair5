using UnityEngine;

public class Torture : MonoBehaviour
{
    public Rigidbody2D cutBody;
    public int point;
    public GameObject weapon;
   
    public bool mouseInput;
    public weapon weapons;
    public TortureWin win;
    public GameObject destroyBody;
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
            mouseInput = false;
            weapons.enabled = true;



        }

    }
    private void OnMouseDown()
    {
        mouseInput = true;
        
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("cut"))
        {
            cutBody.gravityScale = 1;
            
        }
        if (collision.CompareTag("finish"))
        {
            Destroy(weapon);
            win.totalPoints += point;
            Destroy(destroyBody);
        }
    }

}
