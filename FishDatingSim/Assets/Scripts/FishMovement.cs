using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class FishMovement : MonoBehaviour
{
    Rigidbody2D _rb;
    [SerializeField] private float _speed;
    [SerializeField] private float _directionChangeChance; // in percent
    [SerializeField] private float _standStillChance; // in percent
    private float _timer = 0; // how often to check the chance to do something else - Jeg tror det er bedst hvis det er på 0 men der er mulighed for at ændre det
    [SerializeField] private float _currentTime;
    [SerializeField] LineRenderer _lineRenderer;

    enum HardDifficulty
    { 
        speed = 7,
        directionChangeChance = 10,
        standStillChance = 60,
    }
    enum MediumDifficulty
    {
        speed = 5,
        directionChangeChance = 6,
        standStillChance = 70
    }
    enum EasyDifficulty
    {
        speed = 3,
        directionChangeChance = 4,
        standStillChance = 85
    }

    public void ChangeDifficulty(string difficulty)
    {
        switch (difficulty)
        {
            case "Hard":
                _speed = (float)HardDifficulty.speed;
                _directionChangeChance = (float)HardDifficulty.directionChangeChance;
                _standStillChance = (float)HardDifficulty.standStillChance;
            break;

            case "Medium":
                _speed = (float)MediumDifficulty.speed;
                _directionChangeChance = (float)MediumDifficulty.directionChangeChance;
                _standStillChance = (float)MediumDifficulty.standStillChance;
                break;

            case "Easy":
                _speed = (float)EasyDifficulty.speed;
                _directionChangeChance = (float)EasyDifficulty.directionChangeChance;
                _standStillChance = (float)EasyDifficulty.standStillChance;
                break;
        }
    }
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _currentTime = 0;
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
        _lineRenderer.SetPosition(1, new Vector3(transform.position.y, 0, 0));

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
