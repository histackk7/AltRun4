using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorWithCode : MonoBehaviour
{
    public string correctCode = "4242";
    private bool playerInRange = false;

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Tentando abrir a porta...");
            string inputCode = GetCodeFromPlayer();
            if (inputCode == correctCode)
            {
                Debug.Log("Senha correta! Porta aberta.");
                Destroy(gameObject); // Remove a porta
            }
            else
            {
                Debug.Log("Senha incorreta! Tente de novo.");
            }
        }
    }

    string GetCodeFromPlayer()
    {
        // Simula uma entrada de senha (pra versão sem UI)
        // Dá pra mudar isso pra testar senhas diferentes
        return "4242"; //<-- TROCAR AQUI QUANDO QUISER TESTAR
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Pressione E para tentar abrir a porta.");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
