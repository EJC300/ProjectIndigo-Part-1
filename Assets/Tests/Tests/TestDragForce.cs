using Aircraft;
using NUnit.Framework;
using System.Collections;
using Units;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
public class TestDragForce
{
   
    [Test]
    public void TestDragAtTotalForward300khm()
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
        Vector3 velocityForward = Vector3.forward * speedKmh;
        Vector3 dragForward = model.CalculateDragForce(def.dragForward.Evaluate(speedKmh /3.6f),velocityForward);
        Vector3 infinityVector = Vector3.forward * Mathf.Infinity;
        Vector3 epsilonVector = Vector3.forward * Mathf.Epsilon;
        
        Assert.AreNotEqual(infinityVector,dragForward);
        Assert.AreNotEqual(epsilonVector,dragForward);
        Debug.Log($"Drag Component Z is{dragForward.ToString()}");
    }

    [Test]
    public void TestDragAtForward300khmWithSideVelocityAt50Mph()
    {
        PlaneSO planeSO = AssetDatabase.LoadAssetAtPath<PlaneSO>("Assets/Unit/Plane/Data/TestJet.asset");
        Assert.IsNotNull(planeSO);

        PlaneData planeData = planeSO.planeData;
        Assert.NotNull(planeData);

        FlightModel model = new FlightModel();
        Assert.IsNotNull(model);
        FlightModelDef def = planeData.FlightModelDef;
        Assert.IsNotNull(def);
        float speedKmhForward = 300;
        float speedKmhLeft = 50;
        Vector3 velocityLeft = Vector3.left * speedKmhLeft;
        Vector3 velocityForward = Vector3.forward * speedKmhForward;
        Vector3 dragForward = model.CalculateDragForce(def.dragForward.Evaluate(speedKmhForward / 3.6f), velocityForward);
        Vector3 dragLeft = model.CalculateDragForce(def.dragForward.Evaluate(speedKmhLeft / 3.6f), velocityLeft);
        Vector3 totalForce = dragForward + dragLeft;
        Vector3 infinityVectorForward = Vector3.forward * Mathf.Infinity;
        Vector3 epsilonForward = Vector3.forward * Mathf.Epsilon;
        Vector3 infinityVectorLeft = Vector3.forward * Mathf.Infinity;
        Vector3 epsilonLeft = Vector3.forward * Mathf.Epsilon;
        Assert.AreNotEqual(infinityVectorForward, dragForward);
        Assert.AreNotEqual(epsilonForward, dragForward);
        Assert.AreNotEqual(infinityVectorLeft, dragLeft);
        Assert.AreNotEqual(epsilonLeft, dragLeft);
        Debug.Log($"Total Drag Force {totalForce}");

    }

}
