using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public GameDirector gameDirector;
    public float JumpPowerf;
    private Rigidbody2D _rb;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Jump();
        }
    }

    private void Jump()
    {

        if (_rb.linearVelocityY < 0f)
        {
            _rb.linearVelocityY = 0f;
        }
        _rb.AddForceY(JumpPowerf,ForceMode2D.Impulse);
        gameDirector.audioManager.PlayJumpAudio();
    }
}
