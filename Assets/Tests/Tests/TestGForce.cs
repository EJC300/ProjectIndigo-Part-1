using NUnit.Framework;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Aircraft;
public class TestGForce
{
    // A Test behaves as an ordinary method
    [Test]
   public void TestGravity()
    {
        PlaneSO planeSO = AssetDatabase.LoadAssetAtPath<PlaneSO>("Assets/Unit/Plane/Data/TestJet.asset");
        Assert.IsNotNull(planeSO);

        PlaneData planeData = planeSO.planeData;
        Assert.NotNull(planeData);

        FlightModel model = new FlightModel();
        Assert.IsNotNull(model);
        FlightModelDef def = planeData.FlightModelDef;
        Assert.IsNotNull(def);
        
        float gForce = model.CalculateGForce(Vector3.down * -9.81f,Vector3.forward * 400,Vector3.up ,Vector3.right * 15 * Mathf.Deg2Rad);
        Assert.AreNotEqual(gForce * Mathf.Infinity, gForce);
     
        Debug.Log(gForce);
    
        }

}
