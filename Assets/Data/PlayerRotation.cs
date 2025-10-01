using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRotation : MonoBehaviour
{
    private const string LineRotationY = "Mouse Y";
    private const string LineRotationX = "Mouse X";

    private float _sensitivity = 35;
    private int _minRotation = -45;
    private int _maxRotation = 45;
    private float _mouseY;
    private float _mouseX;
    private float _rotationX;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        _mouseX = Input.GetAxis(LineRotationX);
        _mouseY = Input.GetAxis(LineRotationY);

        transform.parent.Rotate(Vector3.up * _mouseX * _sensitivity * Time.deltaTime);

        _rotationX -= _mouseY * _sensitivity * Time.deltaTime;
        _rotationX = Mathf.Clamp(_rotationX,_minRotation, _maxRotation);
        transform.localRotation = Quaternion.Euler(_rotationX, 0f, 0f);
        
    }
}
