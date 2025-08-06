using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorWithItem : MonoBehaviour
{
    private bool playerInRange = false;
    private GameObject player;

    void Update()
    {
        if(playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            PlayerInventory inventory = player.GetComponent<PlayerInventory>();

            if(inventory !=null && inventory.hasKey)
            {
                Debug.Log("Chave usada. Porta aberta!");
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("A porta está trancada. Você precisa de uma chave.");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.gameObject;
            Debug.Log("Pressione E para tentar abrir a porta.");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            player = null;
        }
    }
}
