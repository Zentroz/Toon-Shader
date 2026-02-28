using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace CustomToon
{
  [CreateAssetMenu(fileName = "Material Preset", menuName = "Toon_Shader/Material Preset")]
  public class Toon_MaterialPreset : ScriptableObject
  {
    [SerializeField, HideInInspector] private Lighting_ShaderFeature Light;
    [SerializeField, HideInInspector] private RimLight_ShaderFeature Rim;
    [SerializeField, HideInInspector] private SpecularLight_ShaderFeature Specular;
    [SerializeField, HideInInspector] private Shadow_ShaderFeature Shadow;
    [SerializeField, HideInInspector] private Outline_ShaderFeature Outline;

    public ShaderFeature[] GetAllFeatures()
    {
      return new ShaderFeature[]
      {
        Light, Rim, Specular, Shadow, Outline
      };
    }
  }

  [System.Serializable]
  public abstract class ShaderFeature
  {
    public virtual string DisplayName { get => ""; }
    public bool foldout = false;
    public virtual void DrawContent(MaterialEditor materialEditor, MaterialProperty[] properties) { }
    public virtual void Enable(MaterialProperty[] properties) { }
    public virtual void Disable(MaterialProperty[] properties) { }
    public virtual bool IsEnabled(MaterialProperty[] properties) { return false; }
    public virtual void UpdateProperties(MaterialProperty[] properties) { }
    public virtual void SaveProperties(MaterialProperty[] properties) { }

    protected MaterialProperty FindProperty(string name, MaterialProperty[] properties)
    {
      for (uint i = 0; i < properties.Length; i++)
      {
        if (properties[i].name == name) return properties[i];
      }

      return null;
    }
  }

  [System.Serializable]
  public class Lighting_ShaderFeature : ShaderFeature
  {
    public override string DisplayName => "Lighting";

    [SerializeField] int enable = 0;
    [SerializeField] int lightBandStep = 4;
    [SerializeField] Texture rampTex = null;

    public override void DrawContent(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
      MaterialProperty ramp = FindProperty("_FormShadowRamp", properties);
      MaterialProperty lightBandStepsProp = FindProperty("_LightBandSteps", properties);

      materialEditor.TextureProperty(ramp, ramp.displayName);
      materialEditor.IntegerProperty(lightBandStepsProp, lightBandStepsProp.displayName);
    }

    public override void SaveProperties(MaterialProperty[] properties)
    {
      MaterialProperty ramp = FindProperty("_FormShadowRamp", properties);
      MaterialProperty lightBandStepsProp = FindProperty("_LightBandSteps", properties);
      MaterialProperty enableFormShadow = FindProperty("_EnableFormShadow", properties);

      rampTex = ramp.textureValue;
      lightBandStep = lightBandStepsProp.intValue;
      enable = enableFormShadow.intValue;
    }

    public override void UpdateProperties(MaterialProperty[] properties)
    {
      MaterialProperty ramp = FindProperty("_FormShadowRamp", properties);
      MaterialProperty lightBandStepsProp = FindProperty("_LightBandSteps", properties);
      MaterialProperty enableFormShadow = FindProperty("_EnableFormShadow", properties);

      ramp.textureValue = rampTex;
      lightBandStepsProp.intValue = lightBandStep;
      enableFormShadow.intValue = enable;
    }

    public override void Enable(MaterialProperty[] properties)
    {
      MaterialProperty enableFormShadow = FindProperty("_EnableFormShadow", properties);
      enableFormShadow.intValue = 1;
    }

    public override void Disable(MaterialProperty[] properties)
    {
      MaterialProperty enableFormShadow = FindProperty("_EnableFormShadow", properties);
      enableFormShadow.intValue = 0;
    }

    public override bool IsEnabled(MaterialProperty[] properties)
    {
      return FindProperty("_EnableFormShadow", properties).intValue == 1;
    }
  }

  [System.Serializable]
  public class RimLight_ShaderFeature : ShaderFeature
  {
    public override string DisplayName => "Outer Glow";

    [SerializeField] float rimEdgePower = 2, rimLightPower = 2, rimIntensity = 5, rimMin = 0, rimMax = 1;
    [SerializeField] int shadowInfluence = 1, enable = 0;

    public override void DrawContent(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
      MaterialProperty rimEdgePower = FindProperty("_RimEdgePower", properties);
      MaterialProperty rimLightPower = FindProperty("_RimLightPower", properties);
      MaterialProperty rimIntensity = FindProperty("_RimIntensity", properties);
      MaterialProperty shadowInfluence = FindProperty("_EnableRimShadowInfluence", properties);
      MaterialProperty rimMinProp = FindProperty("_RimMin", properties);
      MaterialProperty rimMaxProp = FindProperty("_RimMax", properties);

      float rimMin = rimMinProp.floatValue;
      float rimMax = rimMaxProp.floatValue;

      EditorGUILayout.BeginHorizontal();
      EditorGUILayout.LabelField(shadowInfluence.displayName);
      shadowInfluence.intValue = EditorGUILayout.Toggle(shadowInfluence.intValue == 1) == true ? 1 : 0;
      EditorGUILayout.EndHorizontal();
      EditorGUILayout.BeginHorizontal();
      EditorGUILayout.LabelField("SmoothStep Threshold");
      EditorGUILayout.MinMaxSlider(ref rimMin, ref rimMax, 0f, 1f);
      EditorGUILayout.EndHorizontal();
      materialEditor.FloatProperty(rimIntensity, rimIntensity.displayName);
      materialEditor.FloatProperty(rimEdgePower, rimEdgePower.displayName);
      materialEditor.FloatProperty(rimLightPower, rimLightPower.displayName);

      rimMinProp.floatValue = rimMin;
      rimMaxProp.floatValue = rimMax;
    }

    public override void SaveProperties(MaterialProperty[] properties)
    {
      MaterialProperty rimEdgePowerProp = FindProperty("_RimEdgePower", properties);
      MaterialProperty rimLightPowerProp = FindProperty("_RimLightPower", properties);
      MaterialProperty rimIntensityProp = FindProperty("_RimIntensity", properties);
      MaterialProperty shadowInfluenceProp = FindProperty("_EnableRimShadowInfluence", properties);
      MaterialProperty rimMinProp = FindProperty("_RimMin", properties);
      MaterialProperty rimMaxProp = FindProperty("_RimMax", properties);
      MaterialProperty enableRimProp = FindProperty("_EnableRim", properties);

      rimEdgePower = rimEdgePowerProp.floatValue;
      rimLightPower = rimLightPowerProp.floatValue;
      rimIntensity = rimIntensityProp.floatValue;
      shadowInfluence = shadowInfluenceProp.intValue;
      rimMin = rimMinProp.floatValue;
      rimMax = rimMaxProp.floatValue;
      enable = enableRimProp.intValue;
    }

    public override void UpdateProperties(MaterialProperty[] properties)
    {
      MaterialProperty rimEdgePowerProp = FindProperty("_RimEdgePower", properties);
      MaterialProperty rimLightPowerProp = FindProperty("_RimLightPower", properties);
      MaterialProperty rimIntensityProp = FindProperty("_RimIntensity", properties);
      MaterialProperty shadowInfluenceProp = FindProperty("_EnableRimShadowInfluence", properties);
      MaterialProperty rimMinProp = FindProperty("_RimMin", properties);
      MaterialProperty rimMaxProp = FindProperty("_RimMax", properties);
      MaterialProperty enableRimProp = FindProperty("_EnableRim", properties);

      rimEdgePowerProp.floatValue = rimEdgePower;
      rimLightPowerProp.floatValue = rimLightPower;
      rimIntensityProp.floatValue = rimIntensity;
      shadowInfluenceProp.intValue = shadowInfluence;
      rimMinProp.floatValue = rimMin;
      rimMaxProp.floatValue = rimMax;
      enableRimProp.intValue = enable;
    }

    public override void Enable(MaterialProperty[] properties)
    {
      MaterialProperty enableRim = FindProperty("_EnableRim", properties);
      enableRim.intValue = 1;
    }

    public override void Disable(MaterialProperty[] properties)
    {
      MaterialProperty enableRim = FindProperty("_EnableRim", properties);
      enableRim.intValue = 0;
    }

    public override bool IsEnabled(MaterialProperty[] properties)
    {
      return FindProperty("_EnableRim", properties).intValue == 1;
    }
  }

  [System.Serializable]
  public class SpecularLight_ShaderFeature : ShaderFeature
  {
    public override string DisplayName => "Highlight";
    [SerializeField] int enable = 0;
    [SerializeField] float specularSize = 0.25f;
    [SerializeField] float specularPower = 2f;

    public override void DrawContent(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
      MaterialProperty specularSizeProp = FindProperty("_SpecularSize", properties);
      MaterialProperty specularPowerProp = FindProperty("_SpecularPower", properties);

      materialEditor.FloatProperty(specularSizeProp, specularSizeProp.displayName);
      materialEditor.FloatProperty(specularPowerProp, specularPowerProp.displayName);
    }

    public override void SaveProperties(MaterialProperty[] properties)
    {
      MaterialProperty specularSizeProp = FindProperty("_SpecularSize", properties);
      MaterialProperty specularPowerProp = FindProperty("_SpecularPower", properties);
      MaterialProperty enableSpecular = FindProperty("_EnableSpecular", properties);

      specularSize = specularSizeProp.floatValue;
      specularPower = specularPowerProp.floatValue;
      enable = enableSpecular.intValue;
    }

    public override void UpdateProperties(MaterialProperty[] properties)
    {
      MaterialProperty specularSizeProp = FindProperty("_SpecularSize", properties);
      MaterialProperty specularPowerProp = FindProperty("_SpecularPower", properties);
      MaterialProperty enableSpecular = FindProperty("_EnableSpecular", properties);

      specularSizeProp.floatValue = specularSize;
      specularPowerProp.floatValue = specularPower;
      enableSpecular.intValue = enable;
    }

    public override void Enable(MaterialProperty[] properties)
    {
      MaterialProperty enableSpecular = FindProperty("_EnableSpecular", properties);
      enableSpecular.intValue = 1;
    }

    public override void Disable(MaterialProperty[] properties)
    {
      MaterialProperty enableSpecular = FindProperty("_EnableSpecular", properties);
      enableSpecular.intValue = 0;
    }

    public override bool IsEnabled(MaterialProperty[] properties)
    {
      return FindProperty("_EnableSpecular", properties).intValue == 1;
    }
  }

  [System.Serializable]
  public class Shadow_ShaderFeature : ShaderFeature
  {
    public override string DisplayName => "Shadow";
    [SerializeField] Color shadowTint = Color.grey;
    [SerializeField] float thresholdMin = 0.5f, thresholdMax = 1f;
    [SerializeField] Texture shadowPattern = null;
    [SerializeField] int enable = 0;

    public override void DrawContent(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
      MaterialProperty shadowTint = FindProperty("_ShadowTint", properties);
      MaterialProperty shadowPattern = FindProperty("_ShadowPattern", properties);
      MaterialProperty thresholdMin = FindProperty("_ShadowMin", properties);
      MaterialProperty thresholdMax = FindProperty("_ShadowMax", properties);
      float minValue = thresholdMin.floatValue;
      float maxValue = thresholdMax.floatValue;

      EditorGUILayout.BeginHorizontal();
      EditorGUILayout.LabelField("Threshold");
      EditorGUILayout.MinMaxSlider(ref minValue, ref maxValue, 0.5f, 1.0f);
      EditorGUILayout.EndHorizontal();
      materialEditor.ColorProperty(shadowTint, shadowTint.displayName);
      materialEditor.TextureProperty(shadowPattern, shadowPattern.displayName);

      thresholdMin.floatValue = minValue;
      thresholdMax.floatValue = maxValue;
    }

    public override void SaveProperties(MaterialProperty[] properties)
    {
      MaterialProperty shadowTintProp = FindProperty("_ShadowTint", properties);
      MaterialProperty shadowPatternProp = FindProperty("_ShadowPattern", properties);
      MaterialProperty thresholdMinProp = FindProperty("_ShadowMin", properties);
      MaterialProperty thresholdMaxProp = FindProperty("_ShadowMax", properties);
      MaterialProperty enableShadow = FindProperty("_EnableShadow", properties);

      shadowTint = shadowTintProp.colorValue;
      shadowPattern = shadowPatternProp.textureValue;
      thresholdMin = thresholdMinProp.floatValue;
      thresholdMax = thresholdMaxProp.floatValue;
      enable = enableShadow.intValue;
    }

    public override void UpdateProperties(MaterialProperty[] properties)
    {
      MaterialProperty shadowTintProp = FindProperty("_ShadowTint", properties);
      MaterialProperty shadowPatternProp = FindProperty("_ShadowPattern", properties);
      MaterialProperty thresholdMinProp = FindProperty("_ShadowMin", properties);
      MaterialProperty thresholdMaxProp = FindProperty("_ShadowMax", properties);
      MaterialProperty enableShadow = FindProperty("_EnableShadow", properties);

      shadowTintProp.colorValue = shadowTint;
      shadowPatternProp.textureValue = shadowPattern;
      thresholdMinProp.floatValue = thresholdMin;
      thresholdMaxProp.floatValue = thresholdMax;
      enableShadow.intValue = enable;
    }

    public override void Enable(MaterialProperty[] properties)
    {
      MaterialProperty enableShadow = FindProperty("_EnableShadow", properties);
      enableShadow.intValue = 1;
    }

    public override void Disable(MaterialProperty[] properties)
    {
      MaterialProperty enableShadow = FindProperty("_EnableShadow", properties);
      enableShadow.intValue = 0;
    }

    public override bool IsEnabled(MaterialProperty[] properties)
    {
      return FindProperty("_EnableShadow", properties).intValue == 1;
    }
  }

  [System.Serializable]
  public class Outline_ShaderFeature : ShaderFeature
  {
    public override string DisplayName => "Outline";
    [SerializeField] Color outlineColor = Color.black;
    [SerializeField] float outlineThickness = 0.01f;
    [SerializeField] float distanceFactor = 1;
    [SerializeField] int enable = 0;

    public override void DrawContent(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
      MaterialProperty outlineColor = FindProperty("_OutlineColor", properties);
      MaterialProperty outlineThickness = FindProperty("_OutlineThickness", properties);
      MaterialProperty distanceFactor = FindProperty("_OutlineDistanceFactor", properties);

      materialEditor.ColorProperty(outlineColor, outlineColor.displayName);
      materialEditor.FloatProperty(outlineThickness, outlineThickness.displayName);
      materialEditor.FloatProperty(distanceFactor, distanceFactor.displayName);
    }
    public override void SaveProperties(MaterialProperty[] properties)
    {
      MaterialProperty outlineColorProp = FindProperty("_OutlineColor", properties);
      MaterialProperty outlineThicknessProp = FindProperty("_OutlineThickness", properties);
      MaterialProperty distanceFactorProp = FindProperty("_OutlineDistanceFactor", properties);
      MaterialProperty enableProp = FindProperty("_EnableOutline", properties);

      outlineColor = outlineColorProp.colorValue;
      outlineThickness = outlineThicknessProp.floatValue;
      distanceFactor = distanceFactorProp.floatValue;
      enable = enableProp.intValue;
    }

    public override void UpdateProperties(MaterialProperty[] properties)
    {
      MaterialProperty outlineColorProp = FindProperty("_OutlineColor", properties);
      MaterialProperty outlineThicknessProp = FindProperty("_OutlineThickness", properties);
      MaterialProperty distanceFactorProp = FindProperty("_OutlineDistanceFactor", properties);
      MaterialProperty enableProp = FindProperty("_EnableOutline", properties);

      outlineColorProp.colorValue = outlineColor;
      outlineThicknessProp.floatValue = outlineThickness;
      distanceFactorProp.floatValue = distanceFactor;
      enableProp.intValue = enable;
    }
    public override void Enable(MaterialProperty[] properties)
    {
      MaterialProperty enableOutline = FindProperty("_EnableOutline", properties);
      enableOutline.intValue = 1;
    }

    public override void Disable(MaterialProperty[] properties)
    {
      MaterialProperty enableOutline = FindProperty("_EnableOutline", properties);
      enableOutline.intValue = 0;
    }

    public override bool IsEnabled(MaterialProperty[] properties)
    {
      return FindProperty("_EnableOutline", properties).intValue == 1;
    }
  }
}