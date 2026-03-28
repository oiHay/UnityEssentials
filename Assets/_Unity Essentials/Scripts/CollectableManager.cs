using System;
using UnityEngine;

public class CollectableManager : MonoBehaviour
{
    public static CollectableManager Instance { get; private set; }
    
    public event Action OnCollectableCollected;
    public event Action OnAllCollected;
    
    private int _totalCollectibles;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        int count3D = FindObjectsByType<Collectable>(FindObjectsSortMode.None).Length;
        int count2D = FindObjectsByType<Collectible2D>(FindObjectsSortMode.None).Length;
    
        _totalCollectibles = count3D + count2D;
    }

    public void Collect()
    {
        _totalCollectibles--;
        OnCollectableCollected?.Invoke();

        if (_totalCollectibles <= 0)
        {
            OnAllCollected?.Invoke();
        }
    }

    public int GetCount() => _totalCollectibles;
}
