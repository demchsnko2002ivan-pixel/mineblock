using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InterfaceController : MonoBehaviour
{
    [SerializeField] TMP_Text healthbar;
    [SerializeField] Image healthFiller;
    private void Awake()
    {
        PlayerHealth.OnHealthUpdated += UpdateHealthUI;
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateHealthUI(float health)
    {
        healthbar.text = "" + health;
        healthFiller.fillAmount = health / 100;
    }
}
