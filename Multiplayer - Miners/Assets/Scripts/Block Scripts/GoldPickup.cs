using UnityEngine;
using Unity.Netcode;

public class GoldPickup : NetworkBehaviour
{
    [SerializeField] private float attractSpeed = 1f;
    [SerializeField] private float collectDistance = .08f;

    public int amount { get; private set; } = 1;

    private GameObject _target = null;
    private bool _collected = false;

    private SpriteRenderer _sprRenderer;
    
    private NetworkVariable<bool> _isCollected = 
        new NetworkVariable<bool>(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    void Awake()
    {
        _sprRenderer = GetComponent<SpriteRenderer>();
    }

    public override void OnNetworkSpawn()
    {
        _isCollected.OnValueChanged += OnCollectedChanged;

        UpdateVisibility(_isCollected.Value);
    }

    public override void OnNetworkDespawn()
    {
        _isCollected.OnValueChanged -= OnCollectedChanged;
    }

    void FixedUpdate()
    {
        if (!IsServer || !_isCollected.Value || _target == null) return;

        transform.position = Vector3.MoveTowards
            (transform.position, _target.transform.position, Time.fixedDeltaTime * attractSpeed);

        if (Vector3.Distance(transform.position, _target.transform.position) <= collectDistance)
        {
            CharacterGoldContainer container = _target.GetComponent<CharacterGoldContainer>();

            if (container != null)
            {
                Collect(container);
            }
        }
    }

    void Update()
    {
        if (_isCollected.Value)
        {
            FadeAlpha(Time.deltaTime * attractSpeed);
        }
    }
    
    public void TryCollect(GameObject target)
    {
        if (!IsServer || _isCollected.Value || _target == null) return;
        
        _target = target;
        _isCollected.Value = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsServer || _collected) return;

        if (collision.TryGetComponent(out CharacterGoldContainer container))
        {
            Collect(container);
        }
        else if (collision.GetComponentInParent<CharacterGoldContainer>()
            is CharacterGoldContainer parentContainer)
        {
            Collect(parentContainer);
        }
    }

    private void Collect(CharacterGoldContainer container)
    {
        if (!IsServer || _collected || container == null) return;

        _collected = true;

        container.Add(amount);

        NetworkObject.Despawn();
    }

    private void OnCollectedChanged(bool previous, bool current)
    {
        UpdateVisibility(current);
    }

    private void UpdateVisibility(bool collected)
    {
        if (_sprRenderer == null) return;

        Color color = _sprRenderer.color;
        color.a = collected ? .5f : 1f;
        _sprRenderer.color = color;
    }

    //private IEnumerator StartCollect(float delay)
    //{
    //    yield return new WaitForSeconds(delay);
    //    BeginMove();
    //}

    //private void BeginMove()
    //{
    //    _collected = true;
    //}

    void FadeAlpha(float t)
    {
        Color _col = _sprRenderer.color;
        _col.a = Mathf.Lerp(_col.a, 0f, t);
        _sprRenderer.color = _col;
    }
    
    
}
