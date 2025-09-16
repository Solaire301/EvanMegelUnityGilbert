using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody _rb;
    private float _horizontalMovement;
    private float _verticalMovement;
    private Vector3 _movement;
    [SerializeField] private float _speed = 2;
    private Renderer _renderer;
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        
        _renderer = GetComponent<Renderer>(); 


    }

    // Update is called once per frame
    void Update()
    {
        _horizontalMovement = Input.GetAxis("Horizontal");
        _verticalMovement = Input.GetAxis("Vertical");
        _movement = new Vector3(_horizontalMovement, 0.0f, _verticalMovement);
        _movement.Normalize();
        _movement *= _speed;
        _movement.y = _rb.linearVelocity.y;

        if (_rb != null)
        {
            _rb.linearVelocity = _movement;
        }
        else
        {
            Debug.LogError("NoRigid");
            
        }
        if (_renderer != null && _renderer.material != null)
        {
            Vector2 offset = new Vector2(Time.time * 0f, Time.time * 1); // Offset pour faire bouger vers la droite sanglier
            _renderer.material.mainTextureOffset = offset;
        }
    }
}
