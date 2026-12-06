using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class HoverButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float hoverTime = 0.6f;     // seconds the cursor must stay on the button
    public Image fillImage;            // optional: an Image set to Filled type, for a progress ring/bar
    public UnityEvent onActivate;

    private Coroutine routine;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(HoverRoutine());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        if (fillImage != null) fillImage.fillAmount = 0f;
    }

    private IEnumerator HoverRoutine()
    {
        float t = 0f;
        while (t < hoverTime)
        {
            t += Time.unscaledDeltaTime;   // works even if Time.timeScale = 0
            if (fillImage != null) fillImage.fillAmount = t / hoverTime;
            yield return null;
        }

        onActivate.Invoke();
    }
}
