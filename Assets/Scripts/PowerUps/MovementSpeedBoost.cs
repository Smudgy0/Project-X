using System.Collections;
using UnityEngine;
using System;

public class MovementSpeedBoost : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            gameObject.SetActive(false);
        }
    }
}
