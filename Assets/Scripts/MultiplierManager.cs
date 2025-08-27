using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MultiplierManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI  _multiplierText;

    public void UpdateText(float value)
    {
        _multiplierText.text = $"{value:F2}×";
    }

    public void ResetText()
    {
        _multiplierText.text = "";
    }
}
