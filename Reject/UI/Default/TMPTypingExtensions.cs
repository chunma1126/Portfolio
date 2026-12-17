using DG.Tweening;
using UnityEngine;
using TMPro;

public static class TMPTypingExtensions
{
    public static Tween DOTyping(this TMP_Text text, float charInterval, int fromCount = 0, int toCount = -1)
    {
        text.ForceMeshUpdate();

        if (toCount < 0)
            toCount = text.textInfo.characterCount;

        text.maxVisibleCharacters = fromCount;

        float duration = (toCount - fromCount) * charInterval;
        return DOVirtual.Int(fromCount, toCount, duration, count => text.maxVisibleCharacters = count)
            .SetEase(Ease.Linear)
            .SetLink(text.gameObject);
    }

    public static Tween DOBackspace(this TMP_Text text, float charInterval, float maxDuration)
    {
        text.ForceMeshUpdate();

        int totalChars = text.textInfo.characterCount;
        float duration = Mathf.Min(totalChars * charInterval, maxDuration);
        return DOVirtual.Int(totalChars, 0, duration, count => text.maxVisibleCharacters = count)
            .SetEase(Ease.Linear)
            .SetLink(text.gameObject);
    }
}
