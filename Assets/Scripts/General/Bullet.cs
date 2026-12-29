using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    SphereCollider bulletCollider;

    private void Start()
    {
        bulletCollider = GetComponent<SphereCollider>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
