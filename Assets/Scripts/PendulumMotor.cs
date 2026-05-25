using UnityEngine;

[RequireComponent(typeof(HingeJoint))]
public class PendulumMotor : MonoBehaviour
{
    public float targetVelocity = 150f;
    public float force = 100f;

    void Start()
    {
        HingeJoint hinge = GetComponent<HingeJoint>();
        JointMotor motor = hinge.motor;
        motor.targetVelocity = targetVelocity;
        motor.force = force;
        hinge.motor = motor;
        hinge.useMotor = true;
    }
}