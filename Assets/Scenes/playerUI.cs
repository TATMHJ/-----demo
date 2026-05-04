
using UnityEngine;

public class playerUI : MonoBehaviour
{
    [SerializeField] private player playerscript;
    
    [SerializeField] private UnityEngine.UI.Image healthBar;
    [SerializeField] private UnityEngine.UI.Image manaBar;

    [SerializeField] private UnityEngine.UI.Text healthText;
    [SerializeField] private UnityEngine.UI.Text manaText;

    [SerializeField] private GameObject skillButton; 

    [SerializeField] private GameObject skillPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

   
    // Update is called once per frame
    void Start()
    {
       skillPanel.SetActive(false);
    }
    void Update()
    {
        healthBarUpdate();
        manaBarUpdate();
        healthTextUpdate();
        manaTextUpdate();
    }
    void healthBarUpdate()
    {
        if (playerscript == null || healthBar == null)
        {
            return;
        }
        healthBar.fillAmount = (float)playerscript.CurrentHealth / playerscript.MaxHealth;
    }
    void manaBarUpdate()
    {
        if (playerscript == null || manaBar == null)
        {
            return;
        }
        manaBar.fillAmount = (float)playerscript.CurrentMana / playerscript.MaxMana;
    }
    void healthTextUpdate()
    {
        if (playerscript == null || healthText == null)
        {
            return;
        }
        healthText.text = playerscript.CurrentHealth + "/" + playerscript.MaxHealth;
    }
    void manaTextUpdate()
    {
        if (playerscript == null || manaText == null)
        {
            return;
        }
        manaText.text = playerscript.CurrentMana + "/" + playerscript.MaxMana;
    }
    public void chooseskill()
    {
        if (skillButton == null)
        {
            return;
        }

        skillPanel.SetActive(true);
        skillButton.SetActive(false);
    }
    public void allskillButton()
    {
        if (skillButton == null)
        {
            return;
        }
        skillButton.SetActive(true);
        skillPanel.SetActive(false);
    }
}
