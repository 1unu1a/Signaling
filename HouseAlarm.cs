using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HouseAlarm : MonoBehaviour
{
    [Header("Alarm Settings")]
    [SerializeField] private float volumeChangeSpeed = 1f;
    [SerializeField] private float maxVolume = 1f;

    [Header("Components")]
    [SerializeField] private AudioSource alarmAudio;
    [SerializeField] private HouseTrigger houseTrigger;

    private bool _isIntruderInside;

    private void Awake()
    {
        if (alarmAudio == null)
            alarmAudio = GetComponent<AudioSource>();

        alarmAudio.loop = true;
        alarmAudio.volume = 0f;
        alarmAudio.Play();

        if (houseTrigger != null)
        {
            houseTrigger.OnThiefEntered += ActivateAlarm;
            houseTrigger.OnThiefExited += DeactivateAlarm;
        }
    }

    private void OnDestroy()
    {
        if (houseTrigger != null)
        {
            houseTrigger.OnThiefEntered -= ActivateAlarm;
            houseTrigger.OnThiefExited -= DeactivateAlarm;
        }
    }

    private void Update()
    {
        float targetVolume = _isIntruderInside ? maxVolume : 0f;

        alarmAudio.volume = Mathf.MoveTowards(
            alarmAudio.volume,
            targetVolume,
            volumeChangeSpeed * Time.deltaTime
        );
    }

    private void ActivateAlarm() => _isIntruderInside = true;
    private void DeactivateAlarm() => _isIntruderInside = false;
}