using UnityEngine;
using System.Collections;
public class CharacterHealth : MonoBehaviour
{
    [SerializeField] private int currentHealth;
    [SerializeField] private float iCooldown = 0.4f;
    private bool _isInvincible = false;
    
    private CharacterStats _stats;
    private CharacterMovement _movement;
    
    void Awake()
    {
        _stats = GetComponent<CharacterStats>();
        _movement = GetComponent<CharacterMovement>();
    }

    void Start()
    {
        currentHealth = _stats.maxHealth;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hitbox"))
        {
            if (!_isInvincible)
            {
                StartCoroutine(InvincibilityRoutine());
                _movement.Knockback(other.gameObject.transform);
                currentHealth -= 1;
                
            }
            
        }
    }

    public bool IsDead()
    {
        if (currentHealth <= 0)
        {
            return true;
        }
        return false;
    }

    private IEnumerator InvincibilityRoutine()
    {
        _isInvincible = true;
        yield return new WaitForSeconds(iCooldown);
        _isInvincible = false;
    }
}
