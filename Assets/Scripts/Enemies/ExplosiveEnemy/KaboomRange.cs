using System.Collections;
using UnityEngine;

public class KaboomRange : MonoBehaviour
{
    public PlayerHealthScript PlayerInRange;
    public ExplosiveEnemyMovement EEM;

    public int DamageToDo = 2;

    public int KaboomTimer;

    bool Explodeing = false;

    private void Awake()
    {
        EEM = GetComponentInParent<ExplosiveEnemyMovement>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            PlayerInRange = collision.GetComponent<PlayerHealthScript>();
            EEM.CanMove = false;
            Invoke("RicoKaboom", KaboomTimer);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            PlayerInRange = null;
        }
    }

    public void RicoKaboom()
    {
        if(PlayerInRange != null ) { PlayerInRange.playerhealth -= DamageToDo; }

        Destroy(EEM.gameObject);
    }
}
