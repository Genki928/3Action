
using System.Collections.Generic;
using UnityEngine;

// ステージの端に透明な壁を作り、境界線に赤い光を表示する。
// シーン開始時に自動生成する。
public class StageBoundary : MonoBehaviour
{
    [Header("▼ Area")]
    [SerializeField] ObjectScatter MATCH_SCATTER;
    [SerializeField] Vector2 AREA_SIZE = new(100.0f, 100.0f);
    [SerializeField] float INSET = 0.0f;
    [SerializeField] LayerMask GROUND_MASK = ~0;
    [SerializeField] float RAY_START_HEIGHT = 50.0f;
    [SerializeField] float RAY_LENGTH = 200.0f;

    [Header("▼ Wall")]
    [SerializeField] float WALL_HEIGHT = 30.0f;
    [SerializeField] float WALL_THICKNESS = 2.0f;

    [Header("▼ Red Light")]
    [SerializeField] Color LIGHT_COLOR = new(1.0f, 0.1f, 0.1f, 1.0f);
    [SerializeField] float LIGHT_HEIGHT = 4.0f;
    [SerializeField] float SEGMENT_LENGTH = 2.0f;
    [SerializeField] float PULSE_SPEED = 2.0f;
    [SerializeField, Range(0.0f, 1.0f)] float PULSE_AMOUNT = 0.3f;
    [SerializeField] Material LIGHT_MATERIAL;

    Material _lightMaterial;

    Vector2 _half;

    // ステージの半分のサイズを外部から取得
    public Vector2 HalfSize => _half;

    // ステージの中心を取得
    public Vector3 Center => transform.position;

    void Start()
    {
        Vector2 size = MATCH_SCATTER != null
            ? MATCH_SCATTER.AreaSize
            : AREA_SIZE;

        _half = new Vector2(
            Mathf.Max(1.0f, size.x * 0.5f - INSET),
            Mathf.Max(1.0f, size.y * 0.5f - INSET)
        );

        Physics.SyncTransforms();

        CreateWalls();
        CreateLight();
    }

    // ---- 壁 ----
    void CreateWalls()
    {
        Vector3 c = transform.position;
        float t = WALL_THICKNESS;

        float sizeY = WALL_HEIGHT + 10.0f;
        float centerY = c.y + (WALL_HEIGHT - 10.0f) * 0.5f;

        // 東西
        MakeWall(
            "Wall East",
            new Vector3(c.x + _half.x + t * 0.5f, centerY, c.z),
            new Vector3(t, sizeY, _half.y * 2.0f + t * 2.0f)
        );

        MakeWall(
            "Wall West",
            new Vector3(c.x - _half.x - t * 0.5f, centerY, c.z),
            new Vector3(t, sizeY, _half.y * 2.0f + t * 2.0f)
        );

        // 南北
        MakeWall(
            "Wall North",
            new Vector3(c.x, centerY, c.z + _half.y + t * 0.5f),
            new Vector3(_half.x * 2.0f + t * 2.0f, sizeY, t)
        );

        MakeWall(
            "Wall South",
            new Vector3(c.x, centerY, c.z - _half.y - t * 0.5f),
            new Vector3(_half.x * 2.0f + t * 2.0f, sizeY, t)
        );
    }

    void MakeWall(string wallName, Vector3 worldCenter, Vector3 size)
    {
        var go = new GameObject(wallName);

        go.transform.SetParent(transform, false);
        go.transform.position = worldCenter;

        var box = go.AddComponent<BoxCollider>();
        box.size = size;
    }

    // ---- 赤い光 ----
    void CreateLight()
    {
        Vector3 c = transform.position;

        Vector3[] corners =
        {
            new(c.x - _half.x, 0, c.z - _half.y),
            new(c.x + _half.x, 0, c.z - _half.y),
            new(c.x + _half.x, 0, c.z + _half.y),
            new(c.x - _half.x, 0, c.z + _half.y),
            new(c.x - _half.x, 0, c.z - _half.y),
        };

        var points = new List<Vector3>();

        for (int i = 0; i < corners.Length - 1; i++)
        {
            Vector3 a = corners[i];
            Vector3 b = corners[i + 1];

            int steps = Mathf.Max(
                1,
                Mathf.CeilToInt(
                    Vector3.Distance(a, b) /
                    Mathf.Max(0.1f, SEGMENT_LENGTH)
                )
            );

            for (int s = 0; s < steps; s++)
            {
                points.Add(Vector3.Lerp(a, b, (float)s / steps));
            }
        }

        points.Add(corners[0]);

        Color bottomColor = LIGHT_COLOR;
        Color topColor = new Color(
            LIGHT_COLOR.r,
            LIGHT_COLOR.g,
            LIGHT_COLOR.b,
            0.0f
        );

        var vertices = new List<Vector3>();
        var colors = new List<Color>();
        var triangles = new List<int>();

        for (int i = 0; i < points.Count; i++)
        {
            float groundY = GetGroundY(points[i]) + 0.05f;

            vertices.Add(new Vector3(points[i].x, groundY, points[i].z));
            colors.Add(bottomColor);

            vertices.Add(new Vector3(
                points[i].x,
                groundY + LIGHT_HEIGHT,
                points[i].z
            ));

            colors.Add(topColor);

            if (i == 0)
                continue;

            int b0 = (i - 1) * 2;
            int t0 = b0 + 1;
            int b1 = i * 2;
            int t1 = b1 + 1;

            triangles.Add(b0);
            triangles.Add(t0);
            triangles.Add(b1);

            triangles.Add(t0);
            triangles.Add(t1);
            triangles.Add(b1);
        }

        var mesh = new Mesh
        {
            name = "Boundary Light"
        };

        mesh.SetVertices(vertices);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();

        var go = new GameObject("Boundary Light");

        go.transform.SetParent(transform, false);
        go.transform.position = Vector3.zero;
        go.transform.rotation = Quaternion.identity;

        go.AddComponent<MeshFilter>().sharedMesh = mesh;

        var renderer = go.AddComponent<MeshRenderer>();

        renderer.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        renderer.receiveShadows = false;

        if (LIGHT_MATERIAL != null)
        {
            _lightMaterial = new Material(LIGHT_MATERIAL);
        }
        else
        {
            _lightMaterial = new Material(
                Shader.Find("Sprites/Default")
            );
        }

        renderer.material = _lightMaterial;
    }

    float GetGroundY(Vector3 p)
    {
        Vector3 origin = new Vector3(
            p.x,
            transform.position.y + RAY_START_HEIGHT,
            p.z
        );

        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            Vector3.down,
            RAY_LENGTH,
            GROUND_MASK,
            QueryTriggerInteraction.Ignore
        );

        float nearest = float.MaxValue;
        float y = transform.position.y;

        foreach (var hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform))
                continue;

            if (hit.distance < nearest)
            {
                nearest = hit.distance;
                y = hit.point.y;
            }
        }

        return y;
    }

    // ---- 赤い光の明滅 ----
    void Update()
    {
        if (_lightMaterial == null ||
            !_lightMaterial.HasProperty("_Color"))
            return;

        float pulse = 0.5f + 0.5f *
            Mathf.Sin(Time.time * PULSE_SPEED);

        float a = 1.0f - PULSE_AMOUNT * pulse;

        _lightMaterial.color = new Color(
            1.0f,
            1.0f,
            1.0f,
            a
        );
    }

    // ---- 他のスクリプトから使う ----

    // ステージ内のランダムな位置を取得
    public Vector3 GetRandomPosition(float margin = 3f)
    {
        Vector3 c = transform.position;

        float minX = c.x - _half.x + margin;
        float maxX = c.x + _half.x - margin;

        float minZ = c.z - _half.y + margin;
        float maxZ = c.z + _half.y - margin;

        return new Vector3(
            Random.Range(minX, maxX),
            c.y,
            Random.Range(minZ, maxZ)
        );
    }

    // ステージ内に位置を収める
    public Vector3 ClampToStage(Vector3 pos, float margin = 0.5f)
    {
        Vector3 c = transform.position;

        pos.x = Mathf.Clamp(
            pos.x,
            c.x - _half.x + margin,
            c.x + _half.x - margin
        );

        pos.z = Mathf.Clamp(
            pos.z,
            c.z - _half.y + margin,
            c.z + _half.y - margin
        );

        return pos;
    }

    // シーンビューで境界線を確認
    void OnDrawGizmosSelected()
    {
        Vector2 size = MATCH_SCATTER != null
            ? MATCH_SCATTER.AreaSize
            : AREA_SIZE;

        Vector2 half = new Vector2(
            Mathf.Max(1.0f, size.x * 0.5f - INSET),
            Mathf.Max(1.0f, size.y * 0.5f - INSET)
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            transform.position + Vector3.up * (WALL_HEIGHT * 0.5f),
            new Vector3(half.x * 2.0f, WALL_HEIGHT, half.y * 2.0f)
        );
    }
}
