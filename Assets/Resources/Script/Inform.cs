using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inform : MonoBehaviour
{
    private bool[] isMarker;
    private GameObject animales;
    private int hitungMarker;
    [SerializeField] int cantidad;
    [Header("UI Descripción")]
    [SerializeField] private Text txtName;
    [SerializeField] private Text txtDescrip;
    [SerializeField] private Button back, next, animacion1, animacion2, animacion3;
    //[SerializeField] private Button next;
    private string[] txt;
    private int indice;
    private Animator animator;
    


    private void Start()
    {
        isMarker = new bool[cantidad];
        indice = 0;
        txtDescrip.text = txt[indice];
        animator = GetComponent<Animator>();
    }  
    //Metodo para cuando se detecta el marcador se activa el modelo 3D
    public void SetMarkerOn(int indexMarker)
    {
        if (!isMarker[indexMarker])
        {
            isMarker[indexMarker] = true;
            hitungMarker++;

        }
    }
    //Metodo para cuando no se detecta el marcador se desactiva el modelo 3D
    public void SetMarkerOff(int indexMarker)
    {
        if (isMarker[indexMarker])
        {
            isMarker[indexMarker] = false;
            hitungMarker--;

        }
    }

    public void SetAnimales(GameObject animales)
    {
        this.animales = animales;
    }
    public void SetAnimator(Animator animales)
    {
        this.animator = animales;
    }
    
    //Metodo para que aparesca y desaparesca la UI en pantalla
    private void SetUI(bool s)
    {
        txtName.transform.parent.gameObject.SetActive(s);
        txtDescrip.transform.parent.gameObject.SetActive(s);
        back.gameObject.SetActive(s);
        next.gameObject.SetActive(s);
        animacion1.transform.parent.gameObject.SetActive(s);
        animacion2.transform.parent.gameObject.SetActive(s);
        animacion3.transform.parent.gameObject.SetActive(s);
    }

    // Update is called once per frame
    void Update()
    {
        if (hitungMarker == 0)
        {
            SetUI(false);
            indice = 0;
            return;
        }
        if (animales != null)
        {
            SetUI(true);
            for (int i = 0; i < isMarker.Length; i++)
            {
                txtName.text = animales.GetComponent<Animales>().GetNombre();
                txt = animales.GetComponent<Animales>().GetDescripcion();
                txtDescrip.text = txt[indice];
            }

        }
    }
    //Metodo para cambiar el texto informativo hacia la Izquierda
    public void BotonAnterior()
    {
        indice--;
        if (indice < 0)
        {
            indice = txt.Length - 1;
        }
        txtDescrip.text = txt[indice];
    }
    //Metodo para cambiar el texto informativo hacia la Derecha
    public void BotonSiguiente()
    {
        indice++;
        if (indice > txt.Length - 1)
        {
            indice = 0;
        }
        txtDescrip.text = txt[indice];
    }
    //Metodo de las animaciones 1, 2 y 3
    public void Animacion1()
    {
        animator.SetInteger("accion", 1);
        
    }
    public void Animacion2()
    {
        animator.SetInteger("accion", 2);
        
    }
    public void Animacion3()
    {
        animator.SetInteger("accion", 3);
        
    }
 
}
