using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LaserSwitch : MonoBehaviour
{
    [SerializeField] private GameObject[] targetLasers;
    [SerializeField] private Color activeLaserColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private Color disabledLaserColor = new Color(0.28f, 1f, 0.58f, 1f);

    private SpriteRenderer sr;
    private Light2D indicatorLight;
    private bool isDisabled;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        indicatorLight = GetComponentInChildren<Light2D>();
        ApplyVisual(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDisabled) return;
        if (other.GetComponent<PlayerSkillsAndHealth>() == null && other.GetComponent<PlayerController>() == null) return;

        isDisabled = true;
        AudioManager.PlaySwitch();
        if (targetLasers != null)
        {
            foreach (var obj in targetLasers)
            {
                if (obj != null) obj.SetActive(false);
            }
        }
        ApplyVisual(true);
    }

    private void ApplyVisual(bool off)
    {
        Color c = off ? disabledLaserColor : activeLaserColor;
        if (sr != null) sr.color = c;
        if (indicatorLight != null) indicatorLight.color = c;
    }
}
