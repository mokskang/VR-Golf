using UnityEngine;

public class TerrainPhysicsZone : MonoBehaviour
{
    [Header("References")]
    public Terrain terrain;

    [Header("Settings per Layer (same order as Terrain Layers)")]
    public float[] layerDrag;
    public float[] layerFriction;  // ★ 新增：每层的摩擦力

    private Rigidbody rb;
    private Collider ballCollider;
    private PhysicsMaterial ballPhysMat;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        ballCollider = GetComponent<Collider>();

        // 创建一个动态 Physics Material
        ballPhysMat = new PhysicsMaterial("BallDynamic");
        ballPhysMat.bounciness = 0.3f;
        ballCollider.material = ballPhysMat;
    }

    void FixedUpdate()
    {
        if (terrain == null) return;

        int dominantLayer = GetDominantLayer(transform.position);
        if (dominantLayer >= 0)
        {
            // 更新 drag
            if (dominantLayer < layerDrag.Length)
                rb.linearDamping = layerDrag[dominantLayer];

            // ★ 更新摩擦力
            if (dominantLayer < layerFriction.Length)
            {
                ballPhysMat.dynamicFriction = layerFriction[dominantLayer];
                ballPhysMat.staticFriction = layerFriction[dominantLayer];
            }
        }
    }

    int GetDominantLayer(Vector3 worldPos)
    {
        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainPos = terrain.transform.position;

        float x = (worldPos.x - terrainPos.x) / terrainData.size.x;
        float z = (worldPos.z - terrainPos.z) / terrainData.size.z;

        int mapX = Mathf.Clamp(
            (int)(x * terrainData.alphamapWidth),
            0, terrainData.alphamapWidth - 1);
        int mapZ = Mathf.Clamp(
            (int)(z * terrainData.alphamapHeight),
            0, terrainData.alphamapHeight - 1);

        float[,,] alphaMap = terrainData.GetAlphamaps(mapX, mapZ, 1, 1);

        int maxIndex = 0;
        float maxWeight = 0f;
        for (int i = 0; i < alphaMap.GetLength(2); i++)
        {
            if (alphaMap[0, 0, i] > maxWeight)
            {
                maxWeight = alphaMap[0, 0, i];
                maxIndex = i;
            }
        }
        return maxIndex;
    }

    void OnDestroy()
    {
        if (ballPhysMat != null)
            Destroy(ballPhysMat);
    }
}