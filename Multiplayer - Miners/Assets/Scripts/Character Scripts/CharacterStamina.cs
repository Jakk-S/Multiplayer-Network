using UnityEngine;
using System;
using UnityEngine.UI;
public class CharacterStamina : MonoBehaviour
{
    
    [SerializeField] private float currentStamina;
    [SerializeField] private float regenSpeed = 2f;
    [SerializeField] private Image barImage;
    private CharacterStats _stats;

    
    void Awake()
    {
        _stats = GetComponent<CharacterStats>();
    }
    void Start()
    {
        currentStamina = _stats.maxStamina;
    }

    void Update()
    {
       barImage.fillAmount = currentStamina/_stats.maxStamina; 
    }
    

    public bool TryStamina(float amount)
    {
        if (currentStamina < amount) return false;
        currentStamina -= amount;
        return true;
    }

    public void StaminaRegen()
    {
        if (currentStamina < _stats.maxStamina)
        {
            currentStamina += regenSpeed * Time.deltaTime;
        }
        else
        {
            if (currentStamina > _stats.maxStamina)
            {
                currentStamina = _stats.maxStamina;
            }
        }
    }

    public void SetStamina(float amount)
    {
        currentStamina = amount;
    }

}
