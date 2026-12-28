using UnityEngine;

public class LevelInstance : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _base;

    public Transform GetPlayer() => _player;
    public Transform GetBase() => _base;
}
