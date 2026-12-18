using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Quản lý âm thanh toàn cục (DontDestroyOnLoad):
/// - Phát nhạc nền (BGM) xuyên suốt các màn chơi.
/// - Phát hiệu ứng âm thanh (SFX) qua PlayOneShot.
/// - Phím M: Tắt/Bật âm thanh (lưu trạng thái vào PlayerPrefs).
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Background Music")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField, Range(0f, 1f)] private float bgmVolume = 0.32f;

    [Header("Sound Effects (SFX)")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip bananaClip;
    [SerializeField] private AudioClip cryClip;
    [SerializeField] private AudioClip shieldClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip switchClip;
    [SerializeField] private AudioClip victoryClip;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.85f;

    private const string MuteKey = "BananaCat_AudioMuted";
    private AudioSource bgmSource;
    private AudioSource sfxSource;
    public bool IsMuted { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        if (transform.parent == null) DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = bgmVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;

        IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
        ApplyMuteState();

        if (bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.Play();
        }
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.mKey.wasPressedThisFrame)
        {
            ToggleMute();
        }
    }

    public void ToggleMute()
    {
        IsMuted = !IsMuted;
        PlayerPrefs.SetInt(MuteKey, IsMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMuteState();
    }

    private void ApplyMuteState()
    {
        if (bgmSource != null) bgmSource.mute = IsMuted;
        if (sfxSource != null) sfxSource.mute = IsMuted;
    }

    private void PlaySfx(AudioClip clip, float pitch = 1f)
    {
        if (clip == null || sfxSource == null || IsMuted) return;
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public static void PlayJump(bool isDoubleJump = false) => Instance?.PlaySfx(Instance.jumpClip, isDoubleJump ? 1.2f : 1.0f);
    public static void PlayBanana() => Instance?.PlaySfx(Instance.bananaClip, 1.05f);
    public static void PlayCry() => Instance?.PlaySfx(Instance.cryClip, 0.9f);
    public static void PlayShield() => Instance?.PlaySfx(Instance.shieldClip, 1.15f);
    public static void PlayHurt() => Instance?.PlaySfx(Instance.hurtClip, 1.0f);
    public static void PlayEnemyDefeat() => Instance?.PlaySfx(Instance.explosionClip, 1.05f);
    public static void PlaySwitch() => Instance?.PlaySfx(Instance.switchClip, 1.1f);
    public static void PlayVictory() => Instance?.PlaySfx(Instance.victoryClip, 1.0f);
}
