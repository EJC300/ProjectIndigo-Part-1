using Aircraft;
using NUnit.Framework;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
public class TestInducedDragForce
{
    [Test]
    public void TestInducedDrag()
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
            float inducedDragCoeff = model.CalculateInducedDrag(def.efficiency,def.wingArea);
            Assert.AreNotEqual(Mathf.Infinity, inducedDragCoeff);
            Assert.AreNotEqual(Mathf.Epsilon, inducedDragCoeff);
            Vector3 liftDirection = model.CalculateLiftForce(liftCoeff, Vector3.forward * speedMPS, Vector3.right);
            Vector3 inducedDragForce = model.CalculateInducedDragForce(inducedDragCoeff, liftDirection.normalized, Vector3.forward * speedMPS);
            Assert.AreNotEqual(liftDirection.normalized * Mathf.Infinity, liftDirection);
            Assert.AreNotEqual(inducedDragForce.normalized * Mathf.Infinity, inducedDragForce);
            Debug.Log($"The Calculated Value of LiftCoeff is {liftCoeff} - The Calculated Value Of InducedDrag value is {inducedDragCoeff}");
        }




    }
}
