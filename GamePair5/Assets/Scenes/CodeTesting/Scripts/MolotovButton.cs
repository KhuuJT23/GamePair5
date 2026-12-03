using UnityEngine;
using System.Collections;


public class MolotovButton : MonoBehaviour
{
    public bool mouseInput;
    public GameObject button;
    public GameObject gas;
    public GameObject gasPour;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (mouseInput)
        {
            button.SetActive(false);
            gas.SetActive(false);
            gasPour.SetActive(true);
            Invoke("DoSomething", 2.0f);
            mouseInput = false;
        }
    
        
    }
    public void OnMouseDown()
    {
        mouseInput = true;
       


    }
    void DoSomething()
    {
        button.SetActive(true);
        gas.SetActive(true);
        gasPour.SetActive(false);

    }
   
}
