using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ComponentPlayer : MonoBehaviour
{
    public Animator _animator;
    public CharacterController _controller;

    public static ComponentPlayer Instance; 

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _controller = GetComponent<CharacterController>();

        if (Instance == null) Instance = this;
    }
}
