using UnityEngine;
using System.Collections;

public class MeleeAttack : MonoBehaviour
{
    public float attackStaminaCost = 100f;
    // public bool isAttacking { get; private set;} = false;
    // public GameObject owner { get; private set; } = null;

    // [SerializeField] private GameObject attackBox;
    [SerializeField] private PolygonCollider2D attackBox;
    [SerializeField] private SpriteRenderer attackSprite;
    [SerializeField] private float attackStayTime = 0.4f;

    public GameObject owner;

    private CharacterControl _control;
    private bool isAttacking;
    //private PolygonCollider2D _collider;
    //private SpriteRenderer _sprRenderer;
    private Animator _attackAnimator;

   
    
    
    
    void Awake()
    {
        _control  = GetComponentInParent<CharacterControl>();

        //if (attackBox == null) return;
        //_collider = attackBox.GetComponent<PolygonCollider2D>();
        //_sprRenderer = attackBox.GetComponent<SpriteRenderer>();

        attackBox.enabled = false;

        SetAttackVisible(false);
        _attackAnimator = attackBox.GetComponent<Animator>();
    }

    void Start()
    {
        //SetSpriteAlpha(0f);
        //_collider.enabled = false;
        
        owner = transform.parent.gameObject;
    }

    public void DoAttack(Vector2 attackDir)
    {
        if (attackDir == Vector2.zero || isAttacking) return;
        
        StartCoroutine(AttackRoutine(attackDir));
    }

    //void SetSpriteAlpha(float alpha)
    //{
    //    Color _col = _sprRenderer.color;
    //    _col.a = alpha;
    //    _sprRenderer.color = _col;
    //}

    private IEnumerator AttackRoutine(Vector2 direction)
    {
        SetAttackDir(direction);
        SetAttackVisible(true);

        isAttacking = true;
        //_collider.enabled = true;
        //SetSpriteAlpha(1f);

        attackBox.enabled = true;
        
        _attackAnimator.Play("Attack_Box_Anim", 0, 0f);
        yield return new WaitForSeconds(attackStayTime);
        
        attackBox.enabled = false;
        SetAttackVisible(false);

        //_collider.enabled = false;
        //SetSpriteAlpha(0f);
        isAttacking = false;
    }

    private IEnumerator RemoteAttackVisualRoutine(Vector2 direction)
    {
        SetAttackDir(direction);
        SetAttackVisible(true);

        _attackAnimator.Play("Attack_Box_Anim", 0, 0f);

        yield return new WaitForSeconds(attackStayTime);

        SetAttackVisible(false);
    }

    public bool CanAttack()
    {
        if (isAttacking || _control.attackInput == Vector2.zero) return false;
        return true;
    }

    private void SetAttackDir(Vector2 dir)
    {
        transform.up = dir.normalized;
    }

    private void SetAttackVisible(bool visible)
    {
        Color color = attackSprite.color;
        color.a = visible ? 1f : 0f;
        attackSprite.color = color;
    }

    public void PlayRemoteAttackVisual(Vector2 attackDir)
    {
        if (attackDir == Vector2.zero) return;

        StartCoroutine(RemoteAttackVisualRoutine(attackDir));
    }

    //void OnDrawGizmos()
    //{
    //    if (_collider == null) return;
    //    _collider = attackBox.GetComponent<PolygonCollider2D>();
    //    Gizmos.color = Color.red;

        
    //    Vector2[] points = _collider.GetPath(0);

    //    for (int i = 0; i < points.Length; i++)
    //    {
    //        Vector2 a = points[i];
    //        Vector2 b = points[(i + 1) % points.Length];
                
    //        Vector3 worldA = transform.TransformPoint(a);
    //        Vector3 worldB = transform.TransformPoint(b);

    //        Gizmos.DrawLine(worldA, worldB);
    //    }
        
    //}
}
