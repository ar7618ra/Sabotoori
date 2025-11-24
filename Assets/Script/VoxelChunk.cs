using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class VoxelChunk : MonoBehaviour
{
    [Header("Chunk Settings")]
    public int chunkSize = 16;
    public float blockSize = 1f;
    public Vector2 uvScale = Vector2.one;

    [Header("Generation Settings")]
    [Tooltip("Height in voxels that will start filled when the scene loads.")]
    public int initialFillHeight = 8;

    private byte[,,] voxels;
    private MeshFilter meshFilter;
    private MeshCollider meshCollider;
    [Header("Debugging")]
    public bool logVoxelChanges;
    public bool drawChunkBounds = true;
    public Color boundsColor = new Color(0f, 1f, 0f, 0.2f);
    public Color voxelCenterColor = Color.yellow;

    private static readonly Vector3Int[] NeighborDirections =
    {
        new Vector3Int( 1, 0, 0),
        new Vector3Int(-1, 0, 0),
        new Vector3Int( 0, 1, 0),
        new Vector3Int( 0,-1, 0),
        new Vector3Int( 0, 0, 1),
        new Vector3Int( 0, 0,-1)
    };

    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();
        voxels = new byte[chunkSize, chunkSize, chunkSize];
    }

    [ContextMenu("Force Fill Chunk")]
    public void ForceFill()
    {
        EnsureComponents();

        if (voxels == null)
        {
            voxels = new byte[chunkSize, chunkSize, chunkSize];
        }

        GenerateInitialVoxels();
        RebuildMesh();
    }

    private void Start()
    {
        GenerateInitialVoxels();
        RebuildMesh();
    }

    private void GenerateInitialVoxels()
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    voxels[x, y, z] = (byte)(y < initialFillHeight ? 1 : 0);
                }
            }
        }
    }

    public void SetVoxel(Vector3Int localPos, byte value)
    {
        if (!IsInside(localPos))
        {
            if (logVoxelChanges)
            {
                Debug.Log($"SetVoxel ignored {localPos} (outside chunk)");
            }
            return;
        }

        if (SetVoxelValue(localPos, value))
        {
            if (logVoxelChanges)
            {
                Debug.Log($"SetVoxel {localPos} -> {value}");
            }

            RebuildMesh();
        }
    }

    public byte GetVoxel(Vector3Int localPos)
    {
        return IsInside(localPos) ? voxels[localPos.x, localPos.y, localPos.z] : (byte)0;
    }

    public void RemoveVoxelAtPoint(Vector3 worldPoint)
    {
        Vector3 local = (worldPoint - transform.position) / blockSize;
        int x = Mathf.Clamp(Mathf.FloorToInt(local.x), 0, chunkSize - 1);
        int y = Mathf.Clamp(Mathf.FloorToInt(local.y), 0, chunkSize - 1);
        int z = Mathf.Clamp(Mathf.FloorToInt(local.z), 0, chunkSize - 1);

        if (logVoxelChanges)
        {
            Debug.Log($"RemoveVoxelAtPoint world {worldPoint} -> local {local} -> indices ({x},{y},{z})");
        }

        SetVoxel(new Vector3Int(x, y, z), 0);
    }

    public void RemoveSphereAtPoint(Vector3 worldPoint, float radius)
    {
        EnsureComponents();

        if (radius <= 0f)
        {
            RemoveVoxelAtPoint(worldPoint);
            return;
        }

        float radiusSqr = radius * radius;
        Vector3 localCenter = (worldPoint - transform.position) / blockSize;

        int minX = Mathf.Max(0, Mathf.FloorToInt(localCenter.x - radius / blockSize));
        int maxX = Mathf.Min(chunkSize - 1, Mathf.CeilToInt(localCenter.x + radius / blockSize));
        int minY = Mathf.Max(0, Mathf.FloorToInt(localCenter.y - radius / blockSize));
        int maxY = Mathf.Min(chunkSize - 1, Mathf.CeilToInt(localCenter.y + radius / blockSize));
        int minZ = Mathf.Max(0, Mathf.FloorToInt(localCenter.z - radius / blockSize));
        int maxZ = Mathf.Min(chunkSize - 1, Mathf.CeilToInt(localCenter.z + radius / blockSize));

        bool changed = false;

        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                for (int z = minZ; z <= maxZ; z++)
                {
                    Vector3 voxelCenter = transform.position + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * blockSize;
                    if ((voxelCenter - worldPoint).sqrMagnitude <= radiusSqr)
                    {
                        if (SetVoxelValue(new Vector3Int(x, y, z), 0))
                        {
                            changed = true;
                        }
                    }
                }
            }
        }

        if (changed)
        {
            if (logVoxelChanges)
            {
                Debug.Log($"RemoveSphere radius {radius} around {worldPoint}");
            }

            RebuildMesh();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (drawChunkBounds)
        {
            Gizmos.color = boundsColor;
            Vector3 size = new Vector3(chunkSize * blockSize, chunkSize * blockSize, chunkSize * blockSize);
            Gizmos.DrawWireCube(transform.position + size * 0.5f, size);
        }

        if (logVoxelChanges)
        {
            Gizmos.color = voxelCenterColor;
            Vector3 size = new Vector3(chunkSize * blockSize, chunkSize * blockSize, chunkSize * blockSize);
            for (int x = 0; x < chunkSize; x++)
            {
                for (int y = 0; y < chunkSize; y++)
                {
                    for (int z = 0; z < chunkSize; z++)
                    {
                        if (voxels == null || voxels[x, y, z] == 0) continue;
                        Vector3 center = transform.position + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * blockSize;
                        Gizmos.DrawSphere(center, blockSize * 0.1f);
                    }
                }
            }
        }
    }

    private bool IsInside(Vector3Int p)
    {
        return p.x >= 0 && p.x < chunkSize &&
               p.y >= 0 && p.y < chunkSize &&
               p.z >= 0 && p.z < chunkSize;
    }

    private bool IsSolid(int x, int y, int z)
    {
        if (x < 0 || x >= chunkSize ||
            y < 0 || y >= chunkSize ||
            z < 0 || z >= chunkSize)
        {
            return false;
        }
        return voxels[x, y, z] != 0;
    }

    public void RebuildMesh()
    {
        EnsureComponents();

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector3> normals = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();

        float half = blockSize * 0.5f;

        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                for (int z = 0; z < chunkSize; z++)
                {
                    if (voxels[x, y, z] == 0) continue;

                    Vector3 blockCenter = transform.position + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * blockSize;

                    for (int dir = 0; dir < NeighborDirections.Length; dir++)
                    {
                        Vector3Int n = NeighborDirections[dir];
                        if (IsSolid(x + n.x, y + n.y, z + n.z)) continue;

                        AddFace(vertices, triangles, normals, uvs, blockCenter, n, half, uvScale);
                    }
                }
            }
        }

        Mesh mesh = new Mesh
        {
            indexFormat = vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16
        };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);

        meshFilter.sharedMesh = mesh;
        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = mesh;
    }

    private void EnsureComponents()
    {
        if (meshFilter == null)
        {
            meshFilter = GetComponent<MeshFilter>();
        }

        if (meshCollider == null)
        {
            meshCollider = GetComponent<MeshCollider>();
        }
    }

    private bool SetVoxelValue(Vector3Int localPos, byte value)
    {
        if (!IsInside(localPos))
        {
            return false;
        }

        if (voxels[localPos.x, localPos.y, localPos.z] == value)
        {
            return false;
        }

        voxels[localPos.x, localPos.y, localPos.z] = value;
        return true;
    }

    private static void AddFace(
        List<Vector3> verts,
        List<int> tris,
        List<Vector3> norms,
        List<Vector2> uvs,
        Vector3 center,
        Vector3 normal,
        float half,
        Vector2 uvScale)
    {
        Vector3 up = Vector3.up;
        if (Vector3.Dot(normal, Vector3.up) > 0.9f)
        {
            up = Vector3.forward;
        }
        else if (Vector3.Dot(normal, Vector3.down) > 0.9f)
        {
            up = Vector3.back;
        }

        Vector3 right = Vector3.Cross(normal, up).normalized * half;
        up = Vector3.Cross(right, normal).normalized * half;

        int startIndex = verts.Count;
        verts.Add(center + normal * half - right - up);
        verts.Add(center + normal * half - right + up);
        verts.Add(center + normal * half + right + up);
        verts.Add(center + normal * half + right - up);

        norms.Add(normal);
        norms.Add(normal);
        norms.Add(normal);
        norms.Add(normal);

        uvs.Add(new Vector2(0f, 0f) * uvScale);
        uvs.Add(new Vector2(0f, 1f) * uvScale);
        uvs.Add(new Vector2(1f, 1f) * uvScale);
        uvs.Add(new Vector2(1f, 0f) * uvScale);

        tris.Add(startIndex + 0);
        tris.Add(startIndex + 1);
        tris.Add(startIndex + 2);
        tris.Add(startIndex + 0);
        tris.Add(startIndex + 2);
        tris.Add(startIndex + 3);
    }
}
