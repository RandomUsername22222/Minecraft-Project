using DG.Tweening;
using System;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    Rigidbody Rig;
    public float Speed;
    public float Sprint;
    public float Drag;
    public float JumpPower;
    public float DelayJump;
    public float AirMutiple;

    Vector3 MovementDirect;
    CapsuleCollider Collider;
    bool CanJump = true;
    bool IsGrounded = false;
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Collider = GetComponent<CapsuleCollider>();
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
        float SetSpeed = 0;
        SetSpeed = Speed;
        SetSpeed = OnSprint();
        if (Vertical < 0)
        {
            SetSpeed /= 2;
        }
        if (IsGrounded)
            Rig.AddForce(MoveDirect.normalized * SetSpeed * Time.deltaTime * 1500, ForceMode.Acceleration);
        else
            Rig.AddForce(MoveDirect.normalized * SetSpeed * AirMutiple * Time.deltaTime * 1000,ForceMode.Acceleration);
    }
    float OnSprint()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            Camera.main.DOFieldOfView(80, 0.5f);
            return Sprint;
        }
        Camera.main.DOFieldOfView(70,0.5f);
        return 1;
    }
    void Dampping()
    {
        if (MovementDirect.magnitude > 0 || Input.GetButton("Jump") || !IsGrounded)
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
        if (!Input.GetKey(KeyCode.LeftShift) && new Vector3(Rig.linearVelocity.x,0, Rig.linearVelocity.z).magnitude > Speed)
        {
            Vector3 ResetSpeed = new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z).normalized * Speed;
            Rig.linearVelocity = new Vector3(ResetSpeed.x,Rig.linearVelocity.y,ResetSpeed.z);
        }
        else if (Input.GetKey(KeyCode.LeftShift) && new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z).magnitude > Sprint)
        {
            Vector3 ResetSpeed = new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z).normalized * Sprint;
            Rig.linearVelocity = new Vector3(ResetSpeed.x, Rig.linearVelocity.y, ResetSpeed.z);
        }
    }
    void Jump()
    {

        IsGrounded = Physics.SphereCast(transform.position,0.3f, Vector3.down,out RaycastHit Hit, (Collider.height / 2) + 0.1f - 0.3f,LayerMask.GetMask("Default"));
        if (Input.GetButton("Jump") && IsGrounded && CanJump)
        {
            CanJump = false;
            Rig.linearVelocity = new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z);
            Rig.AddForce(Vector3.up * JumpPower,ForceMode.Impulse);
            Invoke("JumppingDelay",DelayJump);
            if (MovementDirect.magnitude == 0)
            {
                Vector3 Friction = new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z) / 4;
                Rig.linearVelocity = new Vector3(Friction.x, Rig.linearVelocity.y, Friction.z);
                if (new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z).magnitude < 0.01f) Rig.linearVelocity = new Vector3(0, Rig.linearVelocity.y, 0);
            }    
        }
    }
    void JumppingDelay()
    {
        CanJump = true;
    }
}
