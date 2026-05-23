using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class AIMob : MonoBehaviour
{
    public MobInfo Info;

    CapsuleCollider Collider;
    Rigidbody Rig;
    bool IsGrounded = false;

    Vector3 DesireDirection;
    Vector3[] DesirePaths;

    private void Start()
    {
        Collider = GetComponent<CapsuleCollider>();
        Rig = GetComponent<Rigidbody>();
    }
    private void Update()
    {

        SpeedLiited();
        Dammping();
    }
    void Walk()
    {
        Rig.AddForce(DesireDirection * Info.Speed * Time.deltaTime * 1000 ,ForceMode.Acceleration);
    }
    void SpeedLiited()
    {
        Vector3 Velocity = new Vector3(Rig.linearVelocity.x,0,Rig.linearVelocity.z);
        if (Velocity.magnitude > Info.Speed)
        {
            Vector3 ResetSpeed = Velocity.normalized * Info.Speed;
            ResetSpeed.y = Rig.linearVelocity.y;
            Rig.linearVelocity = ResetSpeed;
        }
    }
    void Dammping()
    {
        IsGrounded = Physics.SphereCast(transform.position, (Collider.radius - 0.1f), Vector3.down,out RaycastHit Hit, ((Collider.height / 2) + 0.1f) - (Collider.radius - 0.1f));
        if (DesireDirection.magnitude > 0 || !IsGrounded)
        {
            Rig.linearDamping = 0;
        }
        else
        {
            Rig.linearDamping = Info.Drag;
        }
    }
}
