using System;
using UnityEngine;

[CreateAssetMenu(fileName = "IntVariable", menuName = "Scriptable Objects/IntVariable")]
public class IntVariable : ScriptableObject
{
    private int value;
    
    public Action<int> OnChangedValue;

    public int Value
    {
        get
        {
            return value;
        }
    }
}
