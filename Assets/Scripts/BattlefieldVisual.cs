using UnityEngine;

// Runtime presentation for the existing battlefield plane; its collider and grid remain unchanged.
public class BattlefieldVisual : MonoBehaviour
{
    private Renderer groundRenderer;
    private Material originalGround, groundMaterial, originalSky, skyMaterial;
    private Texture2D mudTexture;
    private bool oldFog;
    private Color oldFogColor;
    private FogMode oldFogMode;
    private float oldFogDensity;

    public void Initialize(NewGridSystem grid)
    {
        groundRenderer = grid.GetComponent<Renderer>();
        if (groundRenderer != null)
        {
            originalGround = groundRenderer.sharedMaterial;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            groundMaterial = new Material(shader);
            groundMaterial.color = Color.white;
            if (groundMaterial.HasProperty("_Smoothness")) groundMaterial.SetFloat("_Smoothness", 0.12f);
            mudTexture = MakeMudTexture();
            groundMaterial.mainTexture = mudTexture;
            groundMaterial.mainTextureScale = new Vector2(5f, 5f);
            groundRenderer.sharedMaterial = groundMaterial;
        }

        originalSky = RenderSettings.skybox;
        oldFog = RenderSettings.fog;
        oldFogColor = RenderSettings.fogColor;
        oldFogMode = RenderSettings.fogMode;
        oldFogDensity = RenderSettings.fogDensity;
        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            skyMaterial = new Material(skyShader);
            skyMaterial.SetColor("_SkyTint", new Color(0.38f, 0.40f, 0.39f));
            skyMaterial.SetColor("_GroundColor", new Color(0.32f, 0.29f, 0.24f));
            skyMaterial.SetFloat("_AtmosphereThickness", 1.3f);
            skyMaterial.SetFloat("_Exposure", 0.9f);
            skyMaterial.SetFloat("_SunSize", 0f);
            RenderSettings.skybox = skyMaterial;
        }
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.48f, 0.48f, 0.44f);
        RenderSettings.fogDensity = 0.008f;
    }

    private static Texture2D MakeMudTexture()
    {
        const int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, true);
        texture.name = "Prototype muddy ground";
        texture.wrapMode = TextureWrapMode.Repeat;
        Color dark = new Color(0.23f, 0.20f, 0.15f);
        Color light = new Color(0.39f, 0.34f, 0.25f);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float broad = Mathf.PerlinNoise(x * 0.055f, y * 0.055f);
                float detail = Mathf.PerlinNoise(x * 0.19f + 31f, y * 0.19f + 17f);
                texture.SetPixel(x, y, Color.Lerp(dark, light, Mathf.Clamp01(broad * 0.7f + detail * 0.3f)));
            }
        texture.Apply(true, false);
        return texture;
    }

    private void OnDestroy()
    {
        if (groundRenderer != null && groundRenderer.sharedMaterial == groundMaterial)
            groundRenderer.sharedMaterial = originalGround;
        if (RenderSettings.skybox == skyMaterial) RenderSettings.skybox = originalSky;
        RenderSettings.fog = oldFog;
        RenderSettings.fogColor = oldFogColor;
        RenderSettings.fogMode = oldFogMode;
        RenderSettings.fogDensity = oldFogDensity;
        if (groundMaterial != null) Destroy(groundMaterial);
        if (skyMaterial != null) Destroy(skyMaterial);
        if (mudTexture != null) Destroy(mudTexture);
    }
}
