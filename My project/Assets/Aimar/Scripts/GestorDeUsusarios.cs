using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class GestorDeUsusarios : MonoBehaviour
{
    private static GestorDeUsusarios _instance;
    [SerializeField] private TMP_InputField TMP_InputField;
    //[SerializeField] private Scrollbar scrollbar;
    [SerializeField] private TMP_Dropdown dropdown;
    public static GestorDeUsusarios Instance;
    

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

    public List<Usuarios> usuarios = new List<Usuarios>();
    public int cantidadaUsusarios = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void CrearNuevoUsuario()
    {
        Usuarios persona = new Usuarios(dropdown.value, TMP_InputField.text, cantidadaUsusarios);
        usuarios.Add(persona);
        Debug.Log("nombre " + persona.GetNombreDeUsuario() + " edad " + persona.GetEdad());
        cantidadaUsusarios++;
    }
}
