using Aircraft;
using NUnit.Framework;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
public class TestControlAngle
{
    [UnityTest]
    IEnumerator TestLiftOver30SecondsWithPitch()
    {
        int t = 0;
        int maxTime = 30;
        float rho = 1.22f;
        PlaneSO planeSO = AssetDatabase.LoadAssetAtPath<PlaneSO>("Assets/Unit/Plane/Data/TestJet.asset");
        Assert.IsNotNull(planeSO);

        PlaneData planeData = planeSO.planeData;
        Assert.NotNull(planeData);

        FlightModel model = new FlightModel();
        Assert.IsNotNull(model);
        FlightModelDef def = planeData.FlightModelDef;
        Assert.IsNotNull(def);




        yield return new WaitForSeconds(0.112f);
        while (t < maxTime)
        {
           

            float speedKmh = 300;

            float maxAngle = 13;
          
            t++;
        }
    }

}
