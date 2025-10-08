using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CreateDropdawn : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;

    public int edadMax = 100;
    private void Awake()
    {
        dropdown.options.Add(new TMP_Dropdown.OptionData((" ")));
        for (int i = 0; i < edadMax; i++)
        {
            dropdown.options.Add(new TMP_Dropdown.OptionData((i + 1).ToString()));
        }
    }
    
}
