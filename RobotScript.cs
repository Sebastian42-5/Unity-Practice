float torque = 10f; 
Vector3 torqueAxis = transform.up;
rb.AddTorque(torqueAxis * torque);


float angularVelocity = rb.angularVelocity.magnitude;
float power = torque * angularVelocity;

// using UnityEngine;

// public class JointTorqueLogger : MonoBehaviour
// {
//     private HingeJoint hingeJoint;

//     void Start()
//     {
//         hingeJoint = GetComponent<HingeJoint>();
//     }

//     void FixedUpdate()
//     {
//         // Get the current torque acting on the joint
//         Vector3 currentTorque = hingeJoint.currentTorque;
//         Debug.Log("Joint Torque: " + currentTorque.magnitude);
//     }

float mass = ArticulationBody.mass;
float torque = ArticulationBody.JointForce;
float acceleration = ArticulationBody.acceleration;

float energy = power * Time.fixedDeltaTime;