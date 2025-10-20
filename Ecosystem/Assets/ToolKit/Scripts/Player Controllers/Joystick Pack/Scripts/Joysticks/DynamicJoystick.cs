using System.Collections;
using System.Collections.Generic;
using System.Security.Claims;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DynamicJoystick : Joystick
{
    public float MoveThreshold { get { return moveThreshold; } set { moveThreshold = Mathf.Abs(value); } }

    [SerializeField] private float moveThreshold = 1;

    private Vector2 originalLocation;

    private JoystickManager joystickManager;
    public bool held;

    Animator c_anim;

    Image chargeOutline;
    Image chargeBG;

    public void UpdateVisuals(Sprite front, Sprite background)
    {
        handleVisual = front;
        handleVisualOutline = background;
        transform.Find("Background").transform.Find("Handle").Find("HandleBG").GetComponent<Image>().sprite = handleVisualOutline;
        transform.Find("Background").transform.Find("Handle").Find("HandleFront").GetComponent<Image>().sprite = handleVisual;
    }

    protected override void Start()
    {
        chargeOutline = transform.Find("Background").transform.Find("Charge").GetComponent<Image>();
        chargeBG = transform.Find("Background").transform.Find("ChargeBG").GetComponent<Image>();
        c_anim = GetComponent<Animator>();
        joystickManager = FindAnyObjectByType<JoystickManager>();
        originalLocation = background.anchoredPosition;
        MoveThreshold = moveThreshold;
        base.Start();
    }

    public void UpdateCharge(float amount)
    {
        chargeBG.fillAmount = amount;
        chargeOutline.fillAmount = amount;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        c_anim.SetBool("held",true);
        held = true;
        background.anchoredPosition = ScreenPointToAnchoredPosition(eventData.position);
        background.gameObject.SetActive(true);
        base.OnPointerDown(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        c_anim.SetBool("held", false);
        held = false;
        background.anchoredPosition = originalLocation;
        base.OnPointerUp(eventData);
    }

    protected override void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam)
    {
        if (magnitude > moveThreshold)
        {
            Vector2 difference = normalised * (magnitude - moveThreshold) * radius;
            background.anchoredPosition += difference;
        }
        base.HandleInput(magnitude, normalised, radius, cam);
    }
}