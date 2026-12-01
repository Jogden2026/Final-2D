using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    private Rigidbody2D _rb;
    private Animator _animator;

    private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
        // Detect input to move player left/right, jump, and kick
        // Change character facing with SpriteRenderer.flipX value
        // Set animation parameters 
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    private void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        _rb.linearVelocity = new Vector2(moveInput * _speed, _rb.linearVelocity.y);

        if (moveInput < 0)
        {
            _facingLeft = true;
            _spriteRenderer.flipX = true;
        }

        else if (moveInput > 0)
        {
            _facingLeft = false;
            _spriteRenderer.flipX = false;
        }

        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && _isGrounded)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jump);
            _isGrounded = false;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }

        _animator.SetFloat("Speed", Mathf.Abs(moveInput));
        _animator.SetBool("IsGrounded", _isGrounded);


    }
    
    // ------------------------------------------------------------------------
    private void Kick()
    {
        _animator.SetTrigger("Kick");

        _kickLeft.SetActive(_facingLeft);
        _kickRight.SetActive(!_facingLeft);
        // Set animation parameter.

        // Either activate left or right kick based on character facing
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.

}
