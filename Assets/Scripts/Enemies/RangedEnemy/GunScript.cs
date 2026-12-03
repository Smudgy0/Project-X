using Unity.VisualScripting;
using UnityEngine;

public class GunScript : MonoBehaviour
{
    public RangedEnemyMovement REM;

    public GameObject bulletPrefab;

    public int ReloadTimer;

    private void Awake()
    {
        REM = FindAnyObjectByType<RangedEnemyMovement>();
        InvokeRepeating("Shoot", 0, ReloadTimer);
    }

    public void Shoot()
    {
        if (REM.playerInRange == false) { return; }

        GameObject bulletClone = Instantiate(bulletPrefab, REM.myAttackBox.transform.position, transform.rotation);
        Destroy(bulletClone, 1f);
    }
}
