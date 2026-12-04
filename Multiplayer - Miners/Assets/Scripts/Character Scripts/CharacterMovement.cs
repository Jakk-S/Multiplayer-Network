using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float knockbackForce = 10f;
    [SerializeField] private float knockbackDecay = 30f;
    private CharacterControl _input;
    private Rigidbody2D _rb;

    private Vector2 _knockbackVelocity;

    private void Awake()
    {
        _input = GetComponent<CharacterControl>();
        _rb = GetComponent<Rigidbody2D>();
    }



    public void MovePlayer(float moveSpeed)
    {
        Vector2 move = Vector2.ClampMagnitude(_input.moveInput, 1f);
        move *= moveSpeed;

        _rb.linearVelocity = move + _knockbackVelocity;
        
        _knockbackVelocity = Vector2.MoveTowards(_knockbackVelocity, Vector2.zero, knockbackDecay * Time.fixedDeltaTime);
    }

    public void Knockback(Transform source)
    {
        Vector2 direction = transform.position - source.position;
        _knockbackVelocity = direction.normalized * knockbackForce;
    }

}
