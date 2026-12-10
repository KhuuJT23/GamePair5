using UnityEngine;

public class TortureWin : MonoBehaviour
{
    public int totalPoints = 0;
    public int winPoints;
    public GameObject youWin;
    public GameObject youLose;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(totalPoints == winPoints && !(totalPoints > winPoints))
        {
            youWin.SetActive(true);
        }else if (totalPoints > winPoints)
        {
            youLose.SetActive(true);
        }

        
    }
}
