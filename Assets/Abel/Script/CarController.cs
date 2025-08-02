using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class CarController : MonoBehaviour
{

    public float speed = 10f; // Speed of the car
    public float rotationSpeed = 100f; // Rotation speed of the car

    void Update()
    {
        // Move the car forward and backward
        float moveInput = Input.GetAxis("Vertical"); // W/S or Up/Down keys
        transform.Translate(Vector2.up * moveInput * speed * Time.deltaTime);

        // Rotate the car left and right
        float rotationInput = Input.GetAxis("Horizontal"); // A/D or Left/Right keys
        transform.Rotate(Vector3.forward, -rotationInput * rotationSpeed * Time.deltaTime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Pedestrian")
        {
            Debug.Log("hit");
            collision.gameObject.SetActive(false);
        }
    }



}

