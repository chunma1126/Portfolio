using Random = UnityEngine.Random;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Lamp : MonoBehaviour
{
    private const string EMISSION_ID = "_EMISSION";

    private Material lampMaterial;
    private float[] originLightIntensityList;
    
    [SerializeField] private Light[] lightList;
    [SerializeField] private Vector2 idleDurationRange = new Vector2(2f, 5f);
    [SerializeField] private Vector2 flickerDurationRange = new Vector2(0.5f, 2f);
    [SerializeField] private Vector2 flickerIntervalRange = new Vector2(0.03f, 0.1f);
    [SerializeField] private float minIntensityOffset = 0.2f; 
    [SerializeField] private MeshRenderer meshRenderer;
    
    private void Awake()
    {
        lampMaterial = meshRenderer.material;
        
        originLightIntensityList = new float[lightList.Length];
        for (var index = 0; index < lightList.Length; index++)
            originLightIntensityList[index] = lightList[index].intensity;
    }

    private void Start()
    {
        FlickerAsync().Forget();
    }

    private async UniTaskVoid FlickerAsync()
    {
        while (true)
        {
            for (var index = 0; index < lightList.Length; index++)
                lightList[index].intensity = originLightIntensityList[index];
            
            lampMaterial.EnableKeyword(EMISSION_ID);
            await UniTask.WaitForSeconds(Random.Range(idleDurationRange.x, idleDurationRange.y), cancellationToken: destroyCancellationToken);
            
            float flickerDuration = Random.Range(flickerDurationRange.x, flickerDurationRange.y);
            float elapsed = 0f;
            while (elapsed < flickerDuration)
            {
                for (var index = 0; index < lightList.Length; index++)
                    lightList[index].intensity = Random.Range(originLightIntensityList[index] - minIntensityOffset, originLightIntensityList[index]);
                
                if (lampMaterial.IsKeywordEnabled(EMISSION_ID))
                    lampMaterial.DisableKeyword(EMISSION_ID);
                else
                    lampMaterial.EnableKeyword(EMISSION_ID);
                
                float interval = Random.Range(flickerIntervalRange.x, flickerIntervalRange.y);
                await UniTask.WaitForSeconds(interval, cancellationToken: destroyCancellationToken);
                elapsed += interval;
            }
        }
    }
}
