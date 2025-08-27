using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private double _balance = 1000.0;
    [SerializeField] private double _bet = 10.0;

    public void PlaceTheBet(double bet)
    {
        _balance -= bet;
    }

    public void CashOut(double multiplier)
    {
        double cashoutAmount = _bet * multiplier;
        _balance += cashoutAmount;
        Debug.Log($"Cashed out: {cashoutAmount} (Balance: {_balance})");
    }

    public double GetCurrentBalance()
    {
        return _balance;
    }
}
