using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageText : MonoBehaviour
{
    public Text damageText;

    public void SetText(float damage, bool isCrit)
    {
        if (damageText == null)
            damageText = GetComponentInChildren<Text>();

        damageText.text = isCrit ? $"<color=yellow>{damage}!</color>" : $"{damage}";
        StartCoroutine(FadeAndDestroy());
    }

    IEnumerator FadeAndDestroy()
    {
        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg == null)
            cg = gameObject.AddComponent<CanvasGroup>();

        float duration = 1f;
        float t = 0f;

        Vector3 startPos = transform.localPosition;
        Vector3 endPos = startPos + Vector3.up * 50f;

        while (t < duration)
        {
            t += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(startPos, endPos, t / duration);
            cg.alpha = Mathf.Lerp(1f, 0f, t / duration);
            yield return null;
        }

        Destroy(gameObject);
    }
}
