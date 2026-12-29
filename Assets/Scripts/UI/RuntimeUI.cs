using UnityEngine;

public class RuntimeUI : MonoBehaviour
{
    [SerializeField] private Healthbar playerHealthbar;
    [SerializeField] private Healthbar baseHealthbar;
    
    void Start()
    {
        playerHealthbar.EnableFor(GameManager.GetPlayer().GetComponent<Player>().Health);
        baseHealthbar.EnableFor(GameManager.GetBase().GetComponent<CentralBase>().Health);
    }
}
