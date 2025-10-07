using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class GestorDeUsusarios : MonoBehaviour
{
    private static GestorDeUsusarios _instance;
    [SerializeField] private TMP_InputField TMP_InputField;
    public static GestorDeUsusarios Instance
    {
        get
        {
            if (_instance == null)
            {
                // Find existing instance in the scene
                _instance = FindObjectOfType<GestorDeUsusarios>();

                // If no instance exists, create a new one
                if (_instance == null)
                {
                    GameObject singletonObject = new GameObject(typeof(GestorDeUsusarios).Name);
                    _instance = singletonObject.AddComponent<GestorDeUsusarios>();
                }
            }
            return _instance;
        }
    }

    protected virtual void Awake()
    {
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
        Usuarios persona = new Usuarios(esdad, TMP_InputField.text, cantidadaUsusarios);
        usuarios.Add(persona);
        cantidadaUsusarios++;
    }
}
