using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

public class AttackSc : MonoBehaviour
{
    private Animator _animator;
    private CharacterController _controller;

    private float time = 1f, timer;

    public static bool canAttack { get; set; } = false;

    private int idx { get; set; } = 1;

    // Start is called before the first frame update
    void Awake()
    {
        _animator = GetComponent<Animator>();
        _controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Attack(); 
    }

    void Attack()
    {
        if (idx > 3) idx = 1;

        if (timer <= 0)
        {
            canAttack = true;
        }
        else
        {
            timer -= Time.deltaTime;
        }

        if (canAttack && Input.GetMouseButtonDown(0))
        {
            _animator.SetTrigger($"Attack_{idx}");
            idx++;
            timer = time;
            canAttack = false;
        }
    }
}
