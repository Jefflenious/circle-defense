using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
        
        Bus<MovementInputEvent>.OnEvent -= MovePlayer;
    }
    #endregion

    public LevelInstance level;
    private Player _p1;
    
    public void Start()
    {
        Bus<MovementInputEvent>.OnEvent += MovePlayer;
        _p1 = GetPlayer().GetComponent<Player>();
    }

    public static Transform GetPlayer()
    {
        return Instance.level.GetPlayer();
    }
    
    public static Transform GetBase()
    {
        return Instance.level.GetBase();
    }

    private void MovePlayer(MovementInputEvent inputEvent)
    {
        _p1.PushMoveInput(inputEvent.movementInput);
    }
}