using UnityEngine;

public class CharacterRespawn : MonoBehaviour
{
    [SerializeField] private float spawnCooldown;

    private Transform _spawnPosition;
    

    public void ResetPosition()
    {
        if (_spawnPosition == null)
        {
            GameObject spawnPoint = GameObject.FindGameObjectWithTag("SpawnPoint");

            if (spawnPoint != null)
            {
                _spawnPosition = spawnPoint.transform;
            }
            else
            {
                Debug.LogWarning("No SpawnPoint found! Respawning at origin.");
                transform.position = Vector3.zero;
                return;
            }
        }

        transform.position = _spawnPosition.position;
    }
}
