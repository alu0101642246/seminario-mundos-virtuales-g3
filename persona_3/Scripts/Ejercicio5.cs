using UnityEngine;

public class Ejercicio5 : MonoBehaviour
{
    private Camera camara;
    public float planoCercano = 4.5f;

    GameObject esfera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camara = GetComponent<Camera>();
        esfera = GameObject.FindWithTag("Esfera");
        camara.nearClipPlane = planoCercano;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
