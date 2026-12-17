using TMPro;
using UnityEngine;

public class CountdownTimer : MonoBehaviour
{
    [SerializeField] private string timerName;
    [SerializeField] private TMP_Text timerLabel;
    [SerializeField] private float duration = 3;
    [SerializeField] private AudioClip countdownSound;
    
    private Timer countdownTimer;

    private void Awake()
    {
        countdownTimer = new Timer(timerName, timerLabel);
    }

    public void StartCountdown()
    {
        countdownTimer.Start(this, duration);
        AudioManager.Instance.GetSource().PlayOneShot(countdownSound);
    }

    public void StopCountdown()
    {
        countdownTimer.Stop();
    }

    public Timer GetTimer()
    {
        return countdownTimer;
    }
}
