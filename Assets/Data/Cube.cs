using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private QuestItem _questItem;
    private MeshRenderer _meshRenderer;
    private float _speedRotation = 5f;
    public bool isActivated { get; private set; } = false;

    public string Name { get; private set; } = " Û·";

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _meshRenderer = GetComponent<MeshRenderer>();
    }

    public void PrepereDrag()
    {
        _rigidbody.useGravity = false;

        _rigidbody.isKinematic = true;
        _rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        isActivated = true;
    }
    public void PrepereDrop()
    {
        _rigidbody.useGravity = true;

        _rigidbody.isKinematic = false;
        _rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;

        _questItem.enabled = true;
    }
    public void DropWithForce(Vector3 vectorDirections,float force)
    {
        _rigidbody.AddForce(vectorDirections * force, ForceMode.Impulse);
    }
}
