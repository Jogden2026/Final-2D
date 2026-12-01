using UnityEngine;

public enum Rarity
{
    Common,
    Uncommon,
    Rare

}
// Add an enum to represent an item's rarity.

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    // Add a member variable to represent this item's rarity.
    [SerializeField] private Rarity _rarity;
    [SerializeField] private bool _enableVfx = false;
    private bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        if (_wasKicked) return;
        
        _wasKicked = true;
        _rigidbody.AddForce(force, ForceMode2D.Impulse);
        _gameController.Kicked(gameObject, _rarity);
        
        
        
        // Set the 'was kicked' flag.

        // Add the input force to the rigidbody to make the item fly.

        // Let the GameController know this object was kicked.
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_wasKicked)
        {
            Explode();
        }
        
        
        // If this object was kicked, explode.
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        if (_enableVfx && _explosionVfxPrefab != null)
        {
            Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
        // Create the explosion VFX.

        // Destroy this item.
    }
}
