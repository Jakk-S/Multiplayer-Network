using UnityEngine;

public class Character : MonoBehaviour
{
    private CharacterStats _stats;
    private CharacterControl _control;
    private CharacterMovement _movement;
    private MeleeAttack _attack;
    private CharacterStamina _stamina;
    private CharacterHealth _health;
    private CharacterCamera _camera;
    private CharacterGoldContainer _gold;
    
    void Awake()
    {
        _stats = GetComponent<CharacterStats>();
        _control = GetComponent<CharacterControl>();
        _movement = GetComponent<CharacterMovement>();
        _attack = GetComponentInChildren<MeleeAttack>();
        _stamina = GetComponent<CharacterStamina>();
        _health = GetComponent<CharacterHealth>();
        _camera = GetComponent<CharacterCamera>();
        _gold = GetComponent<CharacterGoldContainer>();
    }
    
    void FixedUpdate()
    {
        
        if (_health.IsDead() && _health.killer != null)
        {
            _gold.ReleaseGold(_health.killer);
            gameObject.SetActive(false);
            return;
        }

        _camera.MoveCamera();
        _movement.MovePlayer(_stats.speed);
        _stamina.StaminaRegen();

        if (_attack.CanAttack() && _stamina.TryStamina(_attack.attackStaminaCost))
        {
            _attack.DoAttack();
        }
    }

    public bool IsOut()
    {
        return true;
    }
}
