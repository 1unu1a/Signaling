using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Thief : MonoBehaviour
{
    [Header("Motion Options")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    private CharacterController _controller;
    private Vector3 _moveDirection;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        _moveDirection = new Vector3(moveX, 0f, moveZ);

        if (_moveDirection.magnitude > 0.1f)
        {
            _controller.Move(_moveDirection.normalized * moveSpeed * Time.deltaTime);
        }
    }
}