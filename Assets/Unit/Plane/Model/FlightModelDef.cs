using Units;
using UnityEngine;
namespace Aircraft
{
    [System.Serializable]
    public class FlightModelDef
    {

        public AnimationCurve cl;
        public AnimationCurve dragForward, dragBackward, dragLeft, dragRight, dragUp, dragDown;
        public AnimationCurve inducedDragCoeff;

        public AnimationCurve parasiteDragCoeff;
        public float stallPitchDownSpeed;
        public float minStallSpeed;
        public float efficiency;
        public float wingArea;

        public float maxStallAngle;
        public float maxPitchAngle;
        public float minPitchAngle;
        public float maxYawAngle;
        public float minYawAngle;
        public float maxRollAngle;
        public float minRollAngle;

        



    }
}
