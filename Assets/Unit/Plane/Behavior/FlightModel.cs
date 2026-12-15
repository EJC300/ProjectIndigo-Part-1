using UnityEngine;

namespace Aircraft
{
    public class FlightModel
    {
       
       

        //DynamicPressure
        private float q;
        //TODO Add Aspect Ratio and Wingspan calculation
        public float CalculateLift(float cl,float speed,float rho)
        {
            q = 0.5f * cl * (speed * speed);
        
            return q * rho;  
            
        }

        public Vector3 CalculateDragForce(float dragCoeff,Vector3 velocity)
        {
            float speedSquared = velocity.magnitude * velocity.magnitude;
            Vector3 dragForce = 0.5f * speedSquared * dragCoeff * velocity.normalized;
          
            return dragForce;
        }
        //Drag Coeff is given by AOA curve
        public float CalculateInducedDrag(float efficiency,float AR)
        {
            return q / ( Mathf.PI *AR * efficiency);
        }

        public Vector3 CalculateInducedDragForce(float cid,Vector3 liftDirection,Vector3 flightDirection)
        {
            Vector3 inducedDragDirectionFromLift = Vector3.Cross(liftDirection, flightDirection).normalized;
            Vector3 inducedDragForce = cid * inducedDragDirectionFromLift;
            return inducedDragForce;
        }
        public Vector3 CalculateLiftForce(float liftCoeff,Vector3 linearVelocity,Vector3 right)
        {
            Vector3 normalVelocity = Vector3.Cross(linearVelocity, right);
            Vector3 liftDirection = Vector3.ProjectOnPlane(normalVelocity, Vector3.right).normalized;

            return liftCoeff * liftDirection;
           
        }

        public float CalculateEffectiveControlAngle(float maxAngle,float minAngle,float inputAngle)
        {
            
            float t = MathUtlils.InverseLerpSigned(maxAngle,minAngle, inputAngle);
            return q * Mathf.Lerp(minAngle, maxAngle, t);
        }

        public Vector3 CalculateControlForce(float angle,Vector3 axis)
        {
            //TODO see about deflecting the force off a lift projected forward twisting the lift 
            return angle * axis;
        }

        public bool CheckStall(float speed,float pitchAngle,float stallAngle,float minStallSpeed)
        {
            return (speed < minStallSpeed  && pitchAngle > stallAngle);

        }
        //Not Tested
        public float CalculateGForce(Vector3 gravity,Vector3 velocity,Vector3 up,Vector3 angularVelocity)
        {
            return Vector3.Dot(Vector3.Cross( velocity,angularVelocity) + gravity, up) / gravity.magnitude;
        }
       //TODO do calculate Stall -Calculate G forces
       public bool CheckStall(Vector3 forwardSpeed,float stallSpeed,float currentAngle ,float stallAngle)
        {
            return forwardSpeed.magnitude < stallSpeed &&  currentAngle > stallAngle;
        }
        public FlightModel()
        {

        }
    }
}
