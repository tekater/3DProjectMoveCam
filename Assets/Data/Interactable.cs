using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private int _sizeAim;
    [SerializeField] private string _aimChar;
    [SerializeField] private Transform _startPointRay; // Точка начала луча
    [SerializeField] private Transform _itemPosition;
    [SerializeField] private float _rayDistance;
    [SerializeField] private float _rotationSpeed = 100f;
    /*
        [SerializeField] private Text _nameObj;
        [SerializeField] private float _force;*/

    private float _aimPositionDrawX;
    private float _aimPositionDrawY;
    private RaycastHit _raycastHit;// куда попали лучом
    private Ray _ray; // Луч
    private bool _isHaveItem = false;
    private Cube _tempCube;
    private float _force;
    private void Update()
    {
        CastRay();
        TakeItem();
        RotateItem();
    }

    private void RotateItem()
    {
        if (_isHaveItem && _tempCube != null)
        {
            float scrollInput = Input.GetAxis("Mouse ScrollWheel");
            if (scrollInput != 0)
            {
                float rotationAmount = scrollInput * _rotationSpeed * Time.deltaTime;
                _tempCube.transform.Rotate(Vector3.up, rotationAmount, Space.World);
            }
        }
    }

    private void CastRay()
    {
        _ray = new Ray(_startPointRay.position, _camera.transform.forward);

        Debug.DrawRay(_ray.origin, _ray.direction * _rayDistance,Color.red); // прорисовка луча
    }

    private void DropWithForсe()
    {
        if (Input.GetKey(KeyCode.F) && _isHaveItem)
        {
            _tempCube.PrepereDrop();
            _tempCube.DropWithForce(_camera.transform.forward,_force);
        }
    }

    private void CheckDoor()
    {
        if (Input.GetKey(KeyCode.E))
        {
            if (Physics.Raycast(_ray, out _raycastHit, _rayDistance))
            {
                if(_raycastHit.transform.TryGetComponent<Door>(out Door door) && _tempCube != null)
                {
                    Destroy(door.gameObject);
                    Destroy(_tempCube.gameObject, 0.1f);
                    Drop();
                }
            }
        }
    }

    private void TakeItem()
    {
        if (Input.GetMouseButtonDown(0) && _isHaveItem == false)
        {
            if(Physics.Raycast(_ray,out _raycastHit,_rayDistance))
            {
                if(_raycastHit.transform.TryGetComponent<Cube>(out Cube cube))
                {
                    //_nameObj.text = cube.Name;
                    _tempCube = cube;
                    _tempCube.PrepereDrag(); // подготовка куба к взятию
                    Drag();
                }
            }
        }
        else if(Input.GetMouseButtonDown(0) && _isHaveItem == true)
        {
            Drop();
        }
    }
    private void Drag()
    {
        _isHaveItem = true;
        _tempCube.transform.position = _itemPosition.position;
        _tempCube.transform.SetParent(this.transform);
    }
    private void Drop()
    {
        _isHaveItem = false;
        _tempCube.PrepereDrop();
        _tempCube.transform.SetParent(null);
        _tempCube = null;
    }

    private void OnGUI() // Прорисовка прицела
    {
        _aimPositionDrawX = _camera.pixelWidth / 2 - _sizeAim / 4;
        _aimPositionDrawY = _camera.pixelHeight / 2 - _sizeAim / 2;

        GUI.Label(new Rect(_aimPositionDrawX, _aimPositionDrawY, _sizeAim, _sizeAim), _aimChar);
    }
}
