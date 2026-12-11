using UnityEngine;

public class Player_Stat : MonoBehaviour
{
    [Header("Player stage_Stats")]
    [SerializeField] public float Speed = 5f;
    [SerializeField] public float jumpPower = 10f;
    
    [SerializeField] public float Attack = 10;
    [SerializeField] public float Defense = 10;


    [Header("Player Stats")]
    [SerializeField] public float MaxHealth = 100f;
    [SerializeField] public float Health;
    [SerializeField] public float Hunger = 100f;
    [SerializeField] public float Thirst = 100f; 
    [SerializeField] public float happiness = 100f;
    [SerializeField] public float Stamina = 100f;
    [SerializeField] public float weight = 0f;
    [SerializeField] public float Maxweight = 10f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
