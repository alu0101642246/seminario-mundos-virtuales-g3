using UnityEngine;

public class Ejercicio5 : MonoBehaviour
{
    public Camera camara;
    public float planoCercano = 4.5f;

    GameObject esfera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camara = Camera.main;
        esfera = GameObject.FindWithTag("Esfera");
        camara.nearClipPlane = planoCercano;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
