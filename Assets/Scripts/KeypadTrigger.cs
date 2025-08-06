using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeypadTrigger : MonoBehaviour
{
    public GameObject keypadPanel;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            keypadPanel.SetActive(true);
            Debug.Log("COLIDIU COM: " + other.name);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            keypadPanel.SetActive(false);
            Debug.Log("Saiu da área do teclado.");
        }
    }
}
