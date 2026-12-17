using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;
using Utils;

public class BoardCounter : MonoBehaviour
{
    private readonly int WRITE_PROGRESS_HASH = Shader.PropertyToID("_WriteProgress");

    private RectMask2D rectMask;
    private Sequence writingSequence;
    private Material[] materials;
    [SerializeField] private Image[] countImage;

    [Header("Effect info")] 
    [SerializeField] private float writingDuration;
    [SerializeField] private AnimationCurve writingCurve;
    [SerializeField] private Image eraseImage;
    [SerializeField] private float eraseAlpha;
    [SerializeField] private float eraseDuration;
    [SerializeField] private float digitInterval;

    private float Width => (transform as RectTransform).sizeDelta.x;
    
    private void Awake()
    {
        rectMask = GetComponent<RectMask2D>();
        
        materials = new Material[countImage.Length];
        for (var index = 0; index < countImage.Length; index++)
        {
            var item = countImage[index];
            materials[index] = new Material(item.material);
            item.material = materials[index];
        }
    }

    public Sequence SetCount(Sprite tensSprite, Sprite onesSprite)
    {
        writingSequence?.Kill();
        writingSequence = DOTween.Sequence();
        writingSequence.SetLink(gameObject);

        writingSequence.Append(countImage[0].DOFade(eraseAlpha,eraseDuration));
        writingSequence.Join(countImage[1].DOFade(eraseAlpha,eraseDuration));
        writingSequence.JoinCallback(()=>eraseImage.color = eraseImage.color.CreateAlpha1Color());
        writingSequence.JoinCallback(()=>eraseImage.fillOrigin = 0);
        writingSequence.Join(eraseImage.DOFillAmount(1,eraseDuration));
        writingSequence.AppendInterval(0.25f);
        writingSequence.AppendCallback(()=>eraseImage.fillOrigin = 1);
        writingSequence.Append(eraseImage.DOFillAmount(0,eraseDuration));
        writingSequence.Join(eraseImage.DOFade(0,eraseDuration/2));
        writingSequence.Join(DOVirtual.Float(0, Width, eraseDuration, x =>
        {
            Vector4 padding = rectMask.padding;
            padding.x = x;
            rectMask.padding = padding;
        }));
        writingSequence.AppendInterval(0.25f);
        writingSequence.AppendCallback(() =>
        {
            foreach (var item in countImage)
            {
                item.gameObject.SetActive(false);
                item.color = item.color.CreateAlpha1Color();
            }

            eraseImage.fillAmount = 0;
            rectMask.padding = Vector4.zero;
        });

        AppendWriting(0, tensSprite);
        AppendWriting(1, onesSprite);

        return writingSequence;
    }

    private void AppendWriting(int index, Sprite sprite)
    {
        if(sprite == null)
        {
            return;
        }

        writingSequence.AppendCallback(() =>
        {
            countImage[index].sprite = sprite;
            materials[index].SetFloat(WRITE_PROGRESS_HASH, 0);
            countImage[index].gameObject.SetActive(true);
        });

        writingSequence.Append(DOVirtual.Float(0,1,writingDuration, x =>
        {
            materials[index].SetFloat(WRITE_PROGRESS_HASH,x);
        }).SetEase(writingCurve));
        writingSequence.AppendInterval(digitInterval);
    }
}