using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedManager : MonoBehaviour
{
    [Tooltip("Ќачальна€ скорость роста множител€")]
    [SerializeField] private float baseSpeed = 0.5f;
    [Tooltip("ƒополнительна€ скорость прибавл€етс€ каждую секунду")]
    [SerializeField] private float acceleration = 0.1f;

    /// <summary>
    /// „ем больше прошло времени Ч тем быстрее растЄт множитель
    /// </summary>
    public float GetCurrentSpeed(float elapsedSeconds)
    {
        return baseSpeed + acceleration * elapsedSeconds;
    }
}
