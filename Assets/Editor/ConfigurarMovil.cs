using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Deja el proyecto listo para móvil. Menú: Herramientas → Configurar móvil.
// Consola: Unity -batchmode -projectPath . -executeMethod ConfigurarMovil.Configurar -quit
public static class ConfigurarMovil
{
    [MenuItem("Herramientas/Configurar móvil")]
    public static void Configurar()
    {
        PlayerSettings.productName = "Marz.IA";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.marzia.juego");
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.marzia.juego");

        // Solo vertical, en los dos sentidos.
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;

        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        AssetDatabase.SaveAssets();
        Debug.Log("[OK] Proyecto configurado para Android en vertical");
    }

    // Menú: Herramientas → Compilar APK. Deja Builds/MarzIA.apk.
    [MenuItem("Herramientas/Compilar APK")]
    public static void CompilarApk()
    {
        Configurar();
        var informe = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, e => e.path),
            locationPathName = "Builds/MarzIA.apk",
            target = BuildTarget.Android,
        });
        bool ok = informe.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
        Debug.Log(ok ? $"[OK] APK creado: Builds/MarzIA.apk ({informe.summary.totalSize / 1048576} MB)" : $"[FALLO] APK: {informe.summary.result}");
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
    }
}
