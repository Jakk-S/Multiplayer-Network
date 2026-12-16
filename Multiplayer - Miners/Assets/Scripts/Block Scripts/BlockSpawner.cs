using UnityEngine;
using System.Collections.Generic;
using Unity.Netcode;

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private int height;
    [SerializeField] private int width;

    private List<GameObject> _blocks = new();

    private void OnEnable()
    {
        roundManager.RoundEnded += OnRoundEnded;
    }



    private void OnDisable()
    {
        roundManager.RoundEnded -= OnRoundEnded;
    }


    void Start()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;

        CreateBlocks();
    }

    void Update()
    {

    }

    public void CreateBlocks()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        
        for (int w = 0; w < width; w++)
        {
            for (int h = 0; h < height; h++)
            {
                float blockSize = blockPrefab.transform.localScale.x;
                Vector3 offset = new Vector3(w * blockSize, h * blockSize, 0f);
                Vector3 globalOffset = new Vector3(-width * blockSize * 0.5f, -height * blockSize * 0.5f, 0f);

                GameObject block = Instantiate(blockPrefab,
                   transform.position + offset + globalOffset,
                   Quaternion.identity);

                NetworkObject netObj = block.GetComponent<NetworkObject>();

                if (netObj == null)
                {
                    Debug.LogError("Block prefab is missing NetworkObject!");
                    Destroy(block);
                    continue;
                }

                netObj.Spawn();

                _blocks.Add(block);
            }
        }
    }

    public void ClearBlocks()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        
        foreach (GameObject block in _blocks)
        {
            if (block == null) continue;

            NetworkObject netObj = block.GetComponent<NetworkObject>();

            if (netObj != null && netObj.IsSpawned)
                netObj.Despawn();
        }
        _blocks.Clear();
    }

    private void OnRoundEnded(int round)
    {
        ClearBlocks();
        CreateBlocks();
    }
}
