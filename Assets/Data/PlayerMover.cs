using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(CharacterController))]

public class PlayerMover : MonoBehaviour
{
    private const string Horizontal = "Horizontal";
    private const string Vertical = "Vertical";

    private float _speed = 10;
    private CharacterController _characterController;
    private float _directionHorizontal;
    private float _directionVertical;
    private Vector3 _move;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>(); 
    }

    private void FixedUpdate()
    {
        _directionVertical = Input.GetAxis(Vertical);
        _directionHorizontal= Input.GetAxis(Horizontal);

        _move = transform.forward * _directionVertical + transform.right * _directionHorizontal;

        _characterController.Move(_move * _speed * Time.deltaTime);
    }
}
