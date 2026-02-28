using UnityEditor;
using UnityEngine;

namespace CustomToon
{
    public class Toon_MaterialEditor : ShaderGUI
    {
        static Toon_MaterialPreset preset;
        static GUIStyle moduleTitle;

        string GetPresetGUID()
        {
            string path = AssetDatabase.GetAssetPath(preset);
            return AssetDatabase.AssetPathToGUID(path);
        }

        void LoadPresetIfNeeded(Material mat)
        {
            string presetID = mat.GetTag("presetID", false);
            bool isEmptyId = string.IsNullOrEmpty(presetID);

            if (!isEmptyId || presetID != GetPresetGUID())
            {
                string path = AssetDatabase.GUIDToAssetPath(presetID);
                preset = AssetDatabase.LoadAssetAtPath<Toon_MaterialPreset>(path);
            }

            preset = (Toon_MaterialPreset)EditorGUILayout.ObjectField(
                "Preset",
                preset,
                typeof(Toon_MaterialPreset),
                false
            );

            if (preset)
            {
                mat.SetOverrideTag("presetID", GetPresetGUID());
            }
            else
            {
                mat.SetOverrideTag("presetID", "");
            }
        }

        public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
        {
            Material material = materialEditor.target as Material;

            LoadPresetIfNeeded(material);

            ShaderFeature[] features = preset.GetAllFeatures();

            EditorGUILayout.BeginHorizontal();

            GUILayoutOption[] buttons =
            {
                GUILayout.Height(EditorGUIUtility.singleLineHeight)
            };

            if (GUILayout.Button("Load Preset", buttons))
            {
                for (int i = 0; i < features.Length; i++)
                {
                    features[i].UpdateProperties(properties);
                }
            }
            if (GUILayout.Button("Save Preset", buttons))
            {
                for (int i = 0; i < features.Length; i++)
                {
                    features[i].SaveProperties(properties);
                }

                EditorUtility.SetDirty(preset);
            }
            EditorGUILayout.EndHorizontal();

            if (moduleTitle == null)
            {
                moduleTitle = new GUIStyle("ShurikenModuleTitle")
                {
                    fontSize = 12,
                    font = EditorStyles.boldLabel.font,
                    border = new RectOffset(12, 7, 10, 6),
                    fixedHeight = 22,
                    contentOffset = new Vector2(20f, -2f)
                };
            }

            MaterialProperty mainColorProp = FindProperty("_BaseColor", properties);
            MaterialProperty mainTextureProp = FindProperty("_BaseMap", properties);
            MaterialProperty normalMapProp = FindProperty("_NormalMap", properties);
            MaterialProperty aplhaClippingThreshold = FindProperty("_AplhaClippingThreshold", properties);

            Rect mainSettingsRect = GUILayoutUtility.GetRect(16f, 22f, moduleTitle);
            GUI.Box(mainSettingsRect, "Main Settings", moduleTitle);

            GUILayout.Space(7.5f);

            EditorGUI.indentLevel++;

            materialEditor.ColorProperty(mainColorProp, "Tint Color");
            materialEditor.TextureProperty(mainTextureProp, "Albedo");
            materialEditor.TextureProperty(normalMapProp, "Normal");

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Aplha Clipping Threshold");
            aplhaClippingThreshold.floatValue = EditorGUILayout.Slider(aplhaClippingThreshold.floatValue, 0f, 1f);
            EditorGUILayout.EndHorizontal();

            EditorGUI.indentLevel--;
            GUILayout.Space(7.5f);

            Rect featuresHeaderRect = GUILayoutUtility.GetRect(16f, 22f, moduleTitle);
            GUI.Box(featuresHeaderRect, "Features", moduleTitle);

            GUILayout.Space(7.5f);

            for (int i = 0; i < features.Length; i++)
            {
                DrawFeatureContent(features[i], materialEditor, properties);
            }
        }

        private void DrawFeatureContent(ShaderFeature feature, MaterialEditor materialEditor, MaterialProperty[] properties)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();

            GUILayout.Space(15);

            Rect r = GUILayoutUtility.GetRect(1, EditorGUIUtility.singleLineHeight);
            feature.foldout = EditorGUI.Foldout(r, feature.foldout, feature.DisplayName, true);

            bool enabled = EditorGUILayout.Toggle(feature.IsEnabled(properties), GUILayout.Width(16));

            GUILayout.Space(5);

            EditorGUILayout.EndHorizontal();

            GUILayout.Space(5);

            if (enabled) feature.Enable(properties);
            else feature.Disable(properties);

            if (feature.foldout)
            {
                EditorGUI.indentLevel++;

                feature.DrawContent(materialEditor, properties);

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
            GUILayout.Space(4);
        }
    }
}