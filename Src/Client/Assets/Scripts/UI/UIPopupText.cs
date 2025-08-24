using UnityEngine;
using TMPro;

public class UIPopupText : MonoBehaviour
{
    public TextMeshProUGUI normalDamageText;
    public TextMeshProUGUI critDamageText;
    public TextMeshProUGUI healText;
    public float floatTime = 0.5f;

    internal void InitPopup(PopupType type, float number, bool isCrit)
    {
        string text = number.ToString("0");
        normalDamageText.text = text;
        critDamageText.text = text;
        healText.text = text;

        normalDamageText.enabled = !isCrit && number < 0;
        critDamageText.enabled = isCrit && number < 0;
        healText.enabled = number > 0;

        float time = Random.Range(0f, 0.5f) + floatTime;

        float height = Random.Range(0.5f, 1f);
        float disperse = Random.Range(-0.5f, 0.5f);
        disperse += Mathf.Sign(disperse) * 0.3f;

        LeanTween.moveX(gameObject, transform.position.x + disperse, time);
        LeanTween.moveZ(gameObject, transform.position.z + disperse, time);
        LeanTween.moveY(gameObject, transform.position.y + height, time).setEaseOutBack().setDestroyOnComplete(true);
    }
}
