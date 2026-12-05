using System;
using System.Collections.Generic;
using UnityEngine;

public class CollectionManager : MonoBehaviour
{
    public static CollectionManager Instance { get; private set; }
    public int totalItems = 6;

    readonly HashSet<string> items = new();
    public Action<string> ItemAdded;

    void Awake()
    {
        Instance = this;
    }

    public void Add(string id)
    {
        if (items.Add(id)) ItemAdded?.Invoke(id);
    }

    public bool IsAllCollected => items.Count >= totalItems;
    public int Count => items.Count;
}