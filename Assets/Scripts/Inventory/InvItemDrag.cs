using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InvItemDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler , IPointerDownHandler
{
    private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    public Transform originalParent { get; private set; }
    private ScrollRect parentScrollRect;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        canvas = GetComponentInParent<Canvas>();
        parentScrollRect = GetComponentInParent<ScrollRect>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
        originalParent = transform.parent;
        transform.SetParent(canvas.transform);
        if (parentScrollRect != null)
        {
            parentScrollRect.enabled = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
        if (parentScrollRect != null)
        {
            parentScrollRect.enabled = true;
        }
        ResetPosition();

        if (transform.parent == canvas.transform)
        {
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = Vector2.zero;
        }

        var objectList = eventData.hovered;
        foreach (GameObject obj in objectList)
        {
            Debug.Log(obj.name);
        }

        if (objectList.Count == 0)
        {
            Slot originalSlot = originalParent != null ? originalParent.GetComponent<Slot>() : null;
            if (originalSlot != null)
            {
                originalSlot.ClearSlotData();
                if (Hotbar.Instance != null && Hotbar.Instance.IsSlotSelected(originalSlot))
                {
                    Hotbar.Instance.RefreshSelectedSlot();
                }
            }
            GetComponent<ItemController>().DropItem();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Check if the right mouse button was pressed
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log("Right mouse button clicked on: " + gameObject.name);

             ItemController ic =  GetComponent<ItemController>();
            // Your custom right-click logic goes here
            if (ic != null)
            {
                if (ic.item != null)
                {
                    Debug.Log("Consume item: " + ic.item.itemName);
                    //send Consume to ItemController 
                    ic.Consume();
                }
            }
        }
    }

    private void ResetPosition()
    {
        rectTransform.localPosition = Vector3.zero;
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
    }
}
