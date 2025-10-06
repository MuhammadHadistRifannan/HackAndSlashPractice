using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundedSc : MonoBehaviour
{
    public bool isGrounded { get; set; }
    void Update()
    {
        isGrounded = GetComponent<CharacterController>().isGrounded;
    }
}
