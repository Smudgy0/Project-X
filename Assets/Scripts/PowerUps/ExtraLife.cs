using UnityEngine;

public class ExtraLife : MonoBehaviour
{
    public PlayerHealthScript playerHealthScript;

    private void Awake()
    {
        playerHealthScript = FindAnyObjectByType<PlayerHealthScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            playerHealthScript.PLives++;
            gameObject.SetActive(false);
        }
    }
}
