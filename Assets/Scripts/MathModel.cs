using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MathModel : MonoBehaviour
{
    public static double RTP = 0.97; // Return to Player

    public double GenerateNewEndMultiplier()
    {
        System.Random random = new System.Random();
        double result = 1 / random.NextDouble() * RTP;
        return result;
    }
}
