using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public class SwordTrail : MonoBehaviour
{
    struct Sample
    {
        public Vector3 Base;
        public Vector3 Tip;
        public float Time;
    }

    [Header("Repères de la lame")]
    [SerializeField] Transform _bladeBase;
    [SerializeField] Transform _bladeTip;

    [Header("Rendu")]
    [SerializeField] Material _material;
    
    [SerializeField, Min(0.02f)] float _lifetime = 0.2f;
    
    [SerializeField, Range(1, 8)] int _subdivisions = 4;

    [Header("Debug")]
    [SerializeField] bool _emitOnStart = false;

    readonly List<Sample> _samples = new();
    
    readonly List<Vector3> _vertices = new();
    readonly List<Vector2> _uvs = new();
    readonly List<int> _triangles = new();

    Mesh _mesh;
    bool _emitting;

    public bool IsEmitting => _emitting;

    void Awake()
    {
        _mesh = new Mesh { name = "SwordTrailMesh" };
        _mesh.MarkDynamic(); 
    }

    void Start()
    {
        if (_emitOnStart) StartTrail();
    }
    
    [Button("Start Trail")]
    public void StartTrail()
    {
        _samples.Clear();
        _emitting = true;
    }
    
    [Button("Stop Trail")]
    public void StopTrail()
    {
        _emitting = false;
    }
    
    void LateUpdate()
    {
        if (_bladeBase == null || _bladeTip == null || _material == null) return;

        float now = Time.time;
        
        if (_emitting)
        {
            _samples.Add(new Sample
            {
                Base = _bladeBase.position,
                Tip = _bladeTip.position,
                Time = now
            });
        }
        
        while (_samples.Count > 0 && now - _samples[0].Time > _lifetime)
            _samples.RemoveAt(0);
        
        if (_samples.Count < 2) return;
        
        BuildMesh(now);
        Graphics.RenderMesh(new RenderParams(_material), _mesh, 0, Matrix4x4.identity);
    }

    void BuildMesh(float now)
    {
        _vertices.Clear();
        _uvs.Clear();
        _triangles.Clear();

        int count = _samples.Count;
        
        for (int i = count - 1; i > 0; i--)
        {
            Sample p0 = _samples[Mathf.Min(i + 1, count - 1)];
            Sample p1 = _samples[i];
            Sample p2 = _samples[i - 1];
            Sample p3 = _samples[Mathf.Max(i - 2, 0)];

            for (int s = 0; s < _subdivisions; s++)
            {
                float t = s / (float)_subdivisions;
                Vector3 basePos = CatmullRom(p0.Base, p1.Base, p2.Base, p3.Base, t);
                Vector3 tipPos  = CatmullRom(p0.Tip,  p1.Tip,  p2.Tip,  p3.Tip,  t);
                float time = Mathf.Lerp(p1.Time, p2.Time, t);
                AddPair(basePos, tipPos, time, now);
            }
        }
        
        Sample oldest = _samples[0];
        AddPair(oldest.Base, oldest.Tip, oldest.Time, now);
        
        int pairCount = _vertices.Count / 2;
        for (int i = 0; i < pairCount - 1; i++)
        {
            int a = i * 2;
            int b = a + 1;
            int c = a + 2;
            int d = a + 3;
            _triangles.Add(a); _triangles.Add(b); _triangles.Add(c);
            _triangles.Add(b); _triangles.Add(d); _triangles.Add(c);
        }

        _mesh.Clear();
        _mesh.SetVertices(_vertices);
        _mesh.SetUVs(0, _uvs);
        _mesh.SetTriangles(_triangles, 0);
        _mesh.RecalculateBounds();
    }
    
    void AddPair(Vector3 basePos, Vector3 tipPos, float time, float now)
    {
        float age = Mathf.Clamp01((now - time) / _lifetime); 

        _vertices.Add(basePos);
        _uvs.Add(new Vector2(age, 0f));

        _vertices.Add(tipPos);
        _uvs.Add(new Vector2(age, 1f));
    }
    
    static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * ((2f * p1)
                     + (-p0 + p2) * t
                     + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
                     + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }
}