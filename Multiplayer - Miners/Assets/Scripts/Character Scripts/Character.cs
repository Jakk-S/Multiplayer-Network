using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class Character : NetworkBehaviour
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

    private NetworkVariable<bool> _participates = 
        new NetworkVariable<bool>(true,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);
    public bool participates => _participates.Value;

    [SerializeField] private TMP_Text usernameTxt;

    private NetworkVariable<FixedString64Bytes> playerUsername = 
        new NetworkVariable<FixedString64Bytes>("Player", 
            NetworkVariableReadPermission.Everyone, 
            NetworkVariableWritePermission.Server);
    public string Username => playerUsername.Value.ToString();
    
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
    
    public override void OnNetworkSpawn()
    {
        _control.SetLocalInputEnabled(IsOwner);

        playerUsername.OnValueChanged += UpdateUsername;

        if (IsOwner)
        {
            string username = PlayerPrefs.GetString("PlayerUsername", "Player");

            if (IsServer)
                playerUsername.Value = username;
            else
                SetUsernameRpc(username);
        }

        UpdateUsername(default, playerUsername.Value);
    }

    public override void OnNetworkDespawn()
    {
        _control.SetLocalInputEnabled(false);

        playerUsername.OnValueChanged -= UpdateUsername;
    }

    private void Update()
    {
        if (IsOwner)
            _camera.MoveCamera();

        if (IsServer && participates)
            _anim.SetBool("IsRunning", _control.moveInput != Vector2.zero);
    }

    void FixedUpdate()
    {
        if (IsOwner && !IsServer)
            SubmitInputRpc(_control.moveInput, _control.attackInput);

        if (!IsServer) return;
        if (!participates) return;

        //When Dead and killer is set up, release gold
        if (_health.IsDead() && _health.killer != null)
        {
            _gold.ReleaseGold(_health.killer);
            CharacterReset();
            //gameObject.SetActive(false);
            return;
        }

        _movement.MovePlayer(_stats.speed);
        _stamina.StaminaRegen();

        if (_attack.CanAttack() && _stamina.TryStamina(_attack.attackStaminaCost))
        {
            Vector2 attackDir = _control.attackInput;

            _attack.DoAttack(attackDir);

            _anim.SetTrigger("Attack");

            PlayAttackVisualRpc(attackDir);
        }
        
    }

    [Rpc(SendTo.Server, Delivery = RpcDelivery.Unreliable)]
    private void SubmitInputRpc(Vector2 movement, Vector2 attack)
    {
        _control.SetNetworkInput(
            Vector2.ClampMagnitude(movement, 1f),
            Vector2.ClampMagnitude(attack, 1f));
    }

    [Rpc(SendTo.NotServer)]
    private void PlayAttackVisualRpc(Vector2 attackDir)
    {
        _attack.PlayRemoteAttackVisual(attackDir);
    }
    
    public void CharacterReset()
    {
        _health.SetHealth(_stats.maxHealth);
        _health.ResetKiller();
        _stamina.SetStamina(_stats.maxStamina);
        _gold.SetGold(0);
        _respawn.ResetPosition();
        
    }

    [Rpc(SendTo.Server)]
    private void SetUsernameRpc(string username)
    {
        playerUsername.Value = username;
    }

    private void UpdateUsername(FixedString64Bytes previous, FixedString64Bytes current)
    {
        if (usernameTxt != null) 
            usernameTxt.text = current.ToString();
    }

    public void SetParticipates(bool value)
    {
        if (IsServer)
            _participates.Value = value;
    }
}
