using UnityEngine;
using System.Collections;

public class GoldPickup : MonoBehaviour
{
    [SerializeField] private float attractSpeed = 1f;
    public int amount { get; private set; } = 1;

    private GameObject _target = null;
    private bool _collected = false;
    private SpriteRenderer _sprRenderer;
    
    void Awake()
    {
        _sprRenderer = GetComponent<SpriteRenderer>();
    }
    
    void FixedUpdate()
    {
        if (_collected)
        {
            transform.position = Vector3.MoveTowards(transform.position, _target.transform.position, Time.fixedDeltaTime * attractSpeed);
            
            if (gameObject.transform.position == _target.transform.position)
            {
                Destroy(gameObject, 0.1f);
            }
        }
    }

    void Update()
    {
        if (_collected)
        {
            FadeAlpha(Time.deltaTime * attractSpeed);
        }
    }
    
    public void TryCollect(GameObject target)
    {
        if (_target != null) return;
        _target = target;
        StartCoroutine(StartCollect(0.2f));
        
    }


    private IEnumerator StartCollect(float delay)
    {
        yield return new WaitForSeconds(delay);
        BeginMove();
    }

    private void BeginMove()
    {
        _collected = true;
    }
    
    void FadeAlpha(float t)
    {
        Color _col = _sprRenderer.color;
        _col.a = Mathf.Lerp(_col.a, 0f, t);
        _sprRenderer.color = _col;
    }
    
    
}
