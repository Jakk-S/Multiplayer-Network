using UnityEngine;
using System.Collections;
public class MeleeAttack : MonoBehaviour
{
    public float attackStaminaCost = 100f;
    public bool isAttacking { get; private set;} = false;
    public GameObject owner { get; private set; } = null;
    
    [SerializeField] private GameObject attackBox;
    [SerializeField] private float attackStayTime = 0.4f;
    
    private CharacterControl _control;
    private PolygonCollider2D _collider;
    private SpriteRenderer _sprRenderer;
    private Animator _attackAnimator;

   
    
    
    
    void Awake()
    {
        _control  = GetComponentInParent<CharacterControl>();
        
        if (attackBox == null) return;
        _collider = attackBox.GetComponent<PolygonCollider2D>();
        _sprRenderer = attackBox.GetComponent<SpriteRenderer>();
        _attackAnimator = attackBox.GetComponent<Animator>();
    }

    void Start()
    {
        SetSpriteAlpha(0f);
        _collider.enabled = false;
        
        owner = gameObject.transform.parent.gameObject;
    }

    public void DoAttack()
    {
        if (!_control.attackInput.Equals(Vector2.zero) && !isAttacking)
        {
            StartCoroutine(AttackRoutine(_control.attackInput));
        }
        
        if(!isAttacking)
        {
            if (_sprRenderer.color.a != 0f)
            {
                SetSpriteAlpha(0f);
            }
        }
        
    }

    void SetSpriteAlpha(float alpha)
    {
        Color _col = _sprRenderer.color;
        _col.a = alpha;
        _sprRenderer.color = _col;
    }

    IEnumerator AttackRoutine(Vector2 direction)
    {
        transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
        
        isAttacking = true;
        _collider.enabled = true;
        SetSpriteAlpha(1f);
        _attackAnimator.Play("Attack_Box_Anim", 0, 0f);
        yield return new WaitForSeconds(attackStayTime);
        
        _collider.enabled = false;
        SetSpriteAlpha(0f);
        isAttacking = false;
    }

    public bool CanAttack()
    {
        if (isAttacking || _control.attackInput == Vector2.zero) return false;
        return true;
    }

    void OnDrawGizmos()
    {
        if (_collider == null) return;
        _collider = attackBox.GetComponent<PolygonCollider2D>();
        Gizmos.color = Color.red;

        
        Vector2[] points = _collider.GetPath(0);

        for (int i = 0; i < points.Length; i++)
        {
            Vector2 a = points[i];
            Vector2 b = points[(i + 1) % points.Length];
                
            Vector3 worldA = transform.TransformPoint(a);
            Vector3 worldB = transform.TransformPoint(b);

            Gizmos.DrawLine(worldA, worldB);
        }
        
    }
}
