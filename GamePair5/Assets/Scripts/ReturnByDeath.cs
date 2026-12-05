using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnByDeath : MonoBehaviour


{
    public ParticleSystem DeathFX;
    public Player Pee;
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
    IEnumerator Poop(Collider2D collision)
    {
        DeathFX.Play();
        Pee.SetSpeed(0f);
        yield return new WaitForSeconds(1.5f);
        Destroy(collision.gameObject);
        SceneManager.LoadScene("MazeMinigame");
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Poop(other));
        }
    }
    }
