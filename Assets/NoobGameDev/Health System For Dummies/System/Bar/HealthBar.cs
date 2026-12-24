using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(FollowCameraRotation))]
public class HealthBar : MonoBehaviour
{
    [SerializeField] bool isBillboarded = true;
    [SerializeField] bool shouldShowHealthNumbers = true;

    float finalValue;

    [SerializeField] Image image;
    Text text;
    FollowCameraRotation followCameraRotation;

    private void Awake()
    {
       // image = GetComponentInChildren<Image>();
        text = GetComponentInChildren<Text>();
        followCameraRotation = GetComponent<FollowCameraRotation>();
    }

    void Update()
    {
        text.enabled = shouldShowHealthNumbers;

        //followCameraRotation.enabled = isBillboarded;
    }

    public void ChangeFillAmount(float curHealth, float maxHealth)
    {
        finalValue = curHealth/maxHealth;
        image.fillAmount = finalValue;
        text.text = (int)curHealth + "/" + (int)maxHealth;
    }
}