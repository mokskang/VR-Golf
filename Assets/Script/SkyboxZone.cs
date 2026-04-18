using UnityEngine;

public class SkyboxZone : MonoBehaviour
{
    public Material skyboxMaterial;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RenderSettings.skybox = skyboxMaterial;
            DynamicGI.UpdateEnvironment(); // 更新环境光照配合新skybox
        }
    }
}