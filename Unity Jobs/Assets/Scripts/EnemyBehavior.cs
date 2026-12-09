using UnityEngine;

public class EnemyMove : MonoBehaviour 
{
    [SerializeField] private float _moveSpeed = 2.5f;
    [SerializeField] private float DistanceThreshhold = 30f;

    private Transform _playerTransform;

    private void Awake() 
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update() 
    {
        //look at player
        Vector2 direction = (_playerTransform.position - this.transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        this.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        
        //move towards player
        float distance = Vector2.Distance(_playerTransform.position, transform.position);
        if (distance <= DistanceThreshhold) 
        {
            this.transform.position += -(Vector3)direction * Time.deltaTime * _moveSpeed;
        }
    }
}