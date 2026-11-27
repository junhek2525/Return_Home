
using UnityEngine;
using UnityEngine.UI;

public class health_bar : MonoBehaviour
{
    public Player_contllor player_Contllor;
    public Image healthber;

    public float maxHealth;
    public float currentHealth;


    private void Awake()
    {
        
    }
    void Start()
    {
        

        currentHealth = maxHealth;

        maxHealth = player_Contllor.MaxHealth;
        currentHealth = maxHealth;
    }
    void Update()
    {
        currentHealth = player_Contllor.Health;
        float targetfillamount = currentHealth / maxHealth;
        healthber.fillAmount = targetfillamount;
    }
}
