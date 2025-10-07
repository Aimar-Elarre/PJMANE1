using Unity.VisualScripting;
using UnityEngine;

public class Usuarios : MonoBehaviour
{
    private int edadUsuario = 0;
    private string nombreUsuario;
    private int identificadorUsuario;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Usuarios(int edadUsuario, string nombreUsuario, int identificadorUsuario)
    {
        this.edadUsuario = edadUsuario;
        this.nombreUsuario = nombreUsuario;
        this.identificadorUsuario = identificadorUsuario;
    }

    public string GetNombreDeUsuario()
    {
        return nombreUsuario;
    }
    public void SetNombre(string nombre)
    {
        nombreUsuario = nombre;
    }
    public int GetIdentificador()
    {
        return identificadorUsuario;
    }
    public void SetIdentificador(int identificador)
    {
        identificadorUsuario = identificador;
    }
    public int GetEdad()
    {
        return edadUsuario;
    }
    public void SetEdad(int edad)
    {
        edadUsuario = edad;
    }
}
