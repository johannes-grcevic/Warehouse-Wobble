using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : Singleton<AudioManager>
{
    private AudioSource audioSource;

    protected override void Awake()
    {
        base.Awake();

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }
    
    public IEnumerator PlayOneShotDelayed(AudioClip clip, float delay, float volume = 1f)
    {
        yield return new WaitForSeconds(delay);

        audioSource.PlayOneShot(clip, volume);
    }

    public AudioSource GetSource() => audioSource;
}
