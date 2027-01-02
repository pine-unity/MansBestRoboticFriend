using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] float force;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("AIBO"))
        {
            Vector3 direction = transform.position - collision.gameObject.transform.position;
            direction.y = 0;
            rb.AddForce(direction.normalized * force, ForceMode.Impulse);
        }
    }
}
