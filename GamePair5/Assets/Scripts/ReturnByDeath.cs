using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnByDeath : MonoBehaviour


{
    public ParticleSystem DeathFX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject Source;
        Source = GameObject.FindGameObjectWithTag("GameController");
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collsion)
    {

        if (collsion.gameObject.CompareTag("Player"))
        {


            Destroy(collsion.gameObject);
            SceneManager.LoadScene("MazeMinigame");
            DeathFX.Play();
        }
    }
    }
