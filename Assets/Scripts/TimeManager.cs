using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float RoundElapsed { get; private set; }

    public void ResetTimer() => RoundElapsed = 0f;

    public void Tick() => RoundElapsed += Time.deltaTime;
}
