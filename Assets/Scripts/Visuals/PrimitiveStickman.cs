using UnityEngine;

/// Строит простого стикмэна из примитивов с правильными шарнирами.
public class PrimitiveStickman : MonoBehaviour
{
    [System.Serializable] public class Parts
    {
        public Transform head, body;
        public Transform armL, armR;   // pivot в плечах
        public Transform legL, legR;   // pivot в бедрах
    }
    public Parts parts = new Parts();

    // Цвет модели
    public Color color = new Color(0.20f, 0.60f, 1f);

    void Awake()
    {
        Build();
        SetColor(color);
    }

    public void SetColor(Color c)
    {
        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.color = c;
            r.sharedMaterial = m;
        }
    }

    void Build()
    {
        // Тело
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        body.transform.SetParent(transform, false);
        body.transform.localPosition = new Vector3(0, 1.25f, 0);
        body.transform.localScale    = new Vector3(0.65f, 1.15f, 0.65f);
        Object.Destroy(body.GetComponent<Collider>());
        parts.body = body.transform;

        // Голова
        var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head";
        head.transform.SetParent(transform, false);
        head.transform.localPosition = new Vector3(0, 2.45f, 0);
        head.transform.localScale    = new Vector3(0.8f, 0.8f, 0.8f);
        Object.Destroy(head.GetComponent<Collider>());
        parts.head = head.transform;

        // Руки — pivot в плечах (пустой объект), капсула смещена вниз
        parts.armL = MakeArm("ArmL", new Vector3(-0.45f, 1.95f, 0.06f), new Vector3(0.22f, 0.75f, 0.22f), -0.72f);
        parts.armR = MakeArm("ArmR", new Vector3( 0.45f, 1.95f, 0.06f), new Vector3(0.22f, 0.75f, 0.22f), -0.72f);

        // Ноги — pivot в бедрах, капсула смещена вниз
        parts.legL = MakeLeg("LegL", new Vector3(-0.30f, 1.05f, 0.03f), new Vector3(0.30f, 1.05f, 0.30f), -1.02f);
        parts.legR = MakeLeg("LegR", new Vector3( 0.30f, 1.05f, 0.03f), new Vector3(0.30f, 1.05f, 0.30f), -1.02f);
    }

    Transform MakeArm(string name, Vector3 pivotPos, Vector3 meshScale, float meshDown)
    {
        var pivot = new GameObject(name).transform;      // плечо
        pivot.SetParent(transform, false);
        pivot.localPosition = pivotPos;

        var mesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        mesh.name = name + "_Mesh";
        mesh.transform.SetParent(pivot, false);
        mesh.transform.localPosition = new Vector3(0, meshDown, 0); // смещаем вниз от плеча
        mesh.transform.localScale    = meshScale;
        Object.Destroy(mesh.GetComponent<Collider>());

        return pivot;
    }

    Transform MakeLeg(string name, Vector3 pivotPos, Vector3 meshScale, float meshDown)
    {
        var pivot = new GameObject(name).transform;      // бедро
        pivot.SetParent(transform, false);
        pivot.localPosition = pivotPos;

        var mesh = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        mesh.name = name + "_Mesh";
        mesh.transform.SetParent(pivot, false);
        mesh.transform.localPosition = new Vector3(0, meshDown, 0);
        mesh.transform.localScale    = meshScale;
        Object.Destroy(mesh.GetComponent<Collider>());

        return pivot;
    }
}
