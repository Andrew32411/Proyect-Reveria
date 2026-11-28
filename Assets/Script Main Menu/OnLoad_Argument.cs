using System;
using UnityEngine;
using UnityEngine.UI;

public class OnLoad_Argument : MonoBehaviour
///Logica 
/// al Darle al boton de guardado se desactiva el Canva del main menu => Se activa el canva del sistema de guardado
/// => se gneera un boton por cada archivo de guardado
/// => Se meten en un array y se ordenan con 10 U units de diferencia
/// => se crea un scroll
/// => se cargan al darle click y carga el juego.
{
    [SerializeField] private Canvas MMcanvas; [SerializeField] private Canvas LoadGameCanvas; 
    [SerializeField] private Button[] SaveFilesButm;
    [SerializeField] private Button ExitSaveFile; 

    void FixedUpdate()
    {
        
    }

    #region Buttom Data on Load Argument

    private void OnCLickbuttom(bool isActive)
    {
        if (!isActive)
        {
            MMcanvas.gameObject.SetActive(isActive);
        }
    }

    #endregion
}
