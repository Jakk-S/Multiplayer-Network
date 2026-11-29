using UnityEngine;

public class GoldPickup : MonoBehaviour
{
    [SerializeField] private float attractSpeed = 1f;
    public int amount { get; private set; } = 1;

    private Transform _target = null;
    private bool _collected = false;
    private SpriteRenderer _sprRenderer;

    public bool TryCollect(Transform target)
    {
        if (_collected) return false;

        _collected = true;
        _target = target;
        Destroy(gameObject, 0.2f);
        return true;
    }
    
    void Awake()
    {
        _sprRenderer = GetComponent<SpriteRenderer>();
    }
    
    void FixedUpdate()
    {
        if (_target != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, _target.position, Time.fixedDeltaTime * attractSpeed);
        }
    }

    void Update()
    {
        if (_target != null)
        {
            FadeAlpha(Time.deltaTime * attractSpeed);
        }
    }
    
    void FadeAlpha(float t)
    {
        Color _col = _sprRenderer.color;
        _col.a = Mathf.Lerp(_col.a, 0f, t);
        _sprRenderer.color = _col;
    }
}
