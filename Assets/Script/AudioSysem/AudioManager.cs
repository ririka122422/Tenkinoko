using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("References")]
    public AudioPool_SO AudioPool_SO;
    public AudioSource BGM;
    public AudioSource SFX;
    public AudioSource EnvironmentSound; // 獨立的環境音源

    [Header("Mixer Settings")]
    public AudioMixer MainMixer;

    // 定義 Mixer 裡的參數名稱 (要跟 Unity 裡 Expose 的名稱一樣)
    private string bgmVolumeParam = "Bgm_Volume";
    private string sfxVolumeParam = "Sfx_Volume";
    private string envVolumeParam = "Env_Volume";

    [Header("Settings")]
    [SerializeField] private float defaultFadeDuration = 1.0f;

    private BGM_SO currentBgmSO;
    private string lastBgmName;
    private Coroutine bgmSwitchCoroutine;
    private Coroutine envSwitchCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (EnvironmentSound != null) EnvironmentSound.loop = true;
    }

    // ==========================================
    // 1. 音量控制區 (Settings)
    // ==========================================

    /// <summary>
    /// 設定 BGM 總音量 (0~1)
    /// </summary>
    public void SetBgmVolume(float volume)
    {
        SetMixerVolume(bgmVolumeParam, volume);
    }

    /// <summary>
    /// 設定 SFX 總音量 (0~1)
    /// </summary>
    public void SetSfxVolume(float volume)
    {
        SetMixerVolume(sfxVolumeParam, volume);
    }

    /// <summary>
    /// 設定環境音總音量 (0~1)
    /// </summary>
    public void SetEnvVolume(float volume)
    {
        SetMixerVolume(envVolumeParam, volume);
    }

    // 輔助方法：將 0~1 轉為分貝 (dB)
    private void SetMixerVolume(string paramName, float volume)
    {
        // 限制最小音量以免 Log(0) 報錯，-80dB 幾乎是靜音
        float db = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20;
        if (volume <= 0.001f) db = -80f; // 如果拉到 0 直接靜音

        MainMixer.SetFloat(paramName, db);
    }

    // ==========================================
    // 2. BGM 系統
    // ==========================================

    public void SwichBgm(string BgmName, bool restartBgm, float fadeDuration = -1)
    {
        float duration = fadeDuration >= 0 ? fadeDuration : defaultFadeDuration;
        string targetName = (BgmName == "Previous") ? lastBgmName : BgmName;
        BGM_SO targetSO = AudioPool_SO.GetBgm(targetName);

        if (targetSO == null) return;
        if (currentBgmSO == targetSO && !restartBgm && BGM.isPlaying) return;

        if (currentBgmSO != null && BgmName != "Previous")
        {
            lastBgmName = currentBgmSO.BgmDisplayName;
            if (BGM.clip != null) currentBgmSO.startTime = BGM.time;
        }

        currentBgmSO = targetSO;

        if (bgmSwitchCoroutine != null) StopCoroutine(bgmSwitchCoroutine);
        bgmSwitchCoroutine = StartCoroutine(SwitchBgmCoroutine(targetSO, restartBgm, duration));
    }

    /// <summary>
    /// 暫停 BGM
    /// </summary>
    public void PauseBGM(float fadeDuration = 0f)
    {
        if (bgmSwitchCoroutine != null) StopCoroutine(bgmSwitchCoroutine);
        bgmSwitchCoroutine = StartCoroutine(FadeAndPauseCoroutine(BGM, fadeDuration));
    }

    /// <summary>
    /// 繼續播放 BGM
    /// </summary>
    public void ResumeBGM(float fadeDuration = 0f)
    {
        if (bgmSwitchCoroutine != null) StopCoroutine(bgmSwitchCoroutine);
        bgmSwitchCoroutine = StartCoroutine(FadeAndResumeCoroutine(BGM, fadeDuration));
    }

    IEnumerator SwitchBgmCoroutine(BGM_SO targetSO, bool restart, float duration)
    {
        float halfDuration = duration * 0.5f;

        // 淡出
        if (BGM.isPlaying)
        {
            float startVol = BGM.volume;
            for (float t = 0; t < halfDuration; t += Time.deltaTime)
            {
                BGM.volume = Mathf.Lerp(startVol, 0f, t / halfDuration);
                yield return null;
            }
            BGM.Stop();
            BGM.volume = 0f;
        }

        // 換歌
        BGM.clip = targetSO.AudioClip;

        if (BGM.clip != null)
        {
            BGM.time = restart ? 0f : targetSO.startTime;
            BGM.Play();

            // 淡入
            for (float t = 0; t < halfDuration; t += Time.deltaTime)
            {
                BGM.volume = Mathf.Lerp(0f, 1f, t / halfDuration);
                yield return null;
            }
            BGM.volume = 1f;
        }

        bgmSwitchCoroutine = null;
    }

    // ==========================================
    // 3. SFX 系統 (字串查找)
    // ==========================================

    public void PlaySFX(string sfxName, float volumeScale = 1f, bool pitchVariation = false)
    {
        AudioClip clip = AudioPool_SO.GetAudioClip(sfxName);
        if (clip != null)
        {
            PlaySFX(clip, volumeScale, pitchVariation);
        }
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f, bool pitchVariation = false)
    {
        if (SFX == null || clip == null) return;

        SFX.pitch = pitchVariation ? Random.Range(0.9f, 1.1f) : 1.0f;
        SFX.PlayOneShot(clip, volumeScale);
    }

    // 快捷鍵
    public void PlaySfx_Click() => PlaySFX(AudioPool_SO.Sfx_Click);

    // ==========================================
    // 4. 環境音系統 (Environment)
    // ==========================================

    public void SwitchEnvironment(string envName, float fadeDuration = 1.0f)
    {
        AudioClip targetClip = AudioPool_SO.GetAudioClip(envName);

        if (EnvironmentSound.clip == targetClip && EnvironmentSound.isPlaying) return;

        if (envSwitchCoroutine != null) StopCoroutine(envSwitchCoroutine);
        envSwitchCoroutine = StartCoroutine(SwitchEnvCoroutine(targetClip, fadeDuration));
    }

    /// <summary>
    /// 暫停環境音
    /// </summary>
    public void PauseEnvironment(float fadeDuration = 0f)
    {
        if (envSwitchCoroutine != null) StopCoroutine(envSwitchCoroutine);
        envSwitchCoroutine = StartCoroutine(FadeAndPauseCoroutine(EnvironmentSound, fadeDuration));
    }

    /// <summary>
    /// 繼續播放環境音
    /// </summary>
    public void ResumeEnvironment(float fadeDuration = 0f)
    {
        if (envSwitchCoroutine != null) StopCoroutine(envSwitchCoroutine);
        envSwitchCoroutine = StartCoroutine(FadeAndResumeCoroutine(EnvironmentSound, fadeDuration));
    }

    IEnumerator SwitchEnvCoroutine(AudioClip targetClip, float duration)
    {
        float halfDuration = duration * 0.5f;
        float startVol = EnvironmentSound.volume;

        // 1. 淡出
        if (EnvironmentSound.isPlaying)
        {
            for (float t = 0; t < halfDuration; t += Time.deltaTime)
            {
                EnvironmentSound.volume = Mathf.Lerp(startVol, 0f, t / halfDuration);
                yield return null;
            }
            EnvironmentSound.volume = 0f;
            EnvironmentSound.Stop();
        }

        // 2. 換 Clip
        EnvironmentSound.clip = targetClip;

        // 3. 淡入
        if (targetClip != null)
        {
            EnvironmentSound.Play();
            for (float t = 0; t < halfDuration; t += Time.deltaTime)
            {
                EnvironmentSound.volume = Mathf.Lerp(0f, 1f, t / halfDuration);
                yield return null;
            }
            EnvironmentSound.volume = 1f;
        }

        envSwitchCoroutine = null;
    }

    // ==========================================
    // 5. 共用淡入淡出 Coroutine (暫停與繼續用)
    // ==========================================

    private IEnumerator FadeAndPauseCoroutine(AudioSource source, float duration)
    {
        if (duration > 0f && source.isPlaying)
        {
            float startVol = source.volume;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                source.volume = Mathf.Lerp(startVol, 0f, t / duration);
                yield return null;
            }
        }

        source.volume = 0f;
        source.Pause(); // 使用 Pause 而不是 Stop，保留播放時間點
    }

    private IEnumerator FadeAndResumeCoroutine(AudioSource source, float duration)
    {
        source.UnPause(); // 繼續播放

        if (duration > 0f)
        {
            source.volume = 0f;
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                source.volume = Mathf.Lerp(0f, 1f, t / duration);
                yield return null;
            }
        }

        source.volume = 1f; // 這裡和你的切換邏輯一樣，恢復到 AudioSource 滿音量
    }
}