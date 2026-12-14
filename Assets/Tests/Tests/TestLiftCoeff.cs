using UnityEngine;

using NUnit;
using NUnit.Framework;
using Aircraft;
using Units;
using UnityEditor; // Ensure this using directive is present for AssetDatabase
public class TestLiftCoeff
    
{
   

    [Test]
    public void TestLiftAt300KMWithAOAFrom0to13Degrees()
    {

       PlaneSO planeSO = AssetDatabase.LoadAssetAtPath<PlaneSO>("Assets/Unit/Plane/Data/TestJet.asset");
       Assert.IsNotNull(planeSO);

       PlaneData planeData = planeSO.planeData;
       Assert.NotNull(planeData);

       FlightModel model = new FlightModel();
       Assert.IsNotNull(model);
        FlightModelDef def = planeData.FlightModelDef;
        Assert.IsNotNull(def);
        float speedKmh = 300;

        float maxAngle = 13;
        float rho = 1.22f;
   
        for (int i = 0; i < maxAngle; i++)
        {
            float cl = def.cl.Evaluate(i);
            float speedMPS = speedKmh / 3.6f;
            float liftCoeff = model.CalculateLift(cl, speedMPS, rho);

            Assert.AreNotEqual(liftCoeff,Mathf.Infinity);
            Assert.AreNotEqual(liftCoeff, Mathf.Epsilon);
            
            Debug.Log($"The Calculated Value of LiftCoeff is {liftCoeff}");
        }

        
       
       
    }


}
