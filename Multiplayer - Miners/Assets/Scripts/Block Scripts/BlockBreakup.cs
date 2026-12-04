using UnityEngine;

public class BlockBreakup : MonoBehaviour
{
    [SerializeField] private int hitPoints = 3;
    [SerializeField] private GameObject goldPrefab; 
    [SerializeField] private int goldAmount = 5;

    private GameObject _breaker;
    private readonly float _dropRange = 0.4f;
        
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hitbox"))
        {
            hitPoints -= 1;
            
            CheckDestroyed(other.gameObject.transform.parent.GetComponent<MeleeAttack>().owner);
        }
    }

    private void CheckDestroyed(GameObject breaker)
    {
        if (hitPoints <= 0)
        {
            _breaker = breaker;
            goldAmount = Random.Range(1,  goldAmount);
            for (int i = 0; i < goldAmount; i++)
            {
                Vector3 randomPos = new Vector3(Random.Range(-_dropRange, _dropRange), Random.Range(-_dropRange, _dropRange), 0);
                GameObject gold = Instantiate(goldPrefab, transform.position + randomPos, Quaternion.identity);
                gold.GetComponent<GoldPickup>().TryCollect(_breaker);

            }
            
            Destroy(gameObject);
        }
    }

   
}
