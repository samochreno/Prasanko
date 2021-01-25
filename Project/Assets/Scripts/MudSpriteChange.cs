using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MudSpriteChange : MonoBehaviour
{
    public GameObject Prasanko, PrasankoMud;
    public PlayerMovement pm;
    public PlayerMovement1 pm1;

    void OnTriggerEnter2D (Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            Prasanko.GetComponent<SpriteRenderer>().enabled = false;
            PrasankoMud.GetComponent<SpriteRenderer>().enabled = true;
            pm.Speed = 2.5f;
            pm1.Speed = 2.5f;
        }
    }

    void OnTriggerExit2D (Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            Prasanko.GetComponent<SpriteRenderer>().enabled = true;
            pm1.Speed = 5f;
            pm.Speed = 5f;
        }
    }
}
