using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float knockbackForce = 10f;
    [SerializeField] private float knockbackDecay = 30f;
    private CharacterControl _input;
    private Rigidbody2D _rb;

    private Vector2 _knockbackVelocity;
    void Start()
    {
        _input = GetComponent<CharacterControl>();
        _rb = GetComponent<Rigidbody2D>();
    }

    

    public void MovePlayer(float moveSpeed)
    {
        Vector2 move = _input.moveInput * (moveSpeed * Time.deltaTime);
        _rb.linearVelocity = move +  _knockbackVelocity;
        
        _knockbackVelocity = Vector2.MoveTowards(_knockbackVelocity, Vector2.zero, knockbackDecay * Time.fixedDeltaTime);
    }

    public void Knockback(Transform source)
    {
        Vector2 direction = transform.position - source.position;
        _knockbackVelocity = direction.normalized * knockbackForce;
    }

}
