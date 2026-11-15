// Builds the three MVP scenes and the assets they reference, from code, so nothing is hand-edited in the Editor.
// Run against the open Editor:
//   unity command script run --file AgentScripts/BuildScenes.cs --entry BuildScenes.All --timeout 120
// Re-running rewrites the scenes and keeps the assets (same GUIDs).
using System.Linq;
using CatsDice.Data;
using CatsDice.Presentation.App;
using CatsDice.Presentation.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using VContainer.Unity;

public static class BuildScenes
{
    private const string ScenesFolder = "Assets/_Project/Scenes";
    private const string UiFolder = "Assets/_Project/Presentation/UI";
    private const string PanelSettingsPath = UiFolder + "/PanelSettings.asset";
    private const string ThemePath = UiFolder + "/Theme/DefaultRuntimeTheme.tss";
    private const string RunUxmlPath = UiFolder + "/RunScreen.uxml";
    private const string TitleUxmlPath = UiFolder + "/TitleScreen.uxml";
    private const string CatalogPath = "Assets/_Project/Content/ContentCatalog.asset";
    private const string ServicesProfilePath = "Assets/_Project/Content/ServicesProfile.asset";
    private const string VContainerSettingsPath = "Assets/_Project/Content/VContainerSettings.asset";
    private static readonly Color32 Backdrop = new Color32(30, 31, 38, 255);

    public static string All()
    {
        EditorSceneManager.SaveOpenScenes();
        EnsureFolder(ScenesFolder);

        VContainerSettings vcontainer = EnsureAsset<VContainerSettings>(VContainerSettingsPath);
        vcontainer.DisableScriptModifier = true;
        EditorUtility.SetDirty(vcontainer);
        Preload(vcontainer);

        PanelSettings panel = EnsureAsset<PanelSettings>(PanelSettingsPath);
        panel.themeStyleSheet = Load<ThemeStyleSheet>(ThemePath);
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(360, 640);
        panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
        panel.match = 0f; // width: the common Android panels (720, 1080, 1440 wide) scale the 360 panel by 2, 3 or 4, so pixel art and the pixel font stay whole pixels there; other widths soften until a startup snap to an integer scale exists (follow-up)
        EditorUtility.SetDirty(panel);

        EnsureAsset<ServicesProfile>(ServicesProfilePath);
        AssetDatabase.SaveAssets();

        // Each scene is built in a fresh single scene, and opening one unloads assets nothing references, so every
        // asset a scene points at is loaded after its scene is created and checked before the scene is saved.
        string boot = BuildBoot();
        string meta = BuildMeta();
        string run = BuildRun();
        EditorBuildSettings.scenes = new[] { boot, meta, run }.Select(path => new EditorBuildSettingsScene(path, true)).ToArray();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(boot, OpenSceneMode.Single);
        return $"Scenes written: {boot}, {meta}, {run}. Build settings list them in that order. Panel settings at {PanelSettingsPath}.";
    }

    private static string BuildBoot()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        ServicesProfile services = Load<ServicesProfile>(ServicesProfilePath);
        ContentCatalog catalog = Load<ContentCatalog>(CatalogPath);

        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Backdrop;
        cameraObject.AddComponent<AudioListener>();

        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();

        var rootObject = new GameObject("RootLifetimeScope");
        RootLifetimeScope root = rootObject.AddComponent<RootLifetimeScope>();
        var serialized = new SerializedObject(root);
        serialized.FindProperty("_services").objectReferenceValue = services;
        serialized.FindProperty("_content").objectReferenceValue = catalog;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        Require(serialized.FindProperty("_services").objectReferenceValue, "the root scope's services profile");
        Require(serialized.FindProperty("_content").objectReferenceValue, "the root scope's content catalog");

        return Save(scene, SceneNames.Boot);
    }

    private static string BuildMeta()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AddScreen<TitleScreen>("TitleScreen", TitleUxmlPath, 0);
        new GameObject("MetaLifetimeScope").AddComponent<MetaLifetimeScope>();
        return Save(scene, SceneNames.Meta);
    }

    private static string BuildRun()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        AddScreen<RunScreen>("RunScreen", RunUxmlPath, 1);
        new GameObject("RunLifetimeScope").AddComponent<RunLifetimeScope>();
        return Save(scene, SceneNames.Run);
    }

    private static void AddScreen<TScreen>(string name, string uxmlPath, int sortingOrder)
        where TScreen : MonoBehaviour
    {
        var screenObject = new GameObject(name);
        UIDocument document = screenObject.AddComponent<UIDocument>();
        document.panelSettings = Load<PanelSettings>(PanelSettingsPath);
        document.visualTreeAsset = Load<VisualTreeAsset>(uxmlPath);
        document.sortingOrder = sortingOrder;
        Require(document.panelSettings, $"{name}'s panel settings");
        Require(document.visualTreeAsset, $"{name}'s visual tree");
        TScreen screen = screenObject.AddComponent<TScreen>();
        var serialized = new SerializedObject(screen);
        serialized.FindProperty("_document").objectReferenceValue = document;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Require(Object reference, string what)
    {
        if (reference == null)
        {
            throw new System.InvalidOperationException($"{what} did not survive to the scene; the asset was unloaded before it was referenced.");
        }
    }

    private static string Save(Scene scene, string name)
    {
        string path = $"{ScenesFolder}/{name}.unity";
        if (!EditorSceneManager.SaveScene(scene, path))
        {
            throw new System.InvalidOperationException($"Could not save {path}.");
        }

        return path;
    }

    private static void Preload(Object asset)
    {
        var preloaded = PlayerSettings.GetPreloadedAssets().Where(existing => existing != null && existing.GetType() != asset.GetType()).ToList();
        preloaded.Add(asset);
        PlayerSettings.SetPreloadedAssets(preloaded.ToArray());
    }

    private static void EnsureFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder))
        {
            return;
        }

        string parent = System.IO.Path.GetDirectoryName(folder)?.Replace('\\', '/') ?? "Assets";
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(folder));
    }

    private static TAsset EnsureAsset<TAsset>(string path)
        where TAsset : ScriptableObject
    {
        TAsset existing = AssetDatabase.LoadAssetAtPath<TAsset>(path);
        if (existing != null)
        {
            return existing;
        }

        EnsureFolder(System.IO.Path.GetDirectoryName(path).Replace('\\', '/'));
        var created = ScriptableObject.CreateInstance<TAsset>();
        AssetDatabase.CreateAsset(created, path);
        return created;
    }

    private static TAsset Load<TAsset>(string path)
        where TAsset : Object
    {
        TAsset asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
        if (asset == null)
        {
            throw new System.IO.FileNotFoundException($"No {typeof(TAsset).Name} at {path}.", path);
        }

        return asset;
    }
}
