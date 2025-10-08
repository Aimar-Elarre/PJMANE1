using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class GestorDeUsusarios : MonoBehaviour
{
    private static GestorDeUsusarios _instance;
    [SerializeField] private TMP_InputField TMP_InputField;
    [SerializeField] private TMP_Text mensage;
    [SerializeField] private TMP_Dropdown dropdown;
    public static GestorDeUsusarios Instance;
    public List<Usuarios> usuarios = new List<Usuarios>();
    public int cantidadaUsusarios = 0;

    protected virtual void Awake()
    {
        Instance = this;
        // Ensure only one instance exists
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this as GestorDeUsusarios;
            DontDestroyOnLoad(gameObject); // Optional: Keeps the instance across scenes
        }
    }
    public void CrearNuevoUsuario()
    {
        if (dropdown.value != 0 && !string.IsNullOrWhiteSpace(TMP_InputField.text))
        {
            Usuarios persona = new Usuarios(dropdown.value, TMP_InputField.text, cantidadaUsusarios);
            usuarios.Add(persona);
            Debug.Log("nombre " + persona.GetNombreDeUsuario() + " edad " + persona.GetEdad());
            cantidadaUsusarios++;
        }
        //else
        //{

        //}
    }
    public void EliminarUsuario(Usuarios usuario)
    {

    }
    public Usuarios BuscarUsuario()
    {
        return null;
    }
    public void ListaUsuarios()
    {

    }
    public void UsuarioMasMayor()
    {

    }
}
