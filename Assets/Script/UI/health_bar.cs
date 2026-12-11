
using UnityEngine;
using UnityEngine.UI;

public class health_bar : MonoBehaviour
{
    public Player_Stat Player_Stat;
    public Image healthber;

    public float maxHealth;
    public float currentHealth;


    private void Awake()
    {
        
    }
    void Start()
    {
        

        currentHealth = maxHealth;

        maxHealth = Player_Stat.MaxHealth;
        currentHealth = maxHealth;
    }
    void Update()
    {
        currentHealth = Player_Stat.Health;
        float targetfillamount = currentHealth / maxHealth;
        healthber.fillAmount = targetfillamount;
    }
}
