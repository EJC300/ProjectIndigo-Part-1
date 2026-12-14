using NUnit.Framework;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Aircraft;


public class TestLiftForceAndDirection
{
   
    [Test]
   public void TestLiftDirection()
    {
        PlaneSO planeSO = AssetDatabase.LoadAssetAtPath<PlaneSO>("Assets/Unit/Plane/Data/TestJet.asset");
        Assert.IsNotNull(planeSO);

        PlaneData planeData = planeSO.planeData;
        Assert.NotNull(planeData);

        FlightModel model = new FlightModel();
        Assert.IsNotNull(model);
        FlightModelDef def = planeData.FlightModelDef;
        Assert.IsNotNull(def);
        Vector3 airVelocity = Vector3.forward * 83;
        Vector3 liftForce = model.CalculateLiftForce(model.CalculateLift(def.cl.Evaluate(0.01f), airVelocity.magnitude, 1.22f),airVelocity,Vector3.right);
        Assert.AreNotEqual(liftForce.normalized * Mathf.Infinity, liftForce);
        Assert.AreNotEqual(liftForce.normalized * Mathf.Epsilon, liftForce);

        Assert.AreEqual(liftForce.normalized,Vector3.up);

        Debug.Log($"Lift Direction is {liftForce.normalized}");
        Debug.Log($"Lift Force is {liftForce}");
    }
}
