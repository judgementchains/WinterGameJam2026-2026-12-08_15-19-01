using System.Collections.Generic;
using UnityEngine;

public class KeyInventory2D : MonoBehaviour
{
    private readonly HashSet<KeyTypeEnum> _keys = new HashSet<KeyTypeEnum>();

    public void AddKey(KeyTypeEnum keyType)
    {
        _keys.Add(keyType);
    }

    public bool HasKey(KeyTypeEnum keyType)
    {
        return _keys.Contains(keyType);
    }

    public bool ConsumeKey(KeyTypeEnum keyType)
    {
        return _keys.Remove(keyType);
    }
}