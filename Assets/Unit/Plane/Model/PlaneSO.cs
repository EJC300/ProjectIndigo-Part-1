using UnityEngine;
using Units;
namespace Aircraft
{
    [CreateAssetMenu(fileName = "PlaneData", menuName = "AircraftSO/PlaneData")]
    public class PlaneSO : ScriptableObject
    {
      public PlaneData planeData;
    }
}