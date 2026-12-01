using UnityEngine;

public class CharacterRespawn : MonoBehaviour
{
    [SerializeField] private GameObject spawnPoint;
    [SerializeField] private float spawnCooldown;

    private Transform _spawnPosition;
    

    public void ResetPosition()
    {
        if (spawnPoint != null)
        {
            _spawnPosition = spawnPoint.transform;
        }
        else
        {
            _spawnPosition.transform.position = Vector3.zero;
        }
        
        transform.position = _spawnPosition.position;
    }
}
