using UnityEngine;

/// <summary>
/// Auto-creates a simple runner lane, the player, neutrals and enemies.
/// Drop one empty GameObject in the scene, add this script, press Play.
/// </summary>
public class LevelAutoBuilder : MonoBehaviour
{
    [Header("Lane (thin & not too long)")]
    public float laneScaleX = 3f;   // lane width
    public float laneLength = 60f;
    public Color laneColorA = new Color(0.82f,0.9f,1f,1f);
    public Color laneColorB = new Color(0.72f,0.86f,1f,1f);

    [Header("Player & Camera")]
    public float startZ = -8f;
    public float forwardSpeed = 7f;
    public float horizontalSensitivity = 5.5f;
    public Color playerColor = new Color(0.2f, 0.6f, 1f, 1f);
    public Color neutralColor = new Color(0.7f,0.9f,1f,1f);

    [Header("Spawn neutrals (allies to collect)")]
    public int neutralCount = 20;
    public float neutralZFrom = 6f;
    public float neutralZTo = 52f;

    [Header("Enemies (pink stickmen)")]
    public int enemyCount = 14;
    public float enemyZFrom = 8f;
    public float enemyZTo = 54f;

    GameObject laneRoot;
    GameObject actorsRoot;

    void Start()
    {
        BuildLevel();
    }

    [ContextMenu("Rebuild Now")]
    public void BuildLevel()
    {
        Cleanup();

        // LANE
        laneRoot = new GameObject("Lane");
        laneRoot.transform.position = Vector3.zero;

        // Visual stripes every 6 units
        float z = 0;
        bool a = true;
        while (z < laneLength)
        {
            GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stripe.name = $"Stripe_{Mathf.RoundToInt(z)}";
            stripe.transform.SetParent(laneRoot.transform);
            stripe.transform.localScale = new Vector3(laneScaleX, 0.2f, Mathf.Min(6f, laneLength - z));
            stripe.transform.position = new Vector3(0, -0.1f, z + stripe.transform.localScale.z/2f);
            var rend = stripe.GetComponent<Renderer>();
            rend.material.color = a ? laneColorA : laneColorB;
            a = !a;
            z += stripe.transform.localScale.z;
        }

        // ROOT for actors
        actorsRoot = new GameObject("Actors");

        // PLAYER
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1f, startZ);
        var pr = player.GetComponent<Renderer>(); pr.material.color = playerColor;
        var rb = player.AddComponent<Rigidbody>();
        rb.isKinematic = true; rb.useGravity = false;
        player.GetComponent<CapsuleCollider>().isTrigger = false;

        // Leader & crowd
        var manager = player.AddComponent<CrowdManager>();
        manager.leader = player.transform;
        manager.spacingX = 0.9f; manager.spacingZ = 0.85f;

        var leader = player.AddComponent<CrowdLeader>();
        leader.forwardSpeed = forwardSpeed;
        leader.horizontalSensitivity = horizontalSensitivity;
        leader.lateralSmoothTime = 0.08f;
        leader.clampX = laneScaleX * 0.5f - 0.4f; // keep a small margin
        leader.crowd = manager;

        player.transform.SetParent(actorsRoot.transform);

        // CAMERA setup
        var cam = Camera.main;
        if (cam)
        {
            var follow = cam.gameObject.GetComponent<CameraFollow>();
            if (!follow) follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = player.transform;
            follow.offset = new Vector3(0, 6.5f, -10f);
            follow.smooth = 6f;
            cam.transform.position = player.transform.position + follow.offset;
        }

        // NEUTRALS
        for (int i = 0; i < neutralCount; i++)
        {
            float zx = Random.Range(-laneScaleX * 0.5f + 0.35f, laneScaleX * 0.5f - 0.35f);
            float zz = Random.Range(neutralZFrom, neutralZTo);
            GameObject n = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            n.name = $"Neutral_{i}";
            n.transform.SetParent(actorsRoot.transform);
            n.transform.position = new Vector3(zx, 1f, zz);
            var rr = n.GetComponent<Renderer>(); rr.material.color = neutralColor;
            var col = n.GetComponent<CapsuleCollider>(); col.isTrigger = true;
            var nrb = n.AddComponent<Rigidbody>(); nrb.isKinematic = true; nrb.useGravity = false;
            n.AddComponent<JoinAllyOnTouch>();
            // initially not Ally, becomes Ally on touch
        }

        // ENEMIES
        for (int i = 0; i < enemyCount; i++)
        {
            float ex = Random.Range(-laneScaleX * 0.5f + 0.35f, laneScaleX * 0.5f - 0.35f);
            float ez = Random.Range(enemyZFrom, enemyZTo);
            GameObject e = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            e.name = $"Enemy_{i}";
            e.transform.SetParent(actorsRoot.transform);
            e.transform.position = new Vector3(ex, 1f, ez);
            var er = e.GetComponent<Renderer>(); er.material.color = new Color(1f, 0.4f, 0.75f, 1f);
            var ecol = e.GetComponent<CapsuleCollider>(); ecol.isTrigger = true;
            var erb = e.AddComponent<Rigidbody>(); erb.isKinematic = true; erb.useGravity = false;
            e.tag = "Enemy";
            e.AddComponent<EnemyOne>();
        }
    }

    void Cleanup()
    {
        if (laneRoot) DestroyImmediate(laneRoot);
        if (actorsRoot) DestroyImmediate(actorsRoot);

        var oldLane = GameObject.Find("Lane");
        if (oldLane) DestroyImmediate(oldLane);
        var oldActors = GameObject.Find("Actors");
        if (oldActors) DestroyImmediate(oldActors);

        // Clean old player if exists
        var oldPlayer = GameObject.Find("Player");
        if (oldPlayer) DestroyImmediate(oldPlayer);
    }
}