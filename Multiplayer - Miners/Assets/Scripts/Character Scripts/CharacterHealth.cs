using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class CharacterHealth : NetworkBehaviour
{
    [SerializeField] private float iCooldown = 0.4f;
    private bool _isInvincible = false;
    
    private CharacterStats _stats;
    private CharacterMovement _movement;

    private NetworkVariable<int> currentHealth = 
        new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public GameObject killer { get; private set; }

    public int CurrentHealth => currentHealth.Value;

    void Awake()
    {
        _stats = GetComponent<CharacterStats>();
        _movement = GetComponent<CharacterMovement>();
    }

    //void Start()
    //{
    //    currentHealth = _stats.maxHealth;
    //}

    public override void OnNetworkSpawn()
    {
        if (IsServer) 
            currentHealth.Value = _stats.maxHealth;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;
        
        if (other.gameObject.CompareTag("Hitbox"))
        {
            if (!_isInvincible)
            {
                StartCoroutine(InvincibilityRoutine());
                _movement.Knockback(other.gameObject.transform);
                currentHealth.Value -= 1;

                //when dead remember killer
                if (IsDead())
                {
                    MeleeAttack attack = other.gameObject.transform.parent.GetComponent<MeleeAttack>();
                    if (attack != null)
                        killer = attack.owner;
                }
            }
            Debug.Log(currentHealth.Value);
        }
    }

    public bool IsDead()
    {
        return currentHealth.Value <= 0;
    }

    private IEnumerator InvincibilityRoutine()
    {
        _isInvincible = true;
        yield return new WaitForSeconds(iCooldown);
        _isInvincible = false;
    }

    public void SetHealth(int amount)
    {
        if (!IsServer) return;

        currentHealth.Value = amount;
    }

    public void ResetKiller()
    {
        if (!IsServer) return;
        
        killer = null;
    }
}
