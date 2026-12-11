using UnityEngine;
using Unity.Netcode;

public class BlockBreakup : NetworkBehaviour
{
    [SerializeField] private int hitPoints = 3;
    [SerializeField] private GameObject goldPrefab;
    [SerializeField] private int goldAmount = 5;

    private GameObject _breaker;
    private readonly float _dropRange = 0.4f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        if (other.gameObject.CompareTag("Hitbox"))
        {
            MeleeAttack attack = other.transform.parent.GetComponent<MeleeAttack>();

            if (attack == null) return;

            hitPoints--;

            CheckDestroyed(attack.owner);
        }
    }

    private void CheckDestroyed(GameObject breaker)
    {
        if (hitPoints > 0) return;

        _breaker = breaker;

        goldAmount = Random.Range(1,  goldAmount);
        
        for (int i = 0; i < goldAmount; i++)
        {
            Vector3 randomPos = new Vector3(Random.Range(-_dropRange, _dropRange), Random.Range(-_dropRange, _dropRange), 0);
            GameObject gold = Instantiate(goldPrefab, transform.position + randomPos, Quaternion.identity);

            NetworkObject netObj = gold.GetComponent<NetworkObject>();

            netObj.Spawn();

            gold.GetComponent<GoldPickup>().TryCollect(_breaker);

        }

        NetworkObject.Despawn();
    }


}
