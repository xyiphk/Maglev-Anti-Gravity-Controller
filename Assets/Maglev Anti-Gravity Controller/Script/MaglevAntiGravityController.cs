using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PowerPlant {
    [RequireComponent(typeof(Rigidbody))]
    public class MaglevAntiGravityController : MonoBehaviour
    {
        public Rigidbody RB;

        [Header("Main setting")]
        [Tooltip("Height from wheel to start effect")]
        public float startLevitateHeight;
        public float maxSuspendForce;
        public float poiseTorque;
        [Tooltip("Wheel effect checkpoint")]
        public Transform[] checkPoints;
        [Tooltip("just effect, if null will get checkpoint child - GetChild(0), but child also can be null")]
        public Transform[] wheelEffects;

        [Header("control setting")]
        public float driftForce;
        public float thrustForce;
        public float rotationalTorque;

        [Header("additional setting for turnover")]
        public Transform[] resetPoints;
        public float resetLength;
        public float resetTorque;
        float vertical;
        float horizontal;
        float rotational;
        float drag;
        float angularDrag;
        // Start is called before the first frame update
        void Start()
        {
            if(wheelEffects.Length == 0)
            {
                wheelEffects = new Transform[checkPoints.Length];
                for(int i = 0; i < checkPoints.Length; i++)
                {
                    Transform child = checkPoints[i].GetChild(0);
                    wheelEffects[i] = child;
                }
            }
            drag = RB.drag;
            angularDrag = RB.angularDrag;
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        void FixedUpdate()
        {
            float antiGravity = 0;
            Vector3 poiseAim = Vector3.zero;
            Vector3 forcePoint = Vector3.zero;
            RaycastHit hit;
            if(checkPoints.Length>0)
            {
                float forcePointWeight = 0;
                foreach(var pt in checkPoints)
                {
                    float force = 0;
                    if (Physics.Raycast(pt.position, -pt.up, out hit, startLevitateHeight))
                    {
                        force = Mathf.Lerp(0, maxSuspendForce/checkPoints.Length, (startLevitateHeight-(hit.point-pt.position).magnitude)/startLevitateHeight);
                        antiGravity += force;
                        //Vector3 n = hit.normal;
                        poiseAim += hit.normal/checkPoints.Length;
                    }
                    forcePoint += pt.position * force;
                    forcePointWeight += force;
                    Debug.DrawRay(pt.position, -pt.up * startLevitateHeight);

                    
                }
                if(forcePointWeight != 0)
                {
                    forcePoint /= forcePointWeight;//checkPoints.Length
                }
            }
            else
            {
                if (Physics.Raycast(transform.position, -transform.up, out hit, startLevitateHeight))
                {
                    antiGravity = Mathf.Lerp(0, maxSuspendForce, (startLevitateHeight-(hit.point-transform.position).magnitude)/startLevitateHeight);
                    //Vector3 n = hit.normal;
                    poiseAim = hit.normal;
                }
                forcePoint = RB.transform.TransformPoint(RB.centerOfMass);
                Debug.DrawRay(transform.position, -transform.up * startLevitateHeight);
            }

            RB.AddTorque(Vector3.Cross(transform.up,poiseAim) * poiseTorque, ForceMode.Acceleration);
            Vector3 suspendForce = Vector3.zero;
            if(antiGravity < 1)
            {
                suspendForce = -Physics.gravity * antiGravity;
            }
            else
            {
                suspendForce = -Physics.gravity + poiseAim*(antiGravity-1);
            }
            //RB.AddForce(suspendForce, ForceMode.Acceleration);
            RB.AddForceAtPosition(suspendForce, forcePoint, ForceMode.Acceleration);
            Debug.DrawRay(transform.position, -Physics.gravity/10 * antiGravity);

            if(poiseAim == Vector3.zero)//fly
            {
                Vector3 resetAim = Vector3.zero;
                float force = 0;
                if(resetPoints.Length != 0)
                {
                    foreach(var pt in resetPoints)
                    {
                        if(Physics.Raycast(pt.position, pt.up, out hit, resetLength))
                        {
                            resetAim = hit.normal;
                            force = Mathf.Lerp(0, resetTorque, (resetLength-(hit.point-pt.position).magnitude)/resetLength);
                            Debug.DrawRay(pt.position, pt.up * resetLength);
                            break;
                        }
                    }
                }
                else if(Physics.Raycast(transform.position, transform.up, out hit, resetLength))
                {
                    resetAim = hit.normal;
                    force = Mathf.Lerp(0, resetTorque, (resetLength-(hit.point-transform.position).magnitude)/resetLength);
                    Debug.DrawRay(transform.position, transform.up * resetLength);
                }
                RB.AddTorque(Vector3.Cross(transform.up,resetAim).normalized * Vector3.Dot(-transform.up,resetAim) * force, ForceMode.Acceleration);

                RB.drag = 0;
                RB.angularDrag = 0;
            }
            else
            {
                Vector3 controlForce = Vector3.forward*vertical + Vector3.right*horizontal;
                controlForce = Vector3.ClampMagnitude(controlForce, 1);
                if(controlForce.z>0)
                {
                    controlForce = controlForce * driftForce + Vector3.forward * thrustForce * controlForce.z;
                }
                else
                {
                    controlForce = controlForce * driftForce;
                }
                RB.AddRelativeForce(controlForce, ForceMode.Acceleration);
                
                RB.AddRelativeTorque(Vector3.up * rotational * rotationalTorque, ForceMode.Acceleration);

                RB.drag = drag;
                RB.angularDrag = angularDrag;

                foreach(var et in wheelEffects)
                {
                    if(et != null)
                    {
                        Vector3 lookat = Vector3.ProjectOnPlane(transform.forward, poiseAim);
                        et.rotation = Quaternion.LookRotation(lookat, poiseAim);
                    }
                }
            }
        }

        public void SetVertical(float value)
        {
            vertical = value;
        }
        public void SetHorizontal(float value)
        {
            horizontal = value;
        }
        public void SetRotational(float value)
        {
            rotational = value;
        }
    /*
        public void Impulse()
        {
            if(Physics.CheckSphere(transform.position, startLevitateHeight))
            {
                RB.AddForce(-Physics.gravity * .1f, ForceMode.VelocityChange);
            }
        }
    */
    }
}