using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody _rb;
    private float _horizontalMovement;
    private float _verticalMovement;
    private Vector3 _movement;
    [SerializeField] private float _speed = 2f;
    private Renderer _renderer;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();

        if (_rb != null)
        {
            _rb.linearDamping = 2f; // Augmente le drag pour plus d'inertie (ajuste selon le ressenti)
        }
    }

    void Update()
    {
        _horizontalMovement = Input.GetAxis("Horizontal");
        _verticalMovement = Input.GetAxis("Vertical");
        _movement = new Vector3(_horizontalMovement, 0.0f, _verticalMovement).normalized;

        if (_rb != null)
        {
            // Applique une force pour simuler l'inertie
            _rb.AddForce(_movement * _speed, ForceMode.Acceleration);
        }
        else
        {
            Debug.LogError("NoRigid");
        }

        if (_renderer != null && _renderer.material != null)
        {
            Vector2 offset = new Vector2(Time.time * 0f, Time.time * 1);
            _renderer.material.mainTextureOffset = offset;
        }
    }
}