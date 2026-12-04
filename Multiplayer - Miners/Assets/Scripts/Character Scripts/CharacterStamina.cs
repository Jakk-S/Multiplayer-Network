using UnityEngine;
using Unity.Netcode;
using System;

public class CharacterStamina : NetworkBehaviour
{
    
    // [SerializeField] private float currentStamina;
    [SerializeField] private float regenSpeed = 2f;
    
    private CharacterStats _stats;

    private NetworkVariable<float> currentStamina =
        new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public float CurrentStamina => currentStamina.Value;

    void Awake()
    {
        _stats = GetComponent<CharacterStats>();
    }

    //void Start()
    //{
    //    currentStamina = _stats.maxStamina;
    //}

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            currentStamina.Value = _stats.maxStamina;
    }

    public bool TryStamina(float amount)
    {
        if (!IsServer) return false;

        if (currentStamina.Value < amount) return false;
        
        currentStamina.Value -= amount;
        
        return true;
    }

    public void StaminaRegen()
    {
        if (!IsServer) return;

        if (currentStamina.Value < _stats.maxStamina)
        {
            currentStamina.Value += regenSpeed * Time.fixedDeltaTime;

            currentStamina.Value = MathF.Min(currentStamina.Value, _stats.maxStamina);
        }
    }

    public void SetStamina(float amount)
    {
        if (!IsServer) return;
        
        currentStamina.Value = amount;
    }

}
