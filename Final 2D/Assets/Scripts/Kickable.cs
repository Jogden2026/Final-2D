using UnityEngine;

public enum Rarity
{
    Common,
    Uncommon,
    Rare
}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    [SerializeField] private AudioClip _explosionSfx;
    [SerializeField] private Rarity _rarity;

    private bool _wasKicked;
    private GameController _gameController;

    private void Start()
    {
        _gameController = GameObject.FindAnyObjectByType<GameController>();
    }

    public void Kick(Vector3 force)
    {
        if (_wasKicked) return;

        _wasKicked = true;
        _rigidbody.AddForce(force, ForceMode2D.Impulse);
        _gameController.Kicked(gameObject, _rarity);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_wasKicked)
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (_explosionVfxPrefab != null)
        {
            Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);
        }

        if (_explosionSfx != null)
        {
            AudioSource.PlayClipAtPoint(_explosionSfx, transform.position);
        }

        Destroy(gameObject);
    }
}