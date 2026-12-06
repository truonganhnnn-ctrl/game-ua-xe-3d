using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Nâng chất lượng đồ họa: ánh sáng + bóng mềm, sương mù, màu trời, hậu kỳ (bloom, tonemapping...), khử răng cưa.
public static class GraphicsBoost
{
    static GameObject volObj;

    public static void Apply(Color sunColor, bool fog, Color fogColor, Color skyTint)
    {
        // Ánh sáng mặt trời + bóng đổ mềm
        Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        foreach (Light l in lights)
        {
            if (l.type != LightType.Directional) continue;
            l.color = sunColor;
            l.intensity = 1.25f;
            l.shadows = LightShadows.Soft;
            l.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
        }

        // Sương mù cho cảm giác chiều sâu
        RenderSettings.fog = fog;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = 0.0012f;

        // Màu bầu trời, đường chân trời trùng màu sương mù
        Material sky = RenderSettings.skybox;
        if (sky != null && sky.HasProperty("_GroundColor"))
        {
            Material m = new Material(sky);
            m.SetColor("_GroundColor", fog ? fogColor : new Color(0.25f, 0.25f, 0.28f));
            if (m.HasProperty("_SkyTint")) m.SetColor("_SkyTint", skyTint);
            RenderSettings.skybox = m;
            DynamicGI.UpdateEnvironment();
        }

        // Hậu kỳ (Post-processing)
        if (volObj == null)
        {
            volObj = new GameObject("GraphicsVolume");
            Volume v = volObj.AddComponent<Volume>();
            v.isGlobal = true;
            v.priority = 50f;
            VolumeProfile p = ScriptableObject.CreateInstance<VolumeProfile>();

            Bloom bloom = p.Add<Bloom>(true);
            bloom.threshold.Override(1f);
            bloom.intensity.Override(0.5f);
            bloom.scatter.Override(0.6f);

            Vignette vg = p.Add<Vignette>(true);
            vg.intensity.Override(0.28f);
            vg.smoothness.Override(0.5f);

            Tonemapping tm = p.Add<Tonemapping>(true);
            tm.mode.Override(TonemappingMode.ACES);

            ColorAdjustments ca = p.Add<ColorAdjustments>(true);
            ca.saturation.Override(14f);
            ca.contrast.Override(10f);
            ca.postExposure.Override(0.2f);

            v.profile = p;
        }

        // Camera: bật hậu kỳ + khử răng cưa SMAA
        Camera cam = Camera.main;
        if (cam != null)
        {
            UniversalAdditionalCameraData d = cam.GetUniversalAdditionalCameraData();
            d.renderPostProcessing = true;
            d.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            d.antialiasingQuality = AntialiasingQuality.High;
        }
    }
}
