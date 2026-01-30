using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Animales : MonoBehaviour
{
   [Header("Descripción Animals")]
    [SerializeField] private string nombre;
    //[SerializeField][TextArea] private string descripcion;
//[SerializeField][TextArea] private string descripcion;
[SerializeField][TextArea] private string[] descripcion;

    public string GetNombre()
    {
        return nombre;
    }

    public string[] GetDescripcion()
    {
        return descripcion;
        
    }
       
    
}
