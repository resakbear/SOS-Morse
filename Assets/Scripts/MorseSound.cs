
using System.Collections;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(AudioSource))]
public class MorseSound : MonoBehaviour
{
    [SerializeField] private float frequency = 750f;
    [SerializeField] private float volume = 0.4f;
    [SerializeField] private float unitDuration = 0.04f;

    [SerializeField] private TextMeshProUGUI warningText;

    private AudioSource audioSource;

    private const string MorseMessage = "... --- ... / -- --- .-. ... .";

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = volume;

        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }
    }

    public void PlaySOSMorse()
    {
        StartCoroutine(PlayMorseMessage());
    }

    private IEnumerator PlayMorseMessage()
    {
        if (warningText != null)
        {
            warningText.gameObject.SetActive(true);
        }

        foreach (char symbol in MorseMessage)
        {
            if (symbol == '.')
            {
                yield return PlayBeep(unitDuration);
                yield return new WaitForSeconds(unitDuration);
            }
            else if (symbol == '-')
            {
                yield return PlayBeep(unitDuration * 3f);
                yield return new WaitForSeconds(unitDuration);
            }
            else if (symbol == ' ')
            {
                yield return new WaitForSeconds(unitDuration * 2f);
            }
            else if (symbol == '/')
            {
                yield return new WaitForSeconds(unitDuration * 4f);
            }
        }

        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }
    }

    private IEnumerator PlayBeep(float duration)
    {
        int sampleRate = 44100;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);

        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * time) * volume;
        }

        AudioClip clip = AudioClip.Create(
            "MorseBeep",
            sampleCount,
            1,
            sampleRate,
            false
        );

        clip.SetData(samples, 0);
        audioSource.PlayOneShot(clip);

        yield return new WaitForSeconds(duration);

        Destroy(clip);
    }
}
