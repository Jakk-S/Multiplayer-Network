using UnityEngine;
using Unity.Netcode;
using System;
using Random = UnityEngine.Random;

public class CharacterGoldContainer : NetworkBehaviour
{
    [SerializeField] private GameObject goldPrefab;
    public int goldAmount => _goldAmount.Value;
    public event Action<int> OnGoldChanged;
    
    private readonly float _dropRange = 0.4f;
    
    private NetworkVariable<int> _goldAmount = 
        new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        _goldAmount.OnValueChanged += GoldChanged;

        OnGoldChanged?.Invoke(_goldAmount.Value);
    }

    public override void OnNetworkDespawn()
    {
        _goldAmount.OnValueChanged -= GoldChanged;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;
        
        if (other.TryGetComponent(out GoldPickup pickup))
        {
            // GoldPickup handles the collection
        }

        //if (other.gameObject.CompareTag("Gold"))
        //{
        //    if (other.TryGetComponent(out GoldPickup pickup))
        //    {
        //        Add(pickup.amount);
        //    }
        //}
    }

    public void Add(int amount)
    {
        if (!IsServer || amount <= 0) return;
        
        _goldAmount.Value += amount;
        // OnGoldChanged?.Invoke(goldAmount);
    }

    public bool TrySpend(int amount)
    {
        if (!IsServer || amount <= 0 || _goldAmount.Value < amount) return false;
        
        _goldAmount.Value -= amount;
        // OnGoldChanged?.Invoke(goldAmount);
        return true;
    }

    public void ReleaseGold(GameObject killer)
    {
        if (!IsServer) return;
        
        for (int i = 0; i < goldAmount; i++)
        {
            Vector3 randomPos = new Vector3(Random.Range(-_dropRange, _dropRange), Random.Range(-_dropRange, _dropRange), 0);
            GameObject gold = Instantiate(goldPrefab, transform.position + randomPos, Quaternion.identity);

            NetworkObject netObj = gold.GetComponent<NetworkObject>();

            netObj.Spawn();

            gold.GetComponent<GoldPickup>().TryCollect(killer);

        }
    }

    public void SetGold(int amount)
    {
        if (!IsServer) return;
        
        _goldAmount.Value = amount;
    }

    private void GoldChanged(int previous, int current)
    {
        OnGoldChanged?.Invoke(current);
    }
}
