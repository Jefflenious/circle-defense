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
    
    [SerializeField] private Transform player;

    public void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        Bus<MovementInputEvent>.OnEvent += MovePlayer;
    }

    public static Transform GetPlayer()
    {
        return Instance.player;
    }

    private void MovePlayer(MovementInputEvent inputEvent)
    {
        Player p1 = player.GetComponent<Player>();
        p1.PushMoveInput(inputEvent.movementInput);
    }
}