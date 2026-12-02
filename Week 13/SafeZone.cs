using UnityEngine;

public class SafeZone : MonoBehaviour
{

    public GameObject safetext;
    public Enemy enemy; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            enemy.isSpawning = false;
            safetext.SetActive(true);
        }

    }



}
