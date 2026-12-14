
using UnityEngine;
using System.Collections.Generic;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    public float BPM = 120f;
    public int beatsPerBar = 4;
    public bool syncToBar = true;
    public float loopCrossfade = 0.25f;
    public float masterVolume = 1f;
    

    class MusicVoice
    {
        public AudioSource[] sources;
        public DSPMusicEnvelope[] envelopes;

        public AudioClip clip;
        public bool looping;
        public bool fadingOut;

        public double startTime;
        public double nextLoopTime;

        public double fadeOutStart;
        public double fadeOutEnd;
        public float fadeOutVolume;

        public int activeSource;
    }

    readonly List<MusicVoice> voices = new();

    double gridStart;
    bool gridInitialized;

    double SecondsPerBar => 60.0 / BPM * beatsPerBar;

    void Awake()
{
    if (Instance != null && Instance != this)
    {
        Debug.LogWarning("[MusicManager] Duplicate detected. Destroying: " + gameObject.scene.name);
        Destroy(gameObject);
        return;
    }

    Instance = this;
    DontDestroyOnLoad(gameObject);

    Debug.Log("[MusicManager] Initialized and persistent in " + gameObject.scene.name);
}

void OnDestroy()
{
    if (Instance == this)
    {
        Debug.LogError("[MusicManager] Persistent instance destroyed!");
        Instance = null;
    }
}

    double GetNextBar()
    {
        double earliest = AudioSettings.dspTime + 0.2;

        if (!gridInitialized)
        {
            gridInitialized = true;
            gridStart = earliest;
            return gridStart;
        }

        double bars = System.Math.Ceiling((earliest - gridStart) / SecondsPerBar);

        return gridStart + bars * SecondsPerBar;
    }

    public static void Play(AudioClip clip, bool looping = true, float fadeIn = 1f, float fadeOutPrevious = 1f)
    {
        if (Instance == null || clip == null) return;

        Instance.PlayTrack(clip, looping, fadeIn, fadeOutPrevious);
    }

    void PlayTrack(AudioClip clip, bool looping, float fadeIn, float fadeOutPrevious)
    {
        double start = syncToBar ? GetNextBar() : AudioSettings.dspTime + 0.2;

        foreach (MusicVoice voice in voices)
        {
            FadeOutVoice(voice, start, fadeOutPrevious);
        }

        MusicVoice voiceNew = new MusicVoice();

        voiceNew.clip = clip;
        voiceNew.looping = looping;
        voiceNew.startTime = start;
        voiceNew.activeSource = 0;

        int count = looping ? 2 : 1;

        voiceNew.sources = new AudioSource[count];
        voiceNew.envelopes = new DSPMusicEnvelope[count];

        for (int i = 0; i < count; i++)
        {
            GameObject sourceObject = new GameObject("Music Source " + i);

            sourceObject.transform.SetParent(transform);

            AudioSource source = sourceObject.AddComponent<AudioSource>();

            source.clip = clip;
            source.loop = false;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = masterVolume;

            DSPMusicEnvelope envelope = sourceObject.AddComponent<DSPMusicEnvelope>();

            voiceNew.sources[i] = source;
            voiceNew.envelopes[i] = envelope;
        }

        voiceNew.envelopes[0].FadeIn(start, start + Mathf.Max(0f, fadeIn));

        voiceNew.sources[0].PlayScheduled(start);

        if (looping)
        {
            voiceNew.nextLoopTime = start + clip.length;
        }

        voices.Add(voiceNew);
    }

    void FadeOutVoice(MusicVoice voice, double start, float duration)
    {
        if (voice.fadingOut) return;

        voice.fadingOut = true;
        voice.fadeOutStart = start;
        voice.fadeOutEnd = start + Mathf.Max(0f, duration);
        voice.fadeOutVolume = 1f;

        foreach (DSPMusicEnvelope envelope in voice.envelopes)
        {
            envelope.FadeOut(start, start + Mathf.Max(0f, duration));
        }
    }

    void ScheduleLoop(MusicVoice voice)
    {
        double fade = Mathf.Clamp(loopCrossfade, 0.01f, 1f);

        int next = 1 - voice.activeSource;

        double loopEnd = voice.nextLoopTime;
        double nextStart = loopEnd - fade;

        AudioSource previous = voice.sources[voice.activeSource];
        AudioSource upcoming = voice.sources[next];

        DSPMusicEnvelope previousEnvelope = voice.envelopes[voice.activeSource];

        DSPMusicEnvelope nextEnvelope = voice.envelopes[next];
        nextEnvelope.ResetEnvelope();

        previousEnvelope.FadeOut(nextStart, loopEnd);

        nextEnvelope.FadeIn(nextStart, loopEnd);

        upcoming.PlayScheduled(nextStart);

        previous.SetScheduledEndTime(loopEnd);

        voice.activeSource = next;

        voice.nextLoopTime += voice.clip.length - fade;
    }

    void Update()
    {
        
        double now = AudioSettings.dspTime;

        foreach (MusicVoice voice in voices)
        {
            foreach (AudioSource source in voice.sources) source.volume = masterVolume;

            if (voice.looping && !voice.fadingOut)
            {
                double leadTime = 0.5;

                if (now >= voice.nextLoopTime - loopCrossfade - leadTime)
                {
                    ScheduleLoop(voice);
                }
            }
        }

        for (int i = voices.Count - 1; i >= 0; i--)
        {
            MusicVoice voice = voices[i];

            bool finishedFade = voice.fadingOut && now >= voice.fadeOutEnd;

            bool finishedClip = !voice.looping && now >= voice.startTime && !voice.sources[0].isPlaying;

            if (finishedFade || finishedClip)
            {
                foreach (AudioSource source in voice.sources) Destroy(source.gameObject);
                voices.RemoveAt(i);
            }
        }
    }

    public static void Stop(float fadeOut = 1f)
    {
        if (Instance == null) return;

        double now = AudioSettings.dspTime;

        foreach (MusicVoice voice in Instance.voices) Instance.FadeOutVoice(voice, now, fadeOut);
    }

    public static void SetMasterVolume(float value)
    {
        if (Instance != null) Instance.masterVolume = Mathf.Clamp01(value);
    }
}
public class DSPMusicEnvelope : MonoBehaviour
{
    private int sampleRate;
    double fadeInStart;
    double fadeInEnd;

    double fadeOutStart = double.MaxValue;
    double fadeOutEnd = double.MaxValue;

    bool hasFadeIn;
    bool hasFadeOut;

    void Awake()
    {
        sampleRate = AudioSettings.outputSampleRate;
    }

    public void FadeIn(double start, double end)
    {
        fadeInStart = start;
        fadeInEnd = end;

        hasFadeIn = true;
        hasFadeOut = false;
    }

    public void FadeOut(double start, double end)
    {
        fadeOutStart = start;
        fadeOutEnd = end;

        hasFadeOut = true;
    
    
    }

    public void ResetEnvelope()
    {
        hasFadeIn = false;
        hasFadeOut = false;

        fadeInStart = 0;
        fadeInEnd = 0;

        fadeOutStart = double.MaxValue;
        fadeOutEnd = double.MaxValue;
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        double time = AudioSettings.dspTime;
        double sampleStep = 1.0 / sampleRate;

        for (int i = 0; i < data.Length; i += channels)
        {
            double sampleTime = time + (i / channels) * sampleStep;

            float gain = 1f;

            if (hasFadeIn)
            {
                if (sampleTime < fadeInStart) gain = 0f;
                else if (sampleTime < fadeInEnd)
                {
                    double duration = fadeInEnd - fadeInStart;

                    float t = duration > 0 ? Mathf.Clamp01((float)((sampleTime - fadeInStart) / duration)) : 1f;

                    gain *= Mathf.Sin(t * Mathf.PI * 0.5f);
                }
            }

            if (hasFadeOut && sampleTime >= fadeOutStart)
            {
                double duration = fadeOutEnd - fadeOutStart;

                float t = duration > 0 ? Mathf.Clamp01((float)((sampleTime - fadeOutStart) / duration)) : 1f;

                gain *= Mathf.Cos(t * Mathf.PI * 0.5f);
            }

            for (int channel = 0; channel < channels; channel++) data[i + channel] *= gain;
        }
    }
}
