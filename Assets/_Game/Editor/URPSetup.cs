using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MeoShip.EditorTools
{
    /// <summary>
    /// Creates the URP assets with the 2D Renderer and makes them the project's render pipeline.
    /// Run once from the menu (or with -executeMethod); safe to run again, it reuses existing assets.
    /// </summary>
    public static class URPSetup
    {
        private const string Folder = "Assets/_Game/Settings";
        private const string RendererPath = Folder + "/Renderer2D.asset";
        private const string PipelinePath = Folder + "/URP-2D.asset";

        [MenuItem("MeoShip/Set up URP 2D")]
        public static void Setup()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Game", "Settings");

            var renderer = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                AssetDatabase.CreateAsset(renderer, RendererPath);
                // Fills the default 2D shaders and materials, like Create > Rendering > 2D Renderer does.
                ResourceReloader.ReloadAllNullIn(renderer, "Packages/com.unity.render-pipelines.universal");
                EditorUtility.SetDirty(renderer);
            }

            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                pipeline.supportsHDR = false;     // simple 2D game: no HDR needed, cheaper on phones
                pipeline.msaaSampleCount = 1;
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }

            // GameFx looks this shader up by name at runtime, so the build must keep it.
            AlwaysInclude(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));

            AssetDatabase.SaveAssets();
            Debug.Log("[URPSetup] URP 2D is now the render pipeline: " + PipelinePath);
        }

        private static void AlwaysInclude(Shader shader)
        {
            if (shader == null) { Debug.LogError("[URPSetup] shader not found"); return; }
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
            SerializedProperty list = settings.FindProperty("m_AlwaysIncludedShaders");
            for (int i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == shader) return;
            list.InsertArrayElementAtIndex(list.arraySize);
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = shader;
            settings.ApplyModifiedProperties();
        }
    }
}
