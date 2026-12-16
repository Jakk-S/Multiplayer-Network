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
    private CharacterRespawn _respawn;
    private Animator _anim;

    public bool participates = true;
    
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
        _respawn = GetComponent<CharacterRespawn>();
        _anim = GetComponent<Animator>();
    }
    
    void FixedUpdate()
    {
        //When Dead and killer is set up, release gold
        if (_health.IsDead() && _health.killer != null)
        {
            _gold.ReleaseGold(_health.killer);
            CharacterReset();
            //gameObject.SetActive(false);
            return;
        }

        _camera.MoveCamera();
        _movement.MovePlayer(_stats.speed);
        _stamina.StaminaRegen();

        if (_attack.CanAttack() && _stamina.TryStamina(_attack.attackStaminaCost))
        {
            _attack.DoAttack();
            _anim.SetTrigger("Attack");
        }
        
    }

    void Update()
    {
        if (_control.moveInput != Vector2.zero)
        {
            _anim.SetBool("IsRunning", true);
        }
        else
        {
            _anim.SetBool("IsRunning", false);
        }

        if (_control.attackInput.x > 0f && transform.localScale != new Vector3(-1f, 1f, 1f))
        {
            Vector3 modifyScale = transform.localScale;
            modifyScale.x *= -1;
            transform.localScale = modifyScale;
        }
        else if(_control.attackInput.x < 0f && transform.localScale != new Vector3(1f, 1f, 1f))
        {
            Vector3 modifyScale = transform.localScale;
            modifyScale.x *= -1;
            transform.localScale = modifyScale;
        }
    }
    
    public void CharacterReset()
    {
        _health.ResetHealth(_stats.maxHealth);
        _health.ResetKiller();
        _stamina.SetStamina(_stats.maxStamina);
        _gold.SetGold(0);
        _respawn.ResetPosition();
        
    }
    
}
