using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    [Header("Clips")]
    public AudioClip flap;
    public AudioClip score;
    public AudioClip hit;
    public AudioClip click;

    [Range(0f, 1f)] public float masterVolume = 0.7f;

    AudioSource src;

    void Start()
    {
        if (flap == null)  Debug.LogError("AudioManager: flap 未赋值", this);
        if (score == null) Debug.LogError("AudioManager: score 未赋值", this);
        if (hit == null)   Debug.LogError("AudioManager: hit 未赋值", this);
        if (click == null) Debug.LogError("AudioManager: click 未赋值", this);
    }

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;

        src = GetComponent<AudioSource>();
        if (src == null) src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.volume = masterVolume;
    }

    public void Play(AudioClip clip, float vol = 1f)
    {
        if (clip == null || src == null) return;
        src.PlayOneShot(clip, vol * masterVolume);
    }

    public void Flap()  => Play(flap, 0.8f);
    public void Score() => Play(score, 0.9f);
    public void Hit()   => Play(hit, 1f);
    public void Click() => Play(click, 0.6f);
}