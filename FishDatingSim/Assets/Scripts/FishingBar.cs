using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class FishingBar : MonoBehaviour
{
    private Rigidbody2D _rb;
    [SerializeField] float upwardsMomentum;
    [SerializeField] float maxMomentum;
    void Start()
    {
     _rb = GetComponent<Rigidbody2D>();   
    }

    void FixedUpdate()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            if (_rb.linearVelocityY < maxMomentum)
            {
                _rb.AddForceY(upwardsMomentum);

            }
        }
    }
}
