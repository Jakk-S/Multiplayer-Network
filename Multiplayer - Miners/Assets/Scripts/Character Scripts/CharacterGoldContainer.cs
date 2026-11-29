using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;
public class CharacterGoldContainer : MonoBehaviour
{
    [SerializeField] private GameObject goldPrefab;
    public int gold;
    public event Action<int> OnGoldChanged;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Gold"))
        {
            if (other.TryGetComponent(out GoldPickup pickup) && pickup.TryCollect(transform))
            {
                Add(pickup.amount);
            }
        }
    }

    public void Add(int amount)
    {
        gold += amount;
        OnGoldChanged?.Invoke(gold);
    }

    public bool TrySpend(int amount)
    {
        if (gold < amount) return false;
        gold -= amount;
        OnGoldChanged?.Invoke(gold);
        return true;
    }

    public void ReleaseGold()
    {
        for (int i = 0; i < gold; i++)
        {
            Vector3 randomPos = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f), 0);
            Instantiate(goldPrefab, transform.position + randomPos, Quaternion.identity);
        }
    }
}
