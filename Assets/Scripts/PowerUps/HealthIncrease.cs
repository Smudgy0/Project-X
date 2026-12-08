using UnityEngine;

public class HealthIncrease : MonoBehaviour
{
    public PlayerHealthScript playerHealthScript;

    private void Awake()
    {
        playerHealthScript = FindAnyObjectByType<PlayerHealthScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if(playerHealthScript.playerhealth < playerHealthScript.maxPlayerhealth)
            {
                playerHealthScript.playerhealth++;
                gameObject.SetActive(false);
            }
        }
    }
}
