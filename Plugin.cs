using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace OverlayToggle;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    internal static new ManualLogSource Log;
    private static GameObject toggleObject;
    
    public override void Load()
    {
        Log = base.Log;
        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} loaded");
        
        ClassInjector.RegisterTypeInIl2Cpp<OverlayToggleComponent>();
        
        SceneManager.sceneLoaded += new System.Action<Scene, LoadSceneMode>(OnSceneLoaded);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (toggleObject == null || UnityEngine.Object.FindObjectOfType<OverlayToggleComponent>() == null)
        {
            toggleObject = new GameObject("OverlayToggleController");
            UnityEngine.Object.DontDestroyOnLoad(toggleObject);
            toggleObject.AddComponent<OverlayToggleComponent>();
        }
    }
}

public class OverlayToggleComponent : MonoBehaviour
{
    private bool uiHidden = false;
    private GameObject hudObject;
    private Canvas overlayCanvas;
    private List<MonoBehaviour> cursorScripts = new List<MonoBehaviour>();

    public OverlayToggleComponent(IntPtr ptr) : base(ptr) { }

    private void Start()
    {
        Plugin.Log.LogInfo("Overlay Toggle Mod loaded Press T to toggle UI");
        SceneManager.sceneLoaded += new System.Action<Scene, LoadSceneMode>(OnSceneLoaded);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        hudObject = null;
        overlayCanvas = null;
        cursorScripts.Clear();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            uiHidden = !uiHidden;
            ToggleHUD();
            ToggleCanvas();
            ToggleCursor();
            Plugin.Log.LogInfo($"UI {(uiHidden ? "hidden" : "visible")}");
        }
    }

    private void ToggleHUD()
    {
        if (hudObject == null)
        {
            hudObject = GameObject.Find("__SYSTEM/HUD");
        }
        hudObject?.SetActive(!uiHidden);
    }

    private void ToggleCanvas()
    {
        if (overlayCanvas == null)
        {
            var allCanvases = UnityEngine.Object.FindObjectsOfType<Canvas>();
            foreach (var canvas in allCanvases)
            {
                if (canvas != null && canvas.gameObject.name == "Overlay UI")
                {
                    overlayCanvas = canvas;
                    break;
                }
            }
        }
        if (overlayCanvas != null)
        {
            overlayCanvas.enabled = !uiHidden;
        }
    }

    private void ToggleCursor()
    {
        if (cursorScripts.Count == 0)
        {
            var allBehaviours = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>();
            foreach (var behaviour in allBehaviours)
            {
                if (behaviour == null) continue;
                var typeName = behaviour.GetIl2CppType().Name;
                if (typeName == "CustomCursorRenderer" || 
                    typeName == "CursorSetter" || 
                    typeName == "CursorPositionOverride")
                {
                    cursorScripts.Add(behaviour);
                }
            }
        }
        
        foreach (var script in cursorScripts)
        {
            if (script != null)
            {
                script.enabled = !uiHidden;
            }
        }
    }

    private void OnDestroy()
    {
        SceneManager.remove_sceneLoaded(new System.Action<Scene, LoadSceneMode>(OnSceneLoaded));
    }
}