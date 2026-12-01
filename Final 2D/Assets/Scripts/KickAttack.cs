using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 0.1f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    private float _timer;
    // Add a member variable to represent the timer.

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        _timer = _lifetime;
        
        // Setup timer
    }

    private void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            gameObject.SetActive(false);
        }
    }
    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Kickable kickable))
        {
            kickable.Kick(_kickAmount);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
}