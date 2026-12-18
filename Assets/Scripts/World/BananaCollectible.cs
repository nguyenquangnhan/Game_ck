using UnityEngine;
using UnityEngine.SceneManagement;

public class BananaCollectible : MonoBehaviour
{
    public static int TotalInLevel { get; private set; }
    public static int RemainingInLevel { get; private set; }
    public static int CollectedInLevel => Mathf.Max(0, TotalInLevel - RemainingInLevel);

    private static Scene trackedScene;

    [SerializeField] private float bobAmplitude = 0.14f;
    [SerializeField] private float bobSpeed = 3.2f;
    [SerializeField] private float phaseOffset = 0f;

    private Vector3 startPos;
    private bool collected;
    private bool counted;

    private void OnEnable()
    {
        if (gameObject.scene != trackedScene)
        {
            trackedScene = gameObject.scene;
            TotalInLevel = 0;
            RemainingInLevel = 0;
        }

        if (!counted)
        {
            counted = true;
            TotalInLevel++;
            RemainingInLevel++;
        }
    }

    private void OnDisable()
    {
        if (counted && gameObject.scene == trackedScene)
        {
            counted = false;
            RemainingInLevel = Mathf.Max(0, RemainingInLevel - 1);
        }
    }

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        if (collected) return;
        float yOffset = Mathf.Sin(Time.time * bobSpeed + phaseOffset) * bobAmplitude;
        transform.position = new Vector3(startPos.x, startPos.y + yOffset, startPos.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (other.GetComponent<PlayerController>() == null && !other.CompareTag("Player")) return;

        collected = true;
        AudioManager.PlayBanana();
        GameManager.Instance?.AddScore(10);
        var skills = other.GetComponent<PlayerSkillsAndHealth>();
        if (skills != null) skills.RefillTears(15f);
        SpawnCollectBurst();
        Destroy(gameObject);
    }

    private void SpawnCollectBurst()
    {
        var burstObj = new GameObject("BananaBurst");
        burstObj.transform.position = transform.position;
        var ps = burstObj.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.playOnAwake = false;
        main.duration = 0.4f;
        main.loop = false;
        main.startLifetime = 0.45f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.8f, 3.8f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.22f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.92f, 0.25f), new Color(1f, 0.68f, 0.1f));
        main.gravityModifier = 0.4f;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 14) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.2f;

        var renderer = burstObj.GetComponent<ParticleSystemRenderer>();
        renderer.sortingLayerName = "Player";
        renderer.sortingOrder = 10;
        var mat = new Material(Shader.Find("Sprites/Default"));
        renderer.material = mat;

        ps.Play();
    }
}
