using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Balance : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _balanceText;
    [SerializeField] private Player _player;

    private void Awake()
    {
        _player = GetComponent<Player>();
        _balanceText = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        UpdateBalance();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateBalance()
    {
        _balanceText.text = $"BALANCE: {_player.GetCurrentBalance()}";
    }
}
