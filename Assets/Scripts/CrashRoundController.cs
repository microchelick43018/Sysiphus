using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static UnityEditor.Profiling.RawFrameDataView;

public class CrashRoundController : MonoBehaviour
{
    public enum RoundState { StartWaiting, CashoutWaiting, Running, Finished }

    [Header("Events")]
    public UnityEvent OnRoundStarted;
    public UnityAction OnMultiplierChanged;
    public UnityEvent OnRoundEnded;

    [Header("UI References")]
    [SerializeField] private Button _placeAndCashoutButton;
    [SerializeField] private TextMeshProUGUI _placeAndCashoutButtonText;
    [SerializeField] private MultiplierManager _multiplierManager;  // обновление текста множителя и прочего UI

    [Header("Game Settings")]
    [SerializeField] private MathModel _mathModel;
    [SerializeField] private SpeedManager _speedManager;
    [SerializeField] private TimeManager _timeManager;
    [SerializeField] private Player _player;

    private RoundState state = RoundState.StartWaiting;
    private float currentMultiplier;
    private double endMultiplier;

    private void Awake()
    {
        // Настроим изначальный вид кнопки
        SetState(RoundState.StartWaiting);
    }

    private void Update()
    {
        if (state != RoundState.Running)
            return;

        // считаем время и обновляем множитель
        _timeManager.Tick();
        float speed = _speedManager.GetCurrentSpeed(_timeManager.RoundElapsed);
        currentMultiplier += speed * Time.deltaTime;
        _multiplierManager.UpdateText(currentMultiplier);

        // проверяем краш
        if (currentMultiplier >= endMultiplier)
        {
            OnCrash();
        }
    }

    #region UI Handlers

    private void SetState(RoundState newState)
    {
        state = newState;
        _placeAndCashoutButton.onClick.RemoveAllListeners();

        switch (state)
        {
            case RoundState.StartWaiting:
                _placeAndCashoutButtonText.text = "PLACE BET";
                _placeAndCashoutButton.onClick.AddListener(StartRound);
                break;

            case RoundState.Running:
                _placeAndCashoutButtonText.text = "CASH OUT";
                _placeAndCashoutButton.onClick.AddListener(CashOut);
                break;

            case RoundState.Finished:
                _placeAndCashoutButtonText.text = "PLACE BET";
                _placeAndCashoutButton.onClick.AddListener(StartRound);
                break;
        }
    }

    #endregion

    #region Game Logic

    private void StartRound()
    {
        // Генерируем точку краша
        endMultiplier = _mathModel.GenerateNewEndMultiplier();

        // Сбрасываем
        currentMultiplier = 1f;
        _timeManager.ResetTimer();
        _multiplierManager.UpdateText(currentMultiplier);

        SetState(RoundState.Running);
    }

    private void CashOut()
    {
        if (state != RoundState.Running) return;

        state = RoundState.Finished;
        Debug.Log($"[Crash] Caught out at {currentMultiplier:F2}×");

        // Выглядит как окончание раунда
        _multiplierManager.ResetText();
        SetState(RoundState.Finished);
    }

    private void OnCrash()
    {
        if (state != RoundState.Running) return;

        state = RoundState.Finished;
        Debug.Log($"[Crash] Crashed at {endMultiplier}× — you lose");

        _multiplierManager.ResetText();
        SetState(RoundState.Finished);
    }

    #endregion
}
