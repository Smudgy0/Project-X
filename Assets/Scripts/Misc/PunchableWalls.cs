using UnityEngine;

public class PunchableWalls : MonoBehaviour
{
    public int wallDurability;

    public void TookHit()
    {
        wallDurability--;

        if(wallDurability <= 0 )
        {
            Destroy(this.gameObject);
        }
    }
}
