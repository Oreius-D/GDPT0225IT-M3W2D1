using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndGame : MonoBehaviour
{
    private int playersInside = 0;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Controllo se è un player (qualsiasi player)
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            playersInside++;
            Debug.Log("Un giocatore ha raggiunto il traguardo.");

            if (playersInside == 2)
            {
                Debug.Log("Livello completato! Entrambi i giocatori sono dentro.");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Quando un player esce, decrementa
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            playersInside--;
            Debug.Log("Un giocatore è uscito dal traguardo.");
        }
    }
}
