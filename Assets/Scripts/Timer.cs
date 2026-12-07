using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Timer : MonoBehaviour
{
    public Image loading;
    public TMP_Text timmerText;
    public GameObject gameOverPanel;
    public GameObject doubleRewardPanel;
    [SerializeField] float _duration;
    [SerializeField] float _remainingTime;

    public GameManager gameManager;

    Coroutine _timerRoutine;

    private void OnEnable()
    {
        PlayTimer(i => timmerText.text = i, j => loading.fillAmount = j, GameOver);
    }
    public void GameOver()
    {
        gameManager.Reset();
        gameOverPanel.SetActive(true);
        doubleRewardPanel.SetActive(true);
        this.gameObject.SetActive(false);
    }
    public void StopTimer()
    {
        if (_timerRoutine != null)
            StopCoroutine(_timerRoutine);
    }

    public void PlayTimer(Action<string> text = null, Action<float> amount = null, Action onTimerEnd = null)
    {
        _timerRoutine = StartCoroutine(CalculateTimer(text, amount, onTimerEnd));
    }

    private IEnumerator CalculateTimer(Action<string> text = null, Action<float> amount = null, Action onTimerEnd = null)
    {
        _remainingTime = _duration;
        while (_remainingTime > 0)
        {
            text(Mathf.Ceil(_remainingTime).ToString());
            amount(Mathf.InverseLerp(0, _duration, _remainingTime));
            _remainingTime -= Time.deltaTime;
            yield return null;
        }
        onTimerEnd?.Invoke();
    }
}
