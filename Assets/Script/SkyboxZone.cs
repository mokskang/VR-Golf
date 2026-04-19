using UnityEngine;

public class SkyboxZone : MonoBehaviour
{
    public Material skyboxMaterial;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            RenderSettings.skybox = skyboxMaterial;
            DynamicGI.UpdateEnvironment(); // update lighting
        }
    }
}