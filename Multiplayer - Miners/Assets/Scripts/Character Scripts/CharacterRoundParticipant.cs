using Unity.Netcode;
using UnityEngine;

namespace Character_Scripts
{
    public class CharacterRoundParticipant : NetworkBehaviour, IRoundParticipant
    {
        public Character _character;
        private CharacterGoldContainer _gold;

        private RoundManager _roundManager;

        public string id => OwnerClientId.ToString();
        public string username => _character.Username;
        public int gold => _gold.goldAmount;
        public bool isAlive => _character.participates;


        private void Awake()
        {
            _character = GetComponent<Character>();
            _gold = GetComponent<CharacterGoldContainer>();
        }

        public override void OnNetworkSpawn()
        {
            //if (!IsServer) return;

            //_roundManager = FindAnyObjectByType<RoundManager>();

            //if (_roundManager != null)
            //    _roundManager.Register(this);
            //else
            //    Debug.LogError("RoundManager could not be found!");
        }

        public override void OnNetworkDespawn()
        {
            if (IsServer && _roundManager != null)
                _roundManager.Unregister(this);
        }

        public void Eliminate()
        {
            if (!IsServer) return;

            _character.SetParticipates(false);
        }

        public void ResetForNextRound()
        {
            if (!IsServer || !isAlive) return;

            _character.CharacterReset();
        }

        public void ResetForSceneLoad()
        {
            if (!IsServer) return;

            _character.SetParticipates(true);
            _character.CharacterReset();
        }
    }
}