using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthUI : MonoBehaviour
{
    public BossHealth bossHealth;
    public Slider healthSlider;
    public TextMeshProUGUI bossNameText;
    public Image bossIcon;
    public GameObject healthBarContainer;
    
    [Header("Styling")]
    public Color normalColor = Color.red;
    public Color enragedColor = new Color(1f, 0.5f, 0f); // Orange

    void Start()
    {
        if (bossHealth == null)
        {
            bossHealth = Object.FindAnyObjectByType<BossHealth>();
        }

        if (bossHealth != null)
        {
            bossHealth.OnHealthChanged.AddListener(UpdateHealthBar);
            bossHealth.OnDeath.AddListener(HideHealthBar);
            bossHealth.OnHalfHealth.AddListener(OnEnraged);
            
            UpdateHealthBar(bossHealth.currentHealth / bossHealth.maxHealth);
            if (healthBarContainer != null) healthBarContainer.SetActive(true);
            if (bossNameText != null) bossNameText.text = "ONE8EYE - THE ANCIENT";
        }
        else
        {
            if (healthBarContainer != null) healthBarContainer.SetActive(false);
        }
    }

    void UpdateHealthBar(float fillAmount)
    {
        if (healthSlider != null)
        {
            healthSlider.value = fillAmount;
        }
    }

    void OnEnraged()
    {
        if (healthSlider != null && healthSlider.fillRect != null)
        {
            Image fillImage = healthSlider.fillRect.GetComponent<Image>();
            if (fillImage != null) fillImage.color = enragedColor;
        }
        if (bossNameText != null) bossNameText.text = "ONE8EYE - ENRAGED";
    }

    void HideHealthBar()
    {
        if (healthBarContainer != null)
        {
            healthBarContainer.SetActive(false);
        }
    }
}

