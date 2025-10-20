using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private UIDropZone currentHoveredZone;


    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform centerPosition; // Where to return if not dropped
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private Vector2 originalPosition;

    public ItemPickUp itemPicked;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        originalPosition = centerPosition.position;
        rectTransform.position = originalPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;

        UIDropZone bestZone = null;
        UIDropZone[] zones = FindObjectsOfType<UIDropZone>();
        foreach (var zone in zones)
        {
            bool isInside = RectTransformUtility.RectangleContainsScreenPoint(
                zone.GetComponent<RectTransform>(), Input.mousePosition, canvas.worldCamera
            );

            zone.SetHover(isInside);

            if (isInside)
                bestZone = zone;
        }

        currentHoveredZone = bestZone;
    }


    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (currentHoveredZone != null)
        {
            currentHoveredZone.OnItemDropped(this, itemPicked);
            //Destroy(gameObject); // or disable
            originalPosition = centerPosition.position;
            rectTransform.position = originalPosition;
            return;
        }

        StopAllCoroutines();
        StartCoroutine(SnapBackToCenter());
    }


    // Optional: pass item info, like what kind of object this is
    public string objectID;

    private IEnumerator SnapBackToCenter()
    {
        float duration = 0.3f;
        float overshootAmount = 20f; // Pixels to overshoot
        float elapsed = 0f;

        Vector2 startPos = rectTransform.position;
        Vector2 overshootPos = originalPosition + (originalPosition - startPos).normalized * overshootAmount;

        // First phase: overshoot
        while (elapsed < duration * 0.6f)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / (duration * 0.6f);
            rectTransform.position = Vector2.Lerp(startPos, overshootPos, EaseOutCubic(t));
            yield return null;
        }

        // Second phase: settle back
        elapsed = 0f;
        Vector2 settleStart = rectTransform.position;
        while (elapsed < duration * 0.4f)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / (duration * 0.4f);
            rectTransform.position = Vector2.Lerp(settleStart, originalPosition, EaseOutCubic(t));
            yield return null;
        }

        rectTransform.position = originalPosition;
    }

    private float EaseOutCubic(float t)
    {
        return 1f - Mathf.Pow(1f - t, 3f);
    }

}
