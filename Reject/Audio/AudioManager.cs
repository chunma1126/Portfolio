using System.Collections.Generic;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using UnityEngine.Audio;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private const string BGM_VOLUME_NAME = "BGM_Volume";
    private const string SFX_VOLUME_NAME = "SFX_Volume";
    private const string AUDIO_SO_PATH = "Assets/06Audio/";
    private const string SFX_GROUP_NAME = "SFX";

    private Dictionary<AudioMixerGroup, AudioSource> audioSourcesMap;
    private Dictionary<AudioClipSO, AudioSource> loopSourcesMap;

    [SerializeField] private AudioMixerGroup[] mixerGroups;

    protected void Awake()
    {
        audioSourcesMap = new Dictionary<AudioMixerGroup, AudioSource>(mixerGroups.Length);
        loopSourcesMap = new Dictionary<AudioClipSO, AudioSource>();

        for (int i = 0; i < mixerGroups.Length; i++)
            audioSourcesMap.Add(mixerGroups[i], CreateSource(mixerGroups[i].name, mixerGroups[i]));

#if UNITY_EDITOR
        CreateAudioClipSO().Forget();
#endif
    }

    private void Start()
    {
        ApplySavedVolume(BGM_VOLUME_NAME, SettingDataKey.BGM_VOLUME_KEY);
        ApplySavedVolume(SFX_VOLUME_NAME, SettingDataKey.SFX_VOLUME_KEY);
    }

    private void ApplySavedVolume(string volumeName, string key)
    {
        if (PlayerPrefs.HasKey(key) == false)
            return;

        int dB = SoundSlider.StepToDecibel(PlayerPrefs.GetFloat(key), SoundSlider.MAX_STEP);
        mixerGroups[0].audioMixer.SetFloat(volumeName, dB);
    }

    private AudioSource CreateSource(string sourceName, AudioMixerGroup mixerGroup)
    {
        GameObject newSourceObj = new GameObject();
        newSourceObj.name = sourceName;
        newSourceObj.transform.SetParent(transform);

        var newSource = newSourceObj.AddComponent<AudioSource>();
        newSource.playOnAwake = false;
        newSource.loop = false;
        newSource.outputAudioMixerGroup = mixerGroup;

        return newSource;
    }

    private void PlayLoopSound(AudioClipSO clipSo)
    {
        if (loopSourcesMap.TryGetValue(clipSo, out AudioSource loopSource) == false)
        {
            loopSource = CreateSource(clipSo.name, clipSo.audioMixerGroup);
            loopSource.loop = true;
            loopSource.resource = clipSo.audioClip;
            loopSourcesMap.Add(clipSo, loopSource);
        }

        if (loopSource.isPlaying)
            return;

        loopSource.volume = clipSo.volume;
        loopSource.Play();
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Data/Create AudioClip SO")]
    private static void CreateAudioClipSOMenu()
    {
        if (Application.isPlaying == false)
        {
            Debug.LogWarning("[AudioManager] 플레이 모드에서만 실행 가능");
            return;
        }

        FindAnyObjectByType<AudioManager>().CreateAudioClipSO().Forget();
    }

    private async UniTaskVoid CreateAudioClipSO()
    {
        IReadOnlyDictionary<string, AudioClip> clips = await DataManager.GetSoundData();

        AudioMixerGroup sfxGroup = null;
        foreach (var item in mixerGroups)
        {
            if (item.name == SFX_GROUP_NAME)
            {
                sfxGroup = item;
            }
        }

        foreach (var pair in clips)
        {
            string mixerGroupName = pair.Key.Split('_')[0];
            AudioMixerGroup mixerGroup = null;
            foreach (var item in mixerGroups)
            {
                if (item.name == mixerGroupName)
                {
                    mixerGroup = item;
                }
            }

            if (mixerGroup == null)
            {
                mixerGroup = sfxGroup;
            }
                        
            string folder = ZString.Concat(AUDIO_SO_PATH, mixerGroup.name);

            if (UnityEditor.AssetDatabase.IsValidFolder(folder) == false)
                UnityEditor.AssetDatabase.CreateFolder(AUDIO_SO_PATH.TrimEnd('/'), mixerGroup.name);

            string path = ZString.Concat(folder, "/", pair.Key, ".asset");

            if (pair.Value == null)
                continue;

            AudioClipSO existing = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClipSO>(path);

            if (existing != null)
            {
                existing.audioClip = pair.Value;
                UnityEditor.EditorUtility.SetDirty(existing);
                continue;
            }

            AudioClipSO newClipSO = ScriptableObject.CreateInstance<AudioClipSO>();
            newClipSO.audioClip = pair.Value;
            newClipSO.audioMixerGroup = mixerGroup;
            newClipSO.volume = 1f;
            UnityEditor.AssetDatabase.CreateAsset(newClipSO, path);
        }

        UnityEditor.AssetDatabase.SaveAssets();
    }
#endif

    public void PlayBGM(AudioClipSO clipSo)
    {
        if (audioSourcesMap.TryGetValue(clipSo.audioMixerGroup,out AudioSource audioSource))
        {
            audioSource.Stop();
            audioSource.loop = true;
            audioSource.resource = clipSo.audioClip;
            audioSource.volume = clipSo.volume;
            
            audioSource.Play();
        }
        else
        {
            Debug.LogError("Audio Source not found");
        }
    }
    
    public void PlaySound(AudioClipSO clipSo)
    {
        if (clipSo.loop)
        {
            PlayLoopSound(clipSo);
            return;
        }

        if (audioSourcesMap.TryGetValue(clipSo.audioMixerGroup,out AudioSource audioSource))
        {
            audioSource.PlayOneShot(clipSo.audioClip,clipSo.volume);
        }
        else
        {
            Debug.LogError("Audio Source not found");
        }
    }

    public void StopSound(AudioClipSO clipSo)
    {
        if (loopSourcesMap.TryGetValue(clipSo, out AudioSource loopSource))
            loopSource.Stop();
    }
}