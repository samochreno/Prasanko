using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MudSpriteChange : MonoBehaviour
{
    public GameObject Prasanko, PrasankoMud;

    void OnTriggerEnter2D (Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            Prasanko.GetComponent<SpriteRenderer>().enabled = false;
            PrasankoMud.GetComponent<SpriteRenderer>().enabled = true;
        }
    }

    void OnTriggerExit2D (Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            Prasanko.GetComponent<SpriteRenderer>().enabled = true;
            PrasankoMud.GetComponent<SpriteRenderer>().enabled = false;
        }
    }
}
