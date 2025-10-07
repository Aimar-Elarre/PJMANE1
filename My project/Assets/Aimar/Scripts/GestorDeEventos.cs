using UnityEngine;
using UnityEngine.Events;

public class GestorDeEventos : MonoBehaviour
{
    public UnityEvent<string,int> CrearUsuario;
    public string nombre;
    public int edad;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void CeacionDeUsuario()
    {
        CrearUsuario.Invoke(nombre,edad);
    }
}
