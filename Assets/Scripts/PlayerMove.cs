using System;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    Rigidbody Rig;
    public float Speed;
    public float Drag;
    public float JumpPower;
    public float DelayJump;
    public float AirMutiple;
    Vector3 MovementDirect;
    BoxCollider Collider;
    bool CanJump = true;
    bool IsGrounded = false;
    void Start()
    {
        Collider = GetComponent<BoxCollider>();
        Rig = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Move();
        SpeedLimit();
        Jump();
        Dampping();
    }
    void Move()
    {
        float Vertical = Input.GetAxisRaw("Vertical");
        float Horizontal = Input.GetAxisRaw("Horizontal");

        Vector3 MoveDirect = Quaternion.Euler(0,Camera.main.transform.eulerAngles.y,0) * Vector3.forward * Vertical + Quaternion.Euler(0, Camera.main.transform.eulerAngles.y, 0) * Vector3.right * Horizontal;
        MovementDirect = MoveDirect;
        if (IsGrounded)
            Rig.AddForce(MoveDirect.normalized * Speed * Time.deltaTime * 1000);
        else
            Rig.AddForce(MoveDirect.normalized * Speed * AirMutiple * Time.deltaTime * 1000);
    }
    void Dampping()
    {
        if (MovementDirect.magnitude > 0 || (Vector3.up * Rig.linearVelocity.y).magnitude > 0.01f)
        {
            Rig.linearDamping = 0;
        }
        else
        {
            Rig.linearDamping = Drag;
        }
    }
    void SpeedLimit()
    {
        if (new Vector3(Rig.linearVelocity.x,1, Rig.linearVelocity.z).magnitude > Speed)
        {
            Vector3 ResetSpeed = new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z).normalized * Speed;
            Rig.linearVelocity = new Vector3(ResetSpeed.x,Rig.linearVelocity.y,ResetSpeed.z);
        }
    }
    void Jump()
    {

        IsGrounded = Physics.Raycast(transform.position, Vector3.down, (Collider.size.y / 2) + 0.1f);
        if (Input.GetButton("Jump") && IsGrounded && CanJump)
        {
            CanJump = false;
            Rig.linearVelocity = new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z);
            Rig.AddForce(Vector3.up * JumpPower,ForceMode.Impulse);
            Invoke("JumppingDelay",DelayJump);
        }
    }
    void JumppingDelay()
    {
        CanJump = true;
    }
}
