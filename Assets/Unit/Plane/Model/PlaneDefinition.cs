
using Units;

namespace Aircraft {
    [System.Serializable ]
    public class PlaneData :BaseUnitDef 
    {
        public string Name;

        //FlightModelDef
        public FlightModelDef FlightModelDef;

        //HealthDef

        public PlaneData()
        {

        }
    }
}