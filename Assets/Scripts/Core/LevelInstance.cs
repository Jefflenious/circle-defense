using System;
using Unity.VisualScripting;
using UnityEngine;

public class LevelInstance : MonoBehaviour
{
    [Header("Settings")] [SerializeField] 
    private WorldSO worldSettings;
    
    [Header("Pre-existing Components")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform theBase;
    [SerializeField] private WaveController waveController;

    private World _world;

    public Transform GetPlayer() => player;
    public Transform GetBase() => theBase;
    public World GetWorld() => _world;

    void Start()
    {
        _world = new World(worldSettings);
        waveController.Init(_world);
    }
}
