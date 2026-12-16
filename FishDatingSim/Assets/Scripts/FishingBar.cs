using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class FishingBar : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField] float _upwardsMomentum;
    [SerializeField] float _maxMomentum;

    [SerializeField] GameObject _fishBar;
    [SerializeField] Collider2D _hookCollider;

    [SerializeField] GameObject _fishTimeBar;
    public float _timeOnFish;
    [SerializeField] float _fishTimeIncreaseSpeed;
    [SerializeField] float _fishTimeDecreaseSpeed;

    void Start()
    {
     _rb = GetComponent<Rigidbody2D>();
        Physics2D.IgnoreCollision(_fishBar.GetComponent<Collider2D>(), _hookCollider,true);
    }

    void FixedUpdate()
    {
        
        if (Mouse.current.leftButton.isPressed)
        {
            if (_rb.linearVelocityY < _maxMomentum)
            {
                _rb.AddForceY(_upwardsMomentum);

            }
        }

        float _sizeDifference = Mathf.Abs(_fishBar.GetComponent<SpriteRenderer>().size.y*_fishBar.transform.localScale.y - GetComponent<SpriteRenderer>().size.y* transform.localScale.y) / 2;
        if (Mathf.Abs(_fishBar.transform.position.y - transform.position.y) < _sizeDifference)
        {
            if (_timeOnFish < 1)
            {
                _timeOnFish += _fishTimeIncreaseSpeed;
            }
        }
        else if (_timeOnFish > 0)
        {
            _timeOnFish -= _fishTimeDecreaseSpeed;
        }
        else
        {
            _timeOnFish = 0;
        }
            _fishTimeBar.GetComponent<SpriteRenderer>().size = new Vector2(1, _timeOnFish);

    }
}
