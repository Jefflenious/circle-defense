using System;
using UnityEngine;

[System.Serializable]
public class World
{
    [field: SerializeField] private WorldSO _worldSettings;
    [field: SerializeField] private Rect _worldArea;
    [field: SerializeField] private Rect _gameBoundaries;
    [field: SerializeField] private SpawnArea _spawnArea;
    
    private Camera _camera;

    public World(WorldSO source)
    {
        _camera = Camera.main;
        _worldSettings = source;
        Recalculate();
    }

    public void Recalculate()
    {
        CreateWorldArea();
        DefineGameBoundaries();
        _spawnArea = new SpawnArea(_worldArea, _worldSettings.SpawnAreaThickness);
    }

    private void CreateWorldArea()
    {
        float height = _camera.orthographicSize * 2;
        float width = height * _camera.aspect;
        Vector3 center = _camera.transform.position;
        
        height = Mathf.Clamp(height, _worldSettings.MinimumWorldSize.y, _worldSettings.MaximumWorldSize.y);
        width = Mathf.Clamp(width, _worldSettings.MinimumWorldSize.x, _worldSettings.MaximumWorldSize.x);
        
        _worldArea = new Rect(center.x -  width / 2, center.y - height / 2, width, height);
    }

    private void DefineGameBoundaries()
    {
        float padding = _worldSettings.OutOfBoundsPadding;
        
        _gameBoundaries = new Rect(
            _worldArea.xMin - padding, 
            _worldArea.yMin - padding, 
            _worldArea.width + padding * 2,  
            _worldArea.height + padding * 2);
    }
    
    public Rect WorldArea => _worldArea;
    public Rect GameBoundaries => _gameBoundaries;
    public SpawnArea SpawnArea => _spawnArea;
}

