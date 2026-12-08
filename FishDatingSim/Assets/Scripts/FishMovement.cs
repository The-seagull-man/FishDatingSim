using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class FishMovement : MonoBehaviour
{
    Rigidbody2D _rb;
    [SerializeField] private float _speed;
    [SerializeField] private float _directionChangeChance; // in percent
    [SerializeField] private float _standStillChance; // in percent
    [SerializeField] private float _timer; // how often to check the chance to do something else
    [SerializeField] private float _currentTime;


    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _timer = 0;
    }
    private void FixedUpdate()
    {
        _currentTime += Time.deltaTime;

        if (_currentTime > _timer)
        {
            if (Random.Range(0, 100) <= _directionChangeChance)
            {
                ChangeDirection();
            }

            if (Random.Range(0, 100) >= _standStillChance)
            {
                StartCoroutine("MoveFish");
            }
            else StopCoroutine("MoveFish");
            _currentTime = 0;
        }
    }
    void MoveFish()
    {
        _rb.AddForceY(_speed);
    }

    void ChangeDirection()
    {
        _speed *= -1;
    }
}
