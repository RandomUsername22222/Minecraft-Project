using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
[RequireComponent(typeof(Rigidbody))]
public class AIMob : MonoBehaviour
{
    public GridGeneratePath Grid;
    public MobInfo Info;

    CapsuleCollider Collider;
    Rigidbody Rig;
    bool IsGrounded = false;

    Vector3 DesireDirection;
    Vector3[] DesirePaths;

    private async void Start()
    {
        Collider = GetComponent<CapsuleCollider>();
        Rig = GetComponent<Rigidbody>();
        await Awaitable.WaitForSecondsAsync(1);
        DesirePaths = Grid.GeneratePath(transform.position,FindAnyObjectByType<PlayerMove>().transform.position).ToArray();
        FollowPath();
        while (true)
        {
            await Awaitable.WaitForSecondsAsync(1);
            DesirePaths = Grid.GeneratePath(transform.position, FindAnyObjectByType<PlayerMove>().transform.position).ToArray();
            FollowPath();
        }
    }
    private void Update()
    {

        SpeedLiited();
        Dammping();
        Walk();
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
    Vector3[] MindPaths;
    async void FollowPath()
    {
        if (MindPaths == DesirePaths) return;
        MindPaths = DesirePaths;
        Vector3[] MindPaths2 = DesirePaths;
        for (int i = 0; i < DesirePaths.Length; i++)
        {
            Vector3 Point = DesirePaths[i];
            Point.y = 0;
            while (Vector3.Distance(new Vector3(transform.position.x,0,transform.position.z),Point) > 1f)
            {
                if (MindPaths2 != DesirePaths) break; 
                DesireDirection = (Point - new Vector3(transform.position.x, 0, transform.position.z)).normalized;
                await Awaitable.WaitForSecondsAsync(0.1f);
            }
            DesireDirection = Vector3.zero;
        }
    }
}
