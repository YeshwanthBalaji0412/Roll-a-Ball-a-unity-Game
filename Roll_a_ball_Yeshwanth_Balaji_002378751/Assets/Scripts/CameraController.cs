using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    // reference to the player object
    public GameObject player;
    // stores the offset distance between the player and the camera
    private Vector3 offset;
    
    void Start()
    {
        // Calculate the initial distance between the player and the camera
        offset = transform.position - player.transform.position;
    }


    void LateUpdate()
    {
        // Update the camera position to match the player's position plus the offset
        transform.position = player.transform.position + offset;
    }
}
