using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KeypadUI : MonoBehaviour
{
    public TMP_Text inputDisplay;
    public string correctCode = "1337";
    public GameObject door;
    public GameObject panelToHide;

    private string currentInput = "";

    public void AddDigit(string digit)
    {
        if (currentInput.Length < 6)
        {
            currentInput += digit;
            inputDisplay.text = currentInput;
        }
    }

    public void SubmitCode()
    {
        if ( currentInput == correctCode)
        {
            inputDisplay.text = "Porta desbloqueada!";
            Destroy(door);
            panelToHide.SetActive(false); //esconder o painel
        }
        else
        {
            inputDisplay.text = "Senha incorreta";
            Invoke("ClearInput", 1.5f);
        }
    }

    void ClearInput()
    {
        currentInput = "";
        inputDisplay.text = "";
    }
}
