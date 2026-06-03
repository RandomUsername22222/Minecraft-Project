using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class Monter : MonoBehaviour
{
    public Transform Player;
    public float UpdateRate;
    public float JumpPower;
    public float DelayJump;
    public float Speed;

    List<Node> _Path;
    int PathIndex;

    CapsuleCollider Collider;
    Rigidbody Rig;
    private void Start()
    {
        Rig = GetComponent<Rigidbody>();
        Collider = GetComponent<CapsuleCollider>();
        StartCoroutine(UpdatePath());
    }

    IEnumerator UpdatePath()
    {
        while (true)
        {
            _Path = PathFinder.Instance.FindPath(transform.position, Player.position);
            PathIndex = 0;
            yield return new WaitForSeconds(UpdateRate);
        }
    }

    private void Update()
    {
        FollowPath();
    }
    void FollowPath()
    {
        if (_Path == null || PathIndex >= _Path.Count) return;
        Vector3 Target = _Path[PathIndex].WorldPos;

        Vector3 Direct = new Vector3(Player.position.x,0, Player.position.z) - new Vector3(Target.x,0, Target.z);
        Rig.AddForce(Direct.normalized * Speed * 1000 * Time.deltaTime);
        LimitSpeed();
        OnJump();
        if (Vector3.Distance(transform.position, Target) < 0.1f) PathIndex++;
    }

    bool IsJumpDelay = false;
    bool IsGrounded;
    void OnJump()
    {
        Vector3 Target = _Path[PathIndex].WorldPos;
        Vector3 Direct = Player.position - Target;
        IsGrounded = Physics.SphereCast(transform.position,Collider.radius - 0.1f,Vector3.down,out RaycastHit hit,(Collider.height / 2) + 0.01f);
        if (Direct.y > 0 && IsGrounded && !IsJumpDelay)
        {
            IsJumpDelay = true;
            Rig.linearVelocity = new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z);
            Rig.AddForce(Vector3.up * JumpPower, ForceMode.Impulse);
            Invoke("OnJumpDelay", DelayJump);
        }
    }

    void OnJumpDelay()
    {
        IsJumpDelay = false;
    }
    void LimitSpeed()
    {
        Vector3 Velocity = new Vector3(Rig.linearVelocity.x, 0, Rig.linearVelocity.z);
        if (Rig.linearVelocity.magnitude > Speed)
        {
            Velocity = Velocity.normalized * Speed;
            Rig.linearVelocity = new Vector3(Velocity.x, Rig.linearVelocity.y, Velocity.z);
        }
    }
    private void OnDrawGizmos()
    {
        if (_Path == null) return;

        Gizmos.color = Color.yellow;
        foreach (Node node in _Path)
        {
            Gizmos.DrawCube(node.WorldPos + Vector3.up * 0.1f, Vector3.one * 0.3f);
        }
    }
}
