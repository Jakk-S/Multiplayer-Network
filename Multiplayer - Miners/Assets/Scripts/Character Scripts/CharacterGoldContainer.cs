using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;
public class CharacterGoldContainer : MonoBehaviour
{
    [SerializeField] private GameObject goldPrefab;
    public int goldAmount;
    public event Action<int> OnGoldChanged;
    
    private readonly float _dropRange = 0.4f;
    
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Gold"))
        {
            if (other.TryGetComponent(out GoldPickup pickup))
            {
                Add(pickup.amount);
            }
        }
    }

    public void Add(int amount)
    {
        goldAmount += amount;
        OnGoldChanged?.Invoke(goldAmount);
    }

    public bool TrySpend(int amount)
    {
        if (goldAmount < amount) return false;
        goldAmount -= amount;
        OnGoldChanged?.Invoke(goldAmount);
        return true;
    }

    public void ReleaseGold(GameObject killer)
    {
        for (int i = 0; i < goldAmount; i++)
        {
            Vector3 randomPos = new Vector3(Random.Range(-_dropRange, _dropRange), Random.Range(-_dropRange, _dropRange), 0);
            GameObject gold = Instantiate(goldPrefab, transform.position + randomPos, Quaternion.identity);
            gold.GetComponent<GoldPickup>().TryCollect(killer);

        }
    }

    public void SetGold(int amount)
    {
        goldAmount = amount;
    }
    
}
