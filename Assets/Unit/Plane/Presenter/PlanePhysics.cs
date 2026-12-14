using UnityEngine;
namespace Aircraft
{
    [RequireComponent (typeof(Rigidbody))]
    public class PlanePhysics : MonoBehaviour
    {
        [SerializeField] private PlaneSO planeSO;
        private FlightModel flightModel;
        private PlaneData planeData;
    
        private Rigidbody rb;
        
        private float pitchPrev;
        private float yawPrev;
        private float rollPrev;
        
        private void Start()
        {
            rb.linearVelocity = transform.forward * 90;
            planeData = planeSO.planeData;
            rb = GetComponent<Rigidbody> ();
        }

        private void OnValidate()
        {
            planeData = planeSO.planeData;
            flightModel = new FlightModel();
            rb = GetComponent <Rigidbody> ();
        }
        private Vector3 flightVelocity()
        {
            return Vector3.Dot(transform.forward,rb.linearVelocity) * transform.forward;
        }
        private float AOA()
        {
            return Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.z) * Mathf.Rad2Deg;
        }
        private float CL()
        {
            return planeData.FlightModelDef.cl.Evaluate(AOA());
        }
        private void FixedUpdate()
        {
            ApplyLiftForce();
            ApplyTorque();
         
        }
        void ApplyThrust()
        {

        }
       void ApplyLiftForce()
        {
           
            float liftCoeff = -flightModel.CalculateLift(CL(), Vector3.Dot(transform.forward,rb.linearVelocity), 1.22f);
            Vector3 liftForce = flightModel.CalculateLiftForce(liftCoeff, rb.linearVelocity, Vector3.forward);
          
            rb.AddForce(liftForce,ForceMode.Impulse);
        }

        void ApplyDragForce()
        {
           
        }

        void ApplyAngularDrag()
        {

        }

       float Stall()
        {
            Vector3 aircraftForward =  transform.forward;
            Vector3 down = Physics.gravity;
            Vector3 crossTargetStall = (Vector3.Cross(aircraftForward, down));
            float angle = Vector3.Angle(aircraftForward,down) * Mathf.Deg2Rad;
           

            return Vector3.Dot(transform.right, Vector3.Slerp(transform.forward, crossTargetStall, angle * planeData.FlightModelDef.stallPitchDownSpeed * Time.fixedDeltaTime));
        }
        void ApplyTorque()
        {
            /*
             * 
             * get eulerangles of pitch yaw roll and stall using quaternion AngleAxis
             * convert to individual components of the quaternion to vector without w
             * 
             * 
             */

            float pitchInput = 0;
            float inputPitch = Mathf.Lerp(pitchInput, Stall(),flightVelocity().z);
            float pitch = inputPitch - pitchPrev;
            float yaw = 0;
            float roll = 0;
          

            Vector3 flightAngularDirection = new Vector3(pitch, yaw, roll);
            Vector3 currentAngularVelocity = flightAngularDirection;

            rb.AddRelativeTorque(currentAngularVelocity);

            pitchPrev = transform.InverseTransformDirection( rb.angularVelocity).x;
           
        }
    }
}