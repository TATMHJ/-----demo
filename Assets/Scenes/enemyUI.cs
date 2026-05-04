using UnityEngine;

public class enemyUI : MonoBehaviour
{
    [SerializeField] private enemy enemyscript;
    [SerializeField] private UnityEngine.UI.Image healthBar;

    [SerializeField] private UnityEngine.UI.Text healthTextText;
    

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  
    // Update is called once per frame
    void Update()
    {
        healthBarUpdate();
    }
    void healthBarUpdate()
    {
        if (enemyscript == null || healthBar == null)
        {
            return;
        }
        healthBar.fillAmount = (float)enemyscript.CurrentHealth / enemyscript.MaxHealth;
        healthTextText.text = enemyscript.CurrentHealth.ToString();
    }
}
