using UnityEngine;
using TMPro;
public class HealthPack : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public TMP_Text health;



   
    void Start()
    {
        
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth.health = Mathf.Min(playerHealth.health + 10, 100);
            gameObject.SetActive(false);
        }
    }


    
 

}