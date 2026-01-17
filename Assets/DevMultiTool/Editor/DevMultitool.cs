

using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditorInternal;
using System.IO;
using System;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Text;
using System.Reflection;

public class DevMultitool : EditorWindow
{
    GameObject prefab;
    GameObject[] prefabs;
    bool randomReplacement;

    // tag changer
    string[] tags;
    int selectedTagIndex = 0;
    int selectedLayerIndex = 0;
    bool changeOnlyObjectsWithColliders = true;
    // lod tweaker
    private List<LODGroup> lodGroups = new List<LODGroup>();
    private float[] lodDistances = new float[5];

    private bool vrDistance = true;
    private bool protectLastLOD = true;
    private float cullingDistance = 500;

    private bool smallerThan = false;
    private bool biggerThan = false;
    private float smallerThanSize;
    private float biggerThanSize;

    private bool useCustomFOV = true;
    private float customFOV = 100.0f;

    private float tweakLodBias = 3.5f;
    // material baker
    public enum TextureSizes { _64 = 64, _128 = 128, _256 = 256, _512 = 512, _1024 = 1024, _2048 = 2048 }
    private Material sourceMaterial;
    private TextureSizes textureSize = TextureSizes._512;
    private Vector2 bakeTiling = new Vector2(1, 1);

    private bool enableGpuInstancing = false;

    // Add an enumeration to represent the shader types
    public enum ShaderType { Standard, Diffuse, VertexLit, DiffuseFast }

    // Add a new field to store the user's shader choice
    private ShaderType selectedShader;

    private Vector2 sourceMaterialTiling = Vector2.one;

    private float brightness = 1f;

    private bool disableAnisotropicFiltering = true;

    private string bakedTexturePath;
    private string bakedMaterialPath;
    //
    bool saveSceneBeforeOperation = false;
    public Material[] MaterialsForBaking;
    // public bool removeoldcolliders;
    public bool disableoldcolliders;
    public bool removemeshfilters;
    public bool removewholeobject;
    public bool destroysource;
    public bool destroysource2;
    public string newname = "ExtractedGameObjects";
    public string newname2 = "ExtractedColliders";
    public string newname3 = "ExtractedLights";
    public string newname4 = "ExtractedAudioSources";
    public LayerMask layer;
    public float LightmapScale;
    float MinimumSize = 0f;
    float MaximumSize = 1f;
    public bool CastShadows = true;
    public Shader newShade;
    public double _lastTime = 0;
    public Texture2D image;
    public string shadername;
    public bool loop = true;
    public bool texton;
    public Mesh meshToSave;
    public LODFadeMode FadeMode;
    public string ReplacingShader = "Shader to replace";
    Vector2 scrollPos;
    // public bool removeoldlights;
    public bool disableoldlights;
    //  public bool removeoldaudio;
    public bool disableoldaudio;
    public bool onlymeshbaker;
    public bool animatedcrossfade;
    public GameObject parentformaterial;

    public bool showHelp = true;


    int toolbarInt = 0;
    string[] toolbarStrings = { "EXTRACT/MOVE/SORT", "ENABLE/DISABLE", "VARIOUS", "MATERIAL BAKER", "LOD TWEAKER", "REPLACE WITH PREFAB", "LAYER/TAG CHANGER", "ANALYZERS", "MESH TOOLS" };
    private const string FadeModeFieldName = "fadeMode";
    // private SerializedProperty fadeModeProperty = null;

    List<GameObject> createdGameObjects = new List<GameObject>();
    List<KeyValuePair<Renderer, bool>> rendererStates = new List<KeyValuePair<Renderer, bool>>();

    List<GameObject> movedGameObjects = new List<GameObject>();
    List<Transform> originalParents = new List<Transform>();

    List<GameObject> clonedColliders = new List<GameObject>();
    List<Collider> modifiedColliders = new List<Collider>();
    List<bool> originalColliderStates = new List<bool>();

    List<GameObject> clonedLights = new List<GameObject>();
    List<Light> modifiedLights = new List<Light>();
    List<bool> originalLightStates = new List<bool>();

    List<GameObject> clonedAudioSources = new List<GameObject>();
    List<AudioSource> modifiedAudioSources = new List<AudioSource>();
    List<bool> originalAudioSourceStates = new List<bool>();

    List<Renderer> modifiedRenderersEnable = new List<Renderer>();
    List<bool> originalRendererStatesEnable = new List<bool>();

    List<Renderer> modifiedRenderersDisable = new List<Renderer>();
    List<bool> originalRendererStatesDisable = new List<bool>();
    List<Collider> modifiedCollidersEnable = new List<Collider>();
    List<bool> originalColliderStatesEnable = new List<bool>();

    List<Collider> modifiedCollidersDisable = new List<Collider>();
    List<bool> originalColliderStatesDisable = new List<bool>();

    List<Light> modifiedLightsEnable = new List<Light>();
    List<bool> originalLightStatesEnable = new List<bool>();

    List<GameObject> objectsWithAddedColliders = new List<GameObject>();
    List<Collider> addedColliders = new List<Collider>();

    List<LODGroup> modifiedLODGroups = new List<LODGroup>();
    List<LODFadeMode> originalLODFadeModes = new List<LODFadeMode>();
    List<bool> originalAnimateCrossFadingStates = new List<bool>();

    Dictionary<GameObject, Mesh> originalMeshes = new Dictionary<GameObject, Mesh>();

    private Dictionary<Light, LightmapBakeType> originalLightBakeTypes = new Dictionary<Light, LightmapBakeType>();
    private Dictionary<Renderer, float> originalLightmapScales = new Dictionary<Renderer, float>();
    private Dictionary<Renderer, UnityEngine.Rendering.ShadowCastingMode> originalShadowCastingModes = new Dictionary<Renderer, UnityEngine.Rendering.ShadowCastingMode>();

    private Dictionary<GameObject, (GameObject, Transform, int)> previousStates;

    //Dictionary<Transform, Transform> originalParents2 = new Dictionary<Transform, Transform>();


    private bool unpackPrefabs = false;
    private bool ignoreLODGroupRenderers = true;

    private bool separateSubmeshes = false;

    string selectedFolderPath = "DevMultiTool/SavedMeshes";

    public Terrain _terrain;

    public List<GameObject> trees;

    private bool disableTerrainTrees = false;

    bool removeFromLODGroup = false;

    int selectedLODLevel = 0;

    private Type searchType;
    private UnityEngine.Object selectedComponent;
    private List<Component> modifiedComponentsEnable = new List<Component>();
    private List<bool> originalComponentStatesEnable = new List<bool>();
    private List<Component> modifiedComponentsDisable = new List<Component>();
    private List<bool> originalComponentStatesDisable = new List<bool>();

    private Dictionary<string, Material> bakedMaterialCache = new Dictionary<string, Material>();

    // Add a new enum for LOD levels
    private enum LODLevels { LOD0, LOD1, LOD2, LOD3, LOD4, LOD5 }
    private LODLevels selectedLODLevel2 = LODLevels.LOD0;

    bool useExistingParent = false;


    [MenuItem("Tools/DevMultitool")]

    public static void ShowWindow()
    {
        GetWindow<DevMultitool>(false, "Dev Multitool", true);

    }
    private void OnEnable()
    {
        tags = UnityEditorInternal.InternalEditorUtility.tags;
    }


    public static readonly string Symbols = "WARDUST_MODDING";
    public static readonly string[] Symbols2 = new string[] { "WARDUST_MODDING" };

    private void UpdateTilingFromSource()
    {
        Vector2 sourceTiling = sourceMaterial.GetTextureScale("_MainTex");
        bakeTiling.x = 1f / sourceTiling.x;
        bakeTiling.y = 1f / sourceTiling.y;
    }
    private void UpdateTilingFromNewEntry()
    {
        bakeTiling.x = 1f / sourceMaterialTiling.x;
        bakeTiling.y = 1f / sourceMaterialTiling.y;
    }

    private List<GameObject> FindObjectsWithMaterial(Material material)
    {
        List<GameObject> objectsWithMaterial = new List<GameObject>();
        Renderer[] renderers = GameObject.FindObjectsOfType<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            if (renderer.sharedMaterial == material)
            {
                objectsWithMaterial.Add(renderer.gameObject);
            }
        }

        return objectsWithMaterial;
    }
    private static Texture2D darkTexture;
    private static Texture2D activeTexture;
    private static Texture2D selectedTexture;

    public int cachedToolbar = 0;

    [Obsolete]
    private void OnGUI()
    {
        //fadeModeProperty = serializedObject.FindProperty(FadeModeFieldName);
        if (image == null)
            image = Resources.Load("DevToolLogo", typeof(Texture2D)) as Texture2D;
        GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.padding = new RectOffset(10, 10, 10, 10);
        float aspectRatio = (float)image.width / image.height;
        int maxWidth = Mathf.RoundToInt(EditorGUIUtility.currentViewWidth);
        int height = Mathf.Min(Mathf.RoundToInt(maxWidth / aspectRatio), 100);
        EditorGUILayout.BeginVertical(boxStyle);
        GUILayout.Space(10); // add some vertical spacing
        Rect centeredRect = GUILayoutUtility.GetRect(maxWidth, height, GUILayout.ExpandWidth(false));
        centeredRect.center = new Vector2(EditorGUIUtility.currentViewWidth / 2, centeredRect.center.y);
        GUI.DrawTexture(centeredRect, image);
        GUILayout.Space(10); // add some vertical spacing
        EditorGUILayout.EndVertical();
        EditorGUILayout.Space();

        EditorGUILayout.BeginVertical();

        GUILayout.Label("MULTIOBJECT SELECTION SUPPORTED", EditorStyles.boldLabel);
        GUILayout.Label("ver. 0.3 by Roundy", EditorStyles.boldLabel);
        GUIContent saveSceneLabel = new GUIContent("Save scene before each operation");
        saveSceneBeforeOperation = EditorGUILayout.BeginToggleGroup(saveSceneLabel, saveSceneBeforeOperation);
        EditorGUILayout.EndToggleGroup();
        GUIContent showhelpLabel = new GUIContent("Show help boxes");
        showHelp = EditorGUILayout.BeginToggleGroup(showhelpLabel, showHelp);
        EditorGUILayout.EndToggleGroup();
        //   saveSceneBeforeOperation = EditorGUILayout.Toggle("Save scene before each operation", saveSceneBeforeOperation);
        // showHelp = EditorGUILayout.Toggle("Show help boxes", showHelp);

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space();

        int maxButtonsPerRow = 3;
        int numRows = Mathf.CeilToInt((float)toolbarStrings.Length / maxButtonsPerRow);
        // Define the boldButtonStyle
        GUIStyle boldButtonStyle = new GUIStyle(EditorStyles.toolbarButton);
        boldButtonStyle.fontStyle = FontStyle.Bold;
        boldButtonStyle.fontSize = 9;
        boldButtonStyle.stretchWidth = true;
        boldButtonStyle.fixedWidth = maxWidth / maxButtonsPerRow;
        boldButtonStyle.fixedHeight = 20;

        // Create a dark texture for the button background

        if (darkTexture == null)
        {
            darkTexture = new Texture2D(1, 1);
            darkTexture.SetPixel(0, 0, new Color(0.3f, 0.3f, 0.3f));
            darkTexture.Apply();
        }

        // Create and cache active texture
        if (activeTexture == null)
        {
            activeTexture = new Texture2D(1, 1);
            activeTexture.SetPixel(0, 0, new Color(0.5f, 0.5f, 0.5f));
            activeTexture.Apply();
        }

        // Create and cache selected texture
        if (selectedTexture == null)
        {
            selectedTexture = new Texture2D(1, 1);
            selectedTexture.SetPixel(0, 0, new Color(0.7f, 0.7f, 0.7f));
            selectedTexture.Apply();
        }

        // Set the normal and hover background properties to the dark texture
        boldButtonStyle.normal.background = darkTexture;
        boldButtonStyle.hover.background = darkTexture;



        // Set the active and onActive background properties to the active texture
        boldButtonStyle.active.background = activeTexture;
        boldButtonStyle.onActive.background = activeTexture;



        // Set the onNormal and onHover background properties to the selected texture
        boldButtonStyle.onNormal.background = selectedTexture;
        boldButtonStyle.onHover.background = selectedTexture;
        // Reapply custom button style
        boldButtonStyle.fixedWidth = maxWidth / maxButtonsPerRow;

        EditorGUILayout.BeginVertical(EditorStyles.toolbar, GUILayout.ExpandWidth(true));

        // Custom layout function to add a gap and line between rows in the selection grid
        int index = 0;
        for (int row = 0; row < numRows; row++)
        {
            EditorGUILayout.BeginHorizontal();
            for (int col = 0; col < maxButtonsPerRow; col++)
            {
                if (index >= toolbarStrings.Length)
                {
                    break;
                }

                bool isButtonSelected = (toolbarInt == index);
                if (GUILayout.Toggle(isButtonSelected, toolbarStrings[index], boldButtonStyle, GUILayout.ExpandWidth(true)))
                {

                    toolbarInt = index;

                }
                index++;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(5);
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(80);
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, false, false);



        switch (toolbarInt)
        {
            case 0:


                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.Space();
                if (showHelp)
                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and extract only ones with renderers. Also it will put them into the new parent object with name provided below", MessageType.Info);

                newname = EditorGUILayout.TextField("Parent name: ", newname);
                destroysource = EditorGUILayout.Toggle("Disable source renderer?", destroysource);

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("EXTRACT (CLONE) GAMEOBJECTS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    createdGameObjects.Clear();
                    rendererStates.Clear();

                    float amount = 0;
                    float amount2 = 0;

                    GameObject parent = new GameObject(newname);
                    createdGameObjects.Add(parent);

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        Renderer[] renderersInChildren = go2.GetComponentsInChildren<Renderer>();

                        foreach (Renderer renderer in renderersInChildren)
                        {
                            if (renderer.enabled)
                            {
                                GameObject found = renderer.gameObject;
                                GameObject go = Instantiate(found, found.transform.position, found.transform.rotation) as GameObject;
                                createdGameObjects.Add(go);

                                string goname = found.name;
                                go.name = goname;
                                go.transform.parent = parent.gameObject.transform;
                                amount++;

                                Renderer[] childRenderers = go.GetComponentsInChildren<Renderer>();
                                foreach (Renderer childRenderer in childRenderers)
                                {
                                    if (childRenderer.gameObject != go)
                                    {
                                        DestroyImmediate(childRenderer.gameObject);
                                    }
                                }

                                if (destroysource)
                                {
                                    rendererStates.Add(new KeyValuePair<Renderer, bool>(renderer, renderer.enabled));
                                    renderer.enabled = false;
                                    amount2++;
                                }
                            }
                        }
                    }

                    Debug.LogWarning(amount + " gameobjects cloned");
                    Debug.LogWarning(amount2 + " renderers disabled");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    foreach (GameObject go in createdGameObjects)
                    {
                        DestroyImmediate(go);
                    }

                    foreach (KeyValuePair<Renderer, bool> rendererState in rendererStates)
                    {
                        Renderer renderer = rendererState.Key;
                        bool initialState = rendererState.Value;
                        renderer.enabled = initialState;
                    }

                    createdGameObjects.Clear();
                    rendererStates.Clear();

                    Debug.LogWarning("All changes undone");
                }
                GUILayout.EndHorizontal();


                EditorGUILayout.EndVertical();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.Space();
                if (showHelp)
                    EditorGUILayout.HelpBox("It will move all game objects (included parent) to new parent. The difference between this one and one above is that it moves all objects and not clone it (keep lightmap)", MessageType.Info);
                newname = EditorGUILayout.TextField("Parent name: ", newname);

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("EXTRACT (MOVE) GAMEOBJECTS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    movedGameObjects.Clear();
                    originalParents.Clear();

                    float amount = 0;

                    GameObject parent = new GameObject(newname);
                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child2 in go2.GetComponentsInChildren<Transform>())
                        {
                            if (child2.GetComponentsInChildren<Transform>() != null)
                            {
                                movedGameObjects.Add(child2.gameObject);
                                originalParents.Add(child2.parent);

                                child2.transform.parent = parent.gameObject.transform;
                                amount++;
                            }
                        }
                    }

                    Debug.LogWarning(amount + " gameobjects transfered");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < movedGameObjects.Count; i++)
                    {
                        GameObject movedGameObject = movedGameObjects[i];
                        Transform originalParent = originalParents[i];

                        movedGameObject.transform.parent = originalParent;
                    }

                    movedGameObjects.Clear();
                    originalParents.Clear();

                    Debug.LogWarning("All move changes undone");
                }

                GUILayout.EndHorizontal();

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("Extracts all colliders from selected gameobject(s) and its children. Creates new Parent to store them and it sets their layer to user defined. Optionally: disable old colliders from sources", MessageType.Info);
                //  removeoldcolliders = EditorGUILayout.Toggle("Remove old colliders?", removeoldcolliders);
                disableoldcolliders = EditorGUILayout.Toggle("Disable old colliders?", disableoldcolliders);
                layer = EditorGUILayout.LayerField("Layer for new colldiers:", layer);
                newname2 = EditorGUILayout.TextField("Parent name: ", newname2);
                GUILayout.BeginHorizontal();

                if (GUILayout.Button("EXTRACT (CLONE) COLLIDERS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    clonedColliders.Clear();
                    modifiedColliders.Clear();
                    originalColliderStates.Clear();

                    float amount = 0;
                    GameObject parent = new GameObject();
                    parent.name = newname2;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            foreach (var collider in child.gameObject.GetComponents<Collider>())
                            {
                                amount++;
                                string goname = collider.transform.gameObject.name;
                                GameObject obj = new GameObject(goname + " Collider");
                                clonedColliders.Add(obj);

                                obj.layer = layer;
                                obj.transform.parent = parent.transform;
                                obj.transform.position = collider.transform.position;
                                obj.transform.rotation = collider.transform.rotation;
                                obj.transform.localScale = collider.transform.lossyScale;

                                ComponentUtility.CopyComponent(collider);
                                ComponentUtility.PasteComponentAsNew(obj);

                                if (disableoldcolliders)
                                {
                                    originalColliderStates.Add(collider.enabled);
                                    modifiedColliders.Add(collider);
                                    collider.enabled = false;
                                }

                                // if (removeoldcolliders)
                                // {
                                //     originalColliderStates.Add(true);
                                //     modifiedColliders.Add(collider);
                                //     DestroyImmediate(collider);
                                // }
                            }
                        }
                    }

                    Debug.LogWarning(amount + " colliders cloned");

                    // if (removeoldcolliders)
                    // {
                    //     Debug.LogWarning(amount + " old colliders removed");
                    // }

                    if (disableoldcolliders)
                    {
                        Debug.LogWarning(amount + " old colliders disabled");
                    }
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    foreach (GameObject obj in clonedColliders)
                    {
                        DestroyImmediate(obj);
                    }

                    for (int i = 0; i < modifiedColliders.Count; i++)
                    {
                        Collider collider = modifiedColliders[i];
                        bool originalState = originalColliderStates[i];

                        if (collider != null)
                        {
                            collider.enabled = originalState;
                        }
                    }

                    clonedColliders.Clear();
                    modifiedColliders.Clear();
                    originalColliderStates.Clear();

                    Debug.LogWarning("All collider changes undone");

                }

                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("Extracts all lights from selected gameobject(s) and its children. Creates new Parent to store them. If baked, needs rebaking. Optionally: disables old lights from sources", MessageType.Info);
                //removeoldlights = EditorGUILayout.Toggle("Remove old lights?", removeoldlights);
                disableoldlights = EditorGUILayout.Toggle("Disable old lights?", disableoldlights);

                newname3 = EditorGUILayout.TextField("Parent name: ", newname3);
                GUILayout.BeginHorizontal();

                if (GUILayout.Button("EXTRACT (CLONE) LIGHTS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    clonedLights.Clear();
                    modifiedLights.Clear();
                    originalLightStates.Clear();

                    float amount = 0;
                    GameObject parent = new GameObject();
                    parent.name = newname3;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            foreach (var light in child.gameObject.GetComponents<Light>())
                            {
                                amount++;
                                string goname = light.transform.gameObject.name;
                                GameObject obj = new GameObject(goname + " Light");
                                clonedLights.Add(obj);

                                obj.transform.parent = parent.transform;
                                obj.transform.position = light.transform.position;
                                obj.transform.rotation = light.transform.rotation;
                                obj.transform.localScale = light.transform.lossyScale;

                                ComponentUtility.CopyComponent(light);
                                ComponentUtility.PasteComponentAsNew(obj);

                                if (disableoldlights)
                                {
                                    originalLightStates.Add(light.enabled);
                                    modifiedLights.Add(light);
                                    light.enabled = false;
                                }
                            }
                        }
                    }

                    Debug.LogWarning(amount + " lights cloned");

                    if (disableoldlights)
                    {
                        Debug.LogWarning(amount + " old lights disabled");
                    }
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    foreach (GameObject obj in clonedLights)
                    {
                        DestroyImmediate(obj);
                    }

                    for (int i = 0; i < modifiedLights.Count; i++)
                    {
                        Light light = modifiedLights[i];
                        bool originalState = originalLightStates[i];

                        if (light != null)
                        {
                            light.enabled = originalState;
                        }
                    }

                    clonedLights.Clear();
                    modifiedLights.Clear();
                    originalLightStates.Clear();

                    Debug.LogWarning("All light changes undone");
                }

                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();


                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("Extracts all audio sources from selected gameobject(s) and its children. Creates new Parent to store them. Optionally: disables old audio sources from source game objects", MessageType.Info);
                //  removeoldaudio = EditorGUILayout.Toggle("Remove old audio sources?", removeoldaudio);
                disableoldaudio = EditorGUILayout.Toggle("Disable old audio sources?", disableoldaudio);

                newname4 = EditorGUILayout.TextField("Parent name :", newname4);
                GUILayout.BeginHorizontal();

                if (GUILayout.Button("EXTRACT (CLONE) AUDIO SOURCES", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    clonedAudioSources.Clear();
                    modifiedAudioSources.Clear();
                    originalAudioSourceStates.Clear();

                    float amount = 0;
                    GameObject parent = new GameObject();
                    parent.name = newname4;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            foreach (var audioSource in child.gameObject.GetComponents<AudioSource>())
                            {
                                amount++;
                                string goname = audioSource.transform.gameObject.name;
                                GameObject obj = new GameObject(goname + " AudioSource");
                                clonedAudioSources.Add(obj);

                                obj.transform.parent = parent.transform;
                                obj.transform.position = audioSource.transform.position;
                                obj.transform.rotation = audioSource.transform.rotation;
                                obj.transform.localScale = audioSource.transform.lossyScale;

                                ComponentUtility.CopyComponent(audioSource);
                                ComponentUtility.PasteComponentAsNew(obj);

                                if (disableoldaudio)
                                {
                                    originalAudioSourceStates.Add(audioSource.enabled);
                                    modifiedAudioSources.Add(audioSource);
                                    audioSource.enabled = false;
                                }
                            }
                        }
                    }

                    Debug.LogWarning(amount + " audio sources cloned");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    foreach (GameObject obj in clonedAudioSources)
                    {
                        DestroyImmediate(obj);
                    }

                    for (int i = 0; i < modifiedAudioSources.Count; i++)
                    {
                        AudioSource audioSource = modifiedAudioSources[i];
                        bool originalState = originalAudioSourceStates[i];

                        if (audioSource != null)
                        {
                            audioSource.enabled = originalState;
                        }
                    }

                    clonedAudioSources.Clear();
                    modifiedAudioSources.Clear();
                    originalAudioSourceStates.Clear();

                    Debug.LogWarning("All audio source changes undone");
                }

                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                // EditorGUILayout.BeginVertical(EditorStyles.helpBox);




                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and extract only ones with renderers. Also it will sort them by material and put them into parent with material name. Only game objects with renderer enabled will be extracted. If an object has more than one material, then it will be transferred to a separate parent. Use MeshKit tool for example to extract submeshes to separate game objects.", MessageType.Info);
                Color col = GUI.contentColor;
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col;
                //newname = EditorGUILayout.TextField(newname);
                //   destroysource2 = EditorGUILayout.Toggle("Disable source renderer?", destroysource2);
                EditorGUILayout.BeginHorizontal();
                unpackPrefabs = EditorGUILayout.Toggle(unpackPrefabs, GUILayout.Width(15));
                EditorGUILayout.LabelField("Unpack Prefabs");
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                ignoreLODGroupRenderers = EditorGUILayout.Toggle(ignoreLODGroupRenderers, GUILayout.Width(15));
                EditorGUILayout.LabelField("Ignore objects with LOD group");
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                separateSubmeshes = EditorGUILayout.Toggle(separateSubmeshes, GUILayout.Width(15));
                EditorGUILayout.LabelField("Separate Submeshes");
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                removeFromLODGroup = EditorGUILayout.Toggle(removeFromLODGroup, GUILayout.Width(15));
                EditorGUILayout.LabelField("Remove from source LOD group");
                EditorGUILayout.EndHorizontal();

                if (GUILayout.Button("SORT BY MATERIAL", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    //  int sortedMaterialsIndex = 1;
                    string sortedMaterialsName = "SortedMaterials";
                    GameObject sortedMaterialsParent = GameObject.Find(sortedMaterialsName);
                    Dictionary<string, Transform> materialParents = new Dictionary<string, Transform>();

                    if (sortedMaterialsParent == null)
                    {
                        sortedMaterialsParent = new GameObject(sortedMaterialsName);
                    }



                    // while (sortedMaterialsParent != null)
                    // {
                    //     sortedMaterialsName = "SortedMaterials" + sortedMaterialsIndex;
                    //     sortedMaterialsParent = GameObject.Find(sortedMaterialsName);
                    //     sortedMaterialsIndex++;
                    // }

                    //  sortedMaterialsParent = new GameObject(sortedMaterialsName);

                    foreach (GameObject go in Selection.gameObjects)
                    {
                        Renderer[] renderers = go.GetComponentsInChildren<Renderer>()
                            .Where(r => r.enabled
                                && r.gameObject.GetComponent<MeshRenderer>() != null
                                && (!PrefabUtility.IsPartOfAnyPrefab(r.gameObject) || unpackPrefabs)
                                && (!ignoreLODGroupRenderers || r.GetComponentInParent<LODGroup>() == null))
                            .ToArray();

                        if (renderers.Length > 0)
                        {
                            System.Array.Sort(renderers, (a, b) => a.sharedMaterial.name.CompareTo(b.sharedMaterial.name));
                            Transform parent = null;

                            foreach (Renderer renderer in renderers)
                            {
                                // Unpack nested prefab if necessary
                                if (unpackPrefabs)
                                {
                                    UnpackNestedPrefab(renderer.gameObject);
                                }

                                if (removeFromLODGroup && !ignoreLODGroupRenderers)
                                {
                                    LODGroup lodGroup = renderer.GetComponentInParent<LODGroup>();
                                    if (lodGroup != null)
                                    {
                                        RemoveRendererFromLODGroup(renderer, lodGroup);
                                    }
                                }

                                MeshFilter originalMeshFilter = renderer.GetComponent<MeshFilter>();
                                MeshRenderer originalMeshRenderer = renderer.GetComponent<MeshRenderer>();

                                if (separateSubmeshes && originalMeshRenderer.sharedMaterials.Length > 1)
                                {
                                    // Iterate through submeshes and separate them if there is more than one submesh
                                    for (int i = 0; i < originalMeshRenderer.sharedMaterials.Length; i++)
                                    {
                                        Material material = originalMeshRenderer.sharedMaterials[i];
                                        string materialName = material.name;

                                        if (!materialParents.ContainsKey(materialName))
                                        {
                                            parent = sortedMaterialsParent.transform.Find(materialName);
                                            if (parent == null)
                                            {
                                                parent = new GameObject(materialName).transform;
                                                parent.SetParent(sortedMaterialsParent.transform, false);
                                            }
                                            materialParents[materialName] = parent;
                                        }

                                        // Create a new game object and copy the needed components and properties
                                        GameObject newGO = new GameObject(renderer.gameObject.name + "_Submesh_" + i);
                                        newGO.transform.position = renderer.transform.position;
                                        newGO.transform.rotation = renderer.transform.rotation;
                                        newGO.transform.localScale = renderer.transform.localScale;

                                        MeshFilter newMeshFilter = newGO.AddComponent<MeshFilter>();
                                        MeshRenderer newMeshRenderer = newGO.AddComponent<MeshRenderer>();

                                        // Split the submesh
                                        Mesh newMesh = (Mesh)UnityEngine.Object.Instantiate(originalMeshFilter.sharedMesh);
                                        newMesh.SetTriangles(originalMeshFilter.sharedMesh.GetTriangles(i), 0);
                                        newMesh.subMeshCount = 1;
                                        newMesh.RecalculateBounds();
                                        newMesh.RecalculateNormals();
                                        newMeshFilter.sharedMesh = newMesh;
                                        newMeshRenderer.sharedMaterials = new Material[] { material };

                                        newGO.transform.SetParent(materialParents[materialName], true);

                                        Debug.Log("Submesh " + i + " of " + renderer.gameObject.name + " has been separated. Source renderer has been disabled.");
                                    }
                                    originalMeshRenderer.enabled = false;

                                }
                                else
                                {
                                    string materialName = renderer.sharedMaterial.name;
                                    if (!materialParents.ContainsKey(materialName))
                                    {
                                        parent = sortedMaterialsParent.transform.Find(materialName);
                                        if (parent == null)
                                        {
                                            parent = new GameObject(materialName).transform;
                                            parent.SetParent(sortedMaterialsParent.transform, false);
                                        }
                                        materialParents[materialName] = parent;
                                    }

                                    if (!PrefabUtility.IsPartOfPrefabInstance(renderer.transform))
                                    {
                                        renderer.transform.SetParent(materialParents[materialName], true);
                                    }
                                }
                            }
                        }
                    }
                }



                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                if (showHelp)
                    EditorGUILayout.HelpBox("It will extract (clone) selected LOD level objects from all lod groups found in selection. If LOD group doesn't have selected LOD level, then it will clone the next one up.", MessageType.Info);
                EditorGUILayout.Space();



                selectedLODLevel = EditorGUILayout.Popup("LOD Level to Clone", selectedLODLevel, new string[] { "LOD0", "LOD1", "LOD2", "LOD3", "LOD4", "LOD5" });
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col;
                // Add this button in your OnGUI() method
                if (GUILayout.Button("CLONE FROM LOD LEVEL", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    CloneFromSelectedLODLevel();
                }
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("It will look for prefabs inside selected game object and sort them together by type.", MessageType.Info);
                EditorGUILayout.Space();
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col;
                if (GUILayout.Button("SORT PREFABS", GUILayout.Width(230), GUILayout.Height(20)))
                {

                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    string sortedPrefabsName = "SortedPrefabs";
                    GameObject sortedPrefabsParent = new GameObject(sortedPrefabsName);

                    Dictionary<string, Transform> prefabParents = new Dictionary<string, Transform>();

                    foreach (GameObject go in Selection.gameObjects)
                    {
                        foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
                        {
                            if (PrefabUtility.IsPartOfNonAssetPrefabInstance(t.gameObject) && !PrefabUtility.IsPartOfPrefabInstance(t.parent?.gameObject))
                            {
                                GameObject sourcePrefab = (GameObject)PrefabUtility.GetCorrespondingObjectFromSource(t.gameObject);
                                if (sourcePrefab != null)
                                {
                                    string prefabName = sourcePrefab.name;
                                    if (!prefabParents.ContainsKey(prefabName))
                                    {
                                        Transform newParent = new GameObject(prefabName).transform;
                                        newParent.SetParent(sortedPrefabsParent.transform, false);
                                        prefabParents.Add(prefabName, newParent);
                                    }

                                    t.SetParent(prefabParents[prefabName], true);
                                }
                            }
                        }
                    }
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("It will look for active GameObjects in your selection and sort them together if they have the same mesh and material. It ignores prefab instances", MessageType.Info);
                EditorGUILayout.Space();
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col;

                useExistingParent = EditorGUILayout.ToggleLeft("Use Existing Parent", useExistingParent);

                if (GUILayout.Button("SORT GAMEOBJECTS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            return;
                        }
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    string sortedGameObjectsName = "SortedGameObjects";
                    GameObject sortedGameObjectsParent = new GameObject(sortedGameObjectsName);

                    Dictionary<string, Transform> meshMaterialParents = new Dictionary<string, Transform>();

                    foreach (GameObject go in Selection.gameObjects)
                    {
                        foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
                        {
                            if (!PrefabUtility.IsPartOfPrefabInstance(t.gameObject))
                            {
                                MeshFilter mf = t.GetComponent<MeshFilter>();
                                Renderer renderer = t.GetComponent<Renderer>();

                                if (mf != null && renderer != null)
                                {
                                    string meshName = mf.sharedMesh.name;
                                    string materialName = renderer.sharedMaterial.name;
                                    string combinedKey = meshName + "-" + materialName;

                                    if (!meshMaterialParents.ContainsKey(combinedKey))
                                    {
                                        Transform newParent;
                                        if (useExistingParent)
                                        {
                                            newParent = new GameObject(meshName).transform;
                                            newParent.SetParent(t.parent, false);
                                        }
                                        else
                                        {
                                            newParent = new GameObject(combinedKey).transform;
                                            newParent.SetParent(sortedGameObjectsParent.transform, false);
                                        }
                                        meshMaterialParents.Add(combinedKey, newParent);
                                    }

                                    t.SetParent(meshMaterialParents[combinedKey], true);
                                }
                            }
                        }
                    }
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("Extract (convert) terrain trees to scene game objects.", MessageType.Info);
                _terrain = (Terrain)EditorGUILayout.ObjectField(_terrain, typeof(Terrain), true);
                disableTerrainTrees = EditorGUILayout.Toggle("Disable terrain trees? (draw distance 0)", disableTerrainTrees);
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col;
                GUILayout.BeginHorizontal();

                if (GUILayout.Button("EXTRACT TREES", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    ExportTrees();
                    if (disableTerrainTrees && _terrain != null)
                    {
                        _terrain.treeDistance = 0;
                    }
                }
                if (GUILayout.Button("CLEAR GENERATED TREES", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    Clear();
                }
                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                //  EditorGUILayout.EndVertical();

                break;

            case 1:
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Search for Script", EditorStyles.boldLabel);

                selectedComponent = EditorGUILayout.ObjectField("Component", selectedComponent, typeof(MonoScript), false);

                if (selectedComponent != null)
                {
                    MonoScript script = (MonoScript)selectedComponent;
                    searchType = script.GetClass();
                    EditorGUILayout.LabelField("Component Type: " + searchType.Name);
                }
                else
                {
                    searchType = null;
                    EditorGUILayout.LabelField("Component Type: None");
                }

                if (searchType != null)
                {
                    EditorGUILayout.Space();
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);



                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    if (showHelp)
                        EditorGUILayout.HelpBox("It will dig in selected game object(s) and add script to all game objects that don't have it (in children also).", MessageType.Info);

                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("ENABLE SCRIPTS", GUILayout.Width(230), GUILayout.Height(20)))
                    {
                        ModifyComponents(true);
                    }

                    if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                    {
                        UndoEnableComponents();
                    }

                    GUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.Space();
                    EditorGUILayout.Space();
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                    if (showHelp)
                        EditorGUILayout.HelpBox("It will dig in selected game object(s) and disable active scripts (in children also).", MessageType.Info);

                    GUILayout.BeginHorizontal();


                    if (GUILayout.Button("DISABLE SCRIPTS", GUILayout.Width(230), GUILayout.Height(20)))
                    {
                        ModifyComponents(false);
                    }

                    if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                    {
                        UndoDisableComponents();
                    }

                    GUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.Space();
                }
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and enable not active renderers (in children also).", MessageType.Info);

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("ENABLE RENDERERS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    modifiedRenderersEnable.Clear();
                    originalRendererStatesEnable.Clear();

                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            Renderer renderer = child.gameObject.GetComponent<Renderer>();
                            if (renderer != null)
                            {
                                if (!renderer.enabled)
                                {
                                    modifiedRenderersEnable.Add(renderer);
                                    originalRendererStatesEnable.Add(renderer.enabled);
                                    renderer.enabled = true;
                                    amount++;
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " renderers enabled");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < modifiedRenderersEnable.Count; i++)
                    {
                        Renderer renderer = modifiedRenderersEnable[i];
                        bool originalState = originalRendererStatesEnable[i];

                        if (renderer != null)
                        {
                            renderer.enabled = originalState;
                        }
                    }

                    modifiedRenderersEnable.Clear();
                    originalRendererStatesEnable.Clear();

                    Debug.LogWarning("Enabled renderers changes undone");
                }

                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and disable active renderers (in children also).", MessageType.Info);

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("DISABLE RENDERERS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    modifiedRenderersDisable.Clear();
                    originalRendererStatesDisable.Clear();

                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            Renderer renderer = child.gameObject.GetComponent<Renderer>();
                            if (renderer != null)
                            {
                                if (renderer.enabled)
                                {
                                    modifiedRenderersDisable.Add(renderer);
                                    originalRendererStatesDisable.Add(renderer.enabled);
                                    renderer.enabled = false;
                                    amount++;
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " renderers disabled");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < modifiedRenderersDisable.Count; i++)
                    {
                        Renderer renderer = modifiedRenderersDisable[i];
                        bool originalState = originalRendererStatesDisable[i];

                        if (renderer != null)
                        {
                            renderer.enabled = originalState;
                        }
                    }

                    modifiedRenderersDisable.Clear();
                    originalRendererStatesDisable.Clear();

                    Debug.LogWarning("Disabled renderers changes undone");
                }

                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and enable not active colliders (in children also).", MessageType.Info);

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("ENABLE COLLIDERS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    modifiedCollidersEnable.Clear();
                    originalColliderStatesEnable.Clear();

                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            Collider collider = child.gameObject.GetComponent<Collider>();
                            if (collider != null)
                            {
                                if (!collider.enabled)
                                {
                                    modifiedCollidersEnable.Add(collider);
                                    originalColliderStatesEnable.Add(collider.enabled);
                                    collider.enabled = true;
                                    amount++;
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " colliders enabled");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < modifiedCollidersEnable.Count; i++)
                    {
                        Collider collider = modifiedCollidersEnable[i];
                        bool originalState = originalColliderStatesEnable[i];

                        if (collider != null)
                        {
                            collider.enabled = originalState;
                        }
                    }

                    modifiedCollidersEnable.Clear();
                    originalColliderStatesEnable.Clear();

                    Debug.LogWarning("Enabled colliders changes undone");
                }

                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                if (showHelp)
                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and disable active colliders (in children also).", MessageType.Info);

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("DISABLE COLLIDERS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    modifiedCollidersDisable.Clear();
                    originalColliderStatesDisable.Clear();

                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            Collider collider = child.gameObject.GetComponent<Collider>();
                            if (collider != null)
                            {
                                if (collider.enabled)
                                {
                                    modifiedCollidersDisable.Add(collider);
                                    originalColliderStatesDisable.Add(collider.enabled);
                                    collider.enabled = false;
                                    amount++;
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " colliders disabled");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < modifiedCollidersDisable.Count; i++)
                    {
                        Collider collider = modifiedCollidersDisable[i];
                        bool originalState = originalColliderStatesDisable[i];

                        if (collider != null)
                        {
                            collider.enabled = originalState;
                        }
                    }

                    modifiedCollidersDisable.Clear();
                    originalColliderStatesDisable.Clear();

                    Debug.LogWarning("Disabled colliders changes undone");
                }

                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and enable not active lights (in children also).", MessageType.Info);

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("ENABLE LIGHTS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            Light light = child.gameObject.GetComponent<Light>();
                            if (light != null)
                            {
                                if (!light.enabled)
                                {
                                    modifiedLightsEnable.Add(light);
                                    originalLightStatesEnable.Add(light.enabled);
                                    light.enabled = true;
                                    amount++;
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " light enabled");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < modifiedLightsEnable.Count; i++)
                    {
                        Light light = modifiedLightsEnable[i];
                        bool originalState = originalLightStatesEnable[i];

                        if (light != null)
                        {
                            light.enabled = originalState;
                        }
                    }

                    modifiedLightsEnable.Clear();
                    originalLightStatesEnable.Clear();

                    Debug.LogWarning("Enabled lights changes undone");
                }
                GUILayout.EndHorizontal();

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and disable active lights (in children also).", MessageType.Info);

                List<Light> modifiedLightsDisable = new List<Light>();
                List<bool> originalLightStatesDisable = new List<bool>();

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("DISABLE LIGHTS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            Light light = child.gameObject.GetComponent<Light>();
                            if (light != null)
                            {
                                if (light.enabled)
                                {
                                    modifiedLightsDisable.Add(light);
                                    originalLightStatesDisable.Add(light.enabled);
                                    light.enabled = false;
                                    amount++;
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " light disabled");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < modifiedLightsDisable.Count; i++)
                    {
                        Light light = modifiedLightsDisable[i];
                        bool originalState = originalLightStatesDisable[i];

                        if (light != null)
                        {
                            light.enabled = originalState;
                        }
                    }

                    modifiedLightsDisable.Clear();
                    originalLightStatesDisable.Clear();

                    Debug.LogWarning("Disabled lights changes undone");
                }
                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();



                break;

            case 2:

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("It will search in all selected objects and their children. If object has mesh renderer, but no collider, it will add to it.", MessageType.Info);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("ADD COLLIDERS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;
                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            if (child.gameObject.GetComponent<Renderer>() != null)
                            {
                                if (child.gameObject.GetComponent<Collider>() == null)
                                {
                                    Collider newCollider = child.gameObject.AddComponent<MeshCollider>();
                                    addedColliders.Add(newCollider);
                                    objectsWithAddedColliders.Add(child.gameObject);
                                    amount++;
                                }
                            }
                        }
                    }
                    Debug.Log(amount + " colliders created");
                }

                // Undo button
                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < objectsWithAddedColliders.Count; i++)
                    {
                        GameObject obj = objectsWithAddedColliders[i];
                        Collider collider = addedColliders[i];

                        if (obj != null && collider != null)
                        {
                            DestroyImmediate(collider);
                        }
                    }

                    objectsWithAddedColliders.Clear();
                    addedColliders.Clear();

                    Debug.LogWarning("Added colliders changes undone");
                }
                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();


                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("It will search for not active renderers in selected game object(s) and its children and remove them. Optionally: Can remove mesh filter.", MessageType.Info);


                removemeshfilters = EditorGUILayout.Toggle("Remove also mesh filters?      ", removemeshfilters);
                Color col2 = GUI.contentColor;
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col2;

                if (GUILayout.Button("KILL NOT ACTIVE RENDERERS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;
                    float amount2 = 0;
                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            if (child.gameObject.GetComponent<MeshFilter>() != null && removemeshfilters && child.gameObject.GetComponent<Renderer>() == null)
                            {
                                amount2++;
                                Undo.RegisterCompleteObjectUndo(child.gameObject, "Remove Mesh Filter");
                                DestroyImmediate(child.gameObject.GetComponent<MeshFilter>());
                            }
                            if (child.gameObject.GetComponent<Renderer>() != null)
                            {
                                if (child.gameObject.GetComponent<Renderer>().enabled != true)
                                {
                                    Undo.RegisterCompleteObjectUndo(child.gameObject, "Remove Renderer");
                                    DestroyImmediate(child.gameObject.GetComponent<Renderer>());
                                    amount++;
                                    if (child.gameObject.GetComponent<MeshFilter>() != null && removemeshfilters)
                                    {
                                        amount2++;
                                        Undo.RegisterCompleteObjectUndo(child.gameObject, "Remove Mesh Filter");
                                        DestroyImmediate(child.gameObject.GetComponent<MeshFilter>());
                                    }
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " renderers destroyed");
                    Debug.LogWarning(amount2 + " mesh filters destroyed");
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("It will search for LOD groups and switch their cross fade mode. If checked below, then animated cross fade, if unchecked it will set to none.", MessageType.Info);
                animatedcrossfade = EditorGUILayout.Toggle("Animated cross fade?", animatedcrossfade);
                // FadeMode = EditorGUILayout.PropertyField("FadeMode", FadeMode);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("MODIFY LOD GROUPS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount2 = 0;
                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            LODGroup lodGroup = child.gameObject.GetComponent<LODGroup>();
                            if (lodGroup != null)
                            {
                                modifiedLODGroups.Add(lodGroup);
                                originalLODFadeModes.Add(lodGroup.fadeMode);
                                originalAnimateCrossFadingStates.Add(lodGroup.animateCrossFading);

                                if (animatedcrossfade == true)
                                {
                                    amount2++;
                                    lodGroup.fadeMode = LODFadeMode.CrossFade;
                                    lodGroup.animateCrossFading = animatedcrossfade;
                                }
                                if (animatedcrossfade == false)
                                {
                                    amount2++;
                                    lodGroup.fadeMode = LODFadeMode.None;
                                    lodGroup.animateCrossFading = false;
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount2 + " LOD groups modified");
                }

                // Undo button

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    for (int i = 0; i < modifiedLODGroups.Count; i++)
                    {
                        LODGroup lodGroup = modifiedLODGroups[i];
                        LODFadeMode originalFadeMode = originalLODFadeModes[i];
                        bool originalAnimateCrossFading = originalAnimateCrossFadingStates[i];

                        if (lodGroup != null)
                        {
                            lodGroup.fadeMode = originalFadeMode;
                            lodGroup.animateCrossFading = originalAnimateCrossFading;
                        }
                    }

                    modifiedLODGroups.Clear();
                    originalLODFadeModes.Clear();
                    originalAnimateCrossFadingStates.Clear();

                    Debug.LogWarning("Modified LOD groups changes undone");
                }
                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("It will search for empty game objects with no children and remove them.", MessageType.Info);
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col2;


                if (GUILayout.Button("REMOVE EMPTY GAME OBJECTS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    //float amount = 0;
                    float amount2 = 0;
                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        if (go2 != null)
                        {
                            foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                            {
                                Component[] allComponents = child.GetComponents<Component>();
                                if (allComponents.Length == 1 && child.transform.childCount == 0)
                                {
                                    if (child.gameObject != null)
                                    {
                                        DestroyImmediate(child.gameObject);
                                        amount2++;
                                    }
                                }

                            }
                        }
                    }
                    // Debug.LogWarning(amount + " renderers destroyed");
                    Debug.LogWarning(amount2 + " Empty object removed");

                }
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)
                    EditorGUILayout.HelpBox("It will dig in selected game object(s) and set all lights to baked (in children also).", MessageType.Info);

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("SET LIGHT TO BAKED", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            Light light = child.gameObject.GetComponent<Light>();

                            if (light != null)
                            {
                                if (!originalLightBakeTypes.ContainsKey(light))
                                {
                                    originalLightBakeTypes[light] = light.lightmapBakeType;
                                }

                                amount++;
                                light.lightmapBakeType = LightmapBakeType.Baked;
                            }
                        }
                    }
                    Debug.LogWarning(amount + " lights set to baked");
                }

                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    foreach (KeyValuePair<Light, LightmapBakeType> entry in originalLightBakeTypes)
                    {
                        entry.Key.lightmapBakeType = entry.Value;
                    }
                    originalLightBakeTypes.Clear();
                }
                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space();
                EditorGUILayout.Space();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("Set lightmap scale in selected game object(s) and its children.", MessageType.Info);
                GUILayout.Label("", EditorStyles.boldLabel);
                LightmapScale = EditorGUILayout.FloatField("Set Lighmap scale value : ", LightmapScale);
                CastShadows = EditorGUILayout.Toggle("Cast Shadows?   ", CastShadows);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("SET LIGHTMAP SCALE", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            Renderer rend = child.GetComponent<Renderer>();
                            if (rend != null && child.gameObject.isStatic)
                            {
                                if (!originalLightmapScales.ContainsKey(rend))
                                {
                                    originalLightmapScales[rend] = rend.lightmapScaleOffset.x;
                                }

                                if (!originalShadowCastingModes.ContainsKey(rend))
                                {
                                    originalShadowCastingModes[rend] = rend.shadowCastingMode;
                                }

                                SerializedObject so = new SerializedObject(rend);
                                so.FindProperty("m_ScaleInLightmap").floatValue = LightmapScale;
                                so.ApplyModifiedProperties();
                                amount++;

                                rend.shadowCastingMode = CastShadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
                            }
                        }
                    }
                    Debug.LogWarning(amount + " gameobjects set");
                }
                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    foreach (KeyValuePair<Renderer, float> entry in originalLightmapScales)
                    {
                        SerializedObject so = new SerializedObject(entry.Key);
                        so.FindProperty("m_ScaleInLightmap").floatValue = entry.Value;
                        so.ApplyModifiedProperties();
                    }
                    originalLightmapScales.Clear();

                    foreach (KeyValuePair<Renderer, UnityEngine.Rendering.ShadowCastingMode> entry in originalShadowCastingModes)
                    {
                        entry.Key.shadowCastingMode = entry.Value;
                    }
                    originalShadowCastingModes.Clear();
                }
                GUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();

                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("It will unpack all prefabs completely, also the ones inside selected game object/parent.", MessageType.Info);
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col2;
                if (GUILayout.Button("UNPACK PREFABS", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }

                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {


                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())

                        {
                            if (UnityEditor.PrefabUtility.IsPartOfPrefabInstance(child))
                            {
                                UnityEditor.PrefabUtility.UnpackPrefabInstance(child.gameObject,
                                      UnityEditor.PrefabUnpackMode.Completely,
                                      UnityEditor.InteractionMode.AutomatedAction);
                                amount++;
                            }

                        }

                    }
                    Debug.LogWarning(amount + " prefabs unpacked completely");


                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                if (showHelp)
                    EditorGUILayout.HelpBox("Search objects by layer and select them. You need to select parent first. It will search inside it.", MessageType.Info);
                GUILayout.Label("", EditorStyles.boldLabel);
                layer = EditorGUILayout.LayerField("Layer to search: ", layer);

                if (GUILayout.Button("Search and Select", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;
                    List<GameObject> unityGameObjects = new List<GameObject>();
                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            if (child.gameObject.layer == layer)
                            {
                                unityGameObjects.Add(child.gameObject);
                                amount++;
                            }
                        }
                    }
                    GameObject[] arrayOfGameObjects = unityGameObjects.ToArray();
                    Selection.objects = arrayOfGameObjects;
                    Debug.LogWarning(amount + " gameobjects selected");
                }
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("Search objects by their size. This button allows you to search for and select objects based on their size. You can set a minimum and maximum size value, and the button will check each object's bounding box to see if it meets the size criteria. If an object's bounding box dimensions are smaller than the selected minimum size in all axes, it will be added to the selection. If an object's bounding box dimensions are larger than the selected maximum size in at least one axis, it will also be added to the selection.", MessageType.Info);
                MinimumSize = EditorGUILayout.FloatField("Minimum Size : ", MinimumSize);
                MaximumSize = EditorGUILayout.FloatField("Maximum Size : ", MaximumSize);
                //layer = EditorGUILayout.LayerField("Layer to set: ", layer);

                if (GUILayout.Button("Search and Select", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;
                    List<GameObject> unityGameObjects = new List<GameObject>();
                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            if (child.gameObject.GetComponent<MeshFilter>() != null)
                            {
                                Mesh mesh = child.GetComponent<MeshFilter>().sharedMesh;
                                if (mesh != null)
                                {
                                    if ((mesh.bounds.extents.x * child.transform.localScale.x * 2 >= MinimumSize) &&
                                        (mesh.bounds.extents.y * child.transform.localScale.y * 2 >= MinimumSize) &&
                                        (mesh.bounds.extents.z * child.transform.localScale.z * 2 >= MinimumSize) &&
                                        ((mesh.bounds.extents.x * child.transform.localScale.x * 2 <= MaximumSize) ||
                                         (mesh.bounds.extents.y * child.transform.localScale.y * 2 <= MaximumSize) ||
                                         (mesh.bounds.extents.z * child.transform.localScale.z * 2 <= MaximumSize)))
                                    {
                                        unityGameObjects.Add(child.gameObject);
                                        GameObject[] arrayOfGameObjects = unityGameObjects.ToArray();
                                        Selection.objects = arrayOfGameObjects;
                                        amount++;
                                    }
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " gameobjects selected");
                    if (amount == 0)
                    {
                        Selection.activeObject = null;
                        Debug.LogWarning("No gameobjects found matching the size criteria.");
                    }
                }
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                if (showHelp)

                    EditorGUILayout.HelpBox("Prepare Modded scripts for editing or exporting. (Only for WARDUST modding and modified assets e.g. modded microsplat)", MessageType.Info);
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("EDITING", GUILayout.Width(100), GUILayout.Height(20)))
                {
                    string definesString = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
                    List<string> allDefines = definesString.Split(';').ToList();
                    allDefines.AddRange(Symbols2.Except(allDefines));
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(
                        EditorUserBuildSettings.selectedBuildTargetGroup,
                        string.Join(";", allDefines.ToArray()));
                }
                if (GUILayout.Button("EXPORTING", GUILayout.Width(100), GUILayout.Height(20)))
                {
                    string definesString = PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
                    List<string> allDefines = definesString.Split(';').ToList();
                    allDefines.Remove(Symbols);
                    PlayerSettings.SetScriptingDefineSymbolsForGroup(
                        EditorUserBuildSettings.selectedBuildTargetGroup,
                        string.Join(";", allDefines.ToArray()));
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                EditorGUILayout.Space();
                break;
            case 3:
                //GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
                boxStyle.padding = new RectOffset(10, 10, 10, 10);

                EditorGUILayout.Space();

                // GUILayout.FlexibleSpace();
                // Create a new GUIStyle with a larger font size
                GUIStyle labelStyle = new GUIStyle(EditorStyles.boldLabel);
                labelStyle.fontSize = 10;
                labelStyle.alignment = TextAnchor.MiddleCenter; // set the label text to center horizontally within the box

                // Calculate the height of the label field based on the font size
                // float labelHeight2 = labelStyle.CalcHeight(new GUIContent("MATERIAL OPTIMIZER"), EditorGUIUtility.currentViewWidth);

                // EditorGUILayout.BeginVertical(boxStyle, GUILayout.Height(labelHeight + 20), GUILayout.ExpandWidth(true)); // add 20 for padding, and expand the width to fill the available space
                // EditorGUILayout.LabelField("MATERIAL OPTIMIZER", labelStyle, GUILayout.Height(labelHeight), GUILayout.ExpandWidth(true)); // set the label to expand in width
                // EditorGUILayout.EndVertical();

                //  GUILayout.FlexibleSpace();
                //  scrollPos = EditorGUILayout.BeginScrollView(scrollPos, false, false);
                EditorGUILayout.Space();
                if (showHelp)
                    EditorGUILayout.HelpBox("This tool bakes a source material into a single texture, creating an optimized version for lower LODs. The new material will be called <sourceMaterial>_optimized.mat.", MessageType.Info);

                EditorGUILayout.Space();
                sourceMaterial = (Material)EditorGUILayout.ObjectField("Source Material", sourceMaterial, typeof(Material), false);

                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(boxStyle);
                if (showHelp)
                    EditorGUILayout.HelpBox("OPTIONAL. Might improve look on some materials. If your source material has tiling different than 1x1 you can use one of these options below. For built-in shaders use the first button. For custom shaders enter your tiling manually and press the second button. If your source tiling is lower than 1x1, baking results might not be great", MessageType.Info);
                if (GUILayout.Button("Set bake tiling automatically"))
                {
                    if (sourceMaterial != null)
                    {
                        UpdateTilingFromSource();
                    }
                    else
                    {
                        Debug.LogError("Source Material is missing.");
                    }
                }
                EditorGUILayout.LabelField("or enter manually :");
                EditorGUILayout.LabelField("Source material tiling", EditorStyles.boldLabel);
                sourceMaterialTiling = EditorGUILayout.Vector2Field("", sourceMaterialTiling);

                // Add a button to set tiling for baking based on the new tiling entry
                EditorGUILayout.Space();
                if (GUILayout.Button("Set Tiling manually"))
                {
                    UpdateTilingFromNewEntry();
                }
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(new GUIContent("Bake tiling ( 1/sourceTiling)", "Adjusts the number of times the source material is repeated (tiled) within the baked texture. Higher values result in more repetitions of the source material in the output texture."), EditorStyles.boldLabel);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Bake Tiling X:", GUILayout.Width(100));
                EditorGUILayout.LabelField(bakeTiling.x.ToString(), GUILayout.Width(50));
                EditorGUILayout.LabelField("Bake Tiling Y:", GUILayout.Width(100));
                EditorGUILayout.LabelField(bakeTiling.y.ToString(), GUILayout.Width(50));
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Target material settings :", EditorStyles.boldLabel);
                EditorGUILayout.Space();

                // Add the help box with the information about the shaders
                if (showHelp)
                    EditorGUILayout.HelpBox("VertexLit and DiffuseFast are the fastest options (even 50% faster), but they may lower the visual quality of the new material. Use them if you can accept the visual quality loss.", MessageType.Info);

                selectedShader = (ShaderType)EditorGUILayout.EnumPopup("Shader Type", selectedShader);
                EditorGUILayout.Space();
                textureSize = (TextureSizes)EditorGUILayout.EnumPopup("Texture Size", textureSize);

                EditorGUILayout.Space();
                enableGpuInstancing = EditorGUILayout.Toggle("Enable GPU Instancing", enableGpuInstancing);

                EditorGUILayout.Space();
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Baking Options", EditorStyles.boldLabel);

                brightness = EditorGUILayout.Slider("Brightness", brightness, 0f, 2f);

                EditorGUILayout.Space();
                EditorGUILayout.BeginHorizontal();
                disableAnisotropicFiltering = EditorGUILayout.ToggleLeft("Disable Anisotropic Filtering", disableAnisotropicFiltering, GUILayout.Width(230));
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space();
                if (GUILayout.Button("Bake Material", GUILayout.Height(40)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    if (sourceMaterial != null)
                    {
                        BakeMaterial();
                    }
                    else
                    {
                        Debug.LogError("Source Material is missing.");
                    }
                }

                EditorGUILayout.Space();
                if (GUILayout.Button("Take me to baked material"))
                {
                    if (!string.IsNullOrEmpty(bakedMaterialPath))
                    {
                        Material material = AssetDatabase.LoadAssetAtPath<Material>(bakedMaterialPath);
                        Selection.activeObject = material;
                    }
                    else
                    {
                        Debug.LogWarning("No baked material found.");
                    }
                }

                EditorGUILayout.Space();
                if (GUILayout.Button("Take me to baked texture"))
                {
                    if (!string.IsNullOrEmpty(bakedTexturePath))
                    {
                        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(bakedTexturePath);
                        Selection.activeObject = texture;
                    }
                    else
                    {
                        Debug.LogWarning("No baked texture found.");
                    }
                }
                EditorGUILayout.Space();

                if (sourceMaterial != null)
                {
                    string bakedMaterialName = sourceMaterial.name;
                    if (bakedMaterialCache.ContainsKey(bakedMaterialName))
                    {
                        EditorGUILayout.LabelField("Cached Baked Material", EditorStyles.boldLabel);
                        bakedMaterialCache[bakedMaterialName] = (Material)EditorGUILayout.ObjectField("Baked Material", bakedMaterialCache[bakedMaterialName], typeof(Material), false);
                    }
                }
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Replace materials in LOD groups :", EditorStyles.boldLabel);
                EditorGUILayout.Space();
                if (showHelp)
                {
                    EditorGUILayout.HelpBox("This operation will search for LOD Groups in the selected GameObjects and their children. For each LOD Group containing the source material, it will replace the material in the chosen LOD level (and all levels below) with the optimized baked version. ", MessageType.Info);
                }

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("LOD Options", EditorStyles.boldLabel);
                selectedLODLevel2 = (LODLevels)EditorGUILayout.EnumPopup("Select LOD Level", selectedLODLevel2);

                if (GUILayout.Button("Replace Materials in LOD Groups"))
                {
                    ReplaceLODMaterials();
                }
                if (GUILayout.Button("Undo Material Replacement"))
                {
                    Undo.PerformUndo();
                }
                break;

            case 4:
                if (showHelp)
                    EditorGUILayout.HelpBox("This tool allows you to set the distances for LOD levels in selected GameObjects with LOD Groups. The distances are set based on the real distance from the camera rather than the screen percentage.", MessageType.Info);
                GUILayout.Space(10);

                GUILayout.Label("Set LOD distances", EditorStyles.boldLabel);
                GUILayout.Space(10);

                for (int i = 0; i < lodDistances.Length; i++)
                {
                    GUIContent lodDistanceLabel = new GUIContent($"LOD{i} distance:", $"Set the distance for LOD{i}.");
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.PrefixLabel(lodDistanceLabel);
                    lodDistances[i] = EditorGUILayout.Slider(lodDistances[i], i > 0 ? lodDistances[i - 1] : 0, 1000);
                    if (EditorGUI.EndChangeCheck())
                    {
                        lodDistances[i] = Mathf.Clamp(lodDistances[i], i > 0 ? lodDistances[i - 1] : 0, 1000);
                    }
                    EditorGUILayout.EndHorizontal();
                }

                GUILayout.Space(10);

                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
                if (showHelp)
                    EditorGUILayout.HelpBox("This section is for setting distances for WarDust. Enable all of them. WD VR Distance will set 3.5 LOD bias for conversion (WD Project has LOD bias 7), Use custom FOV and set to 90-130 as average VR headsets", MessageType.Info);
                GUILayout.Space(10);

                GUIContent vrDistanceLabel = new GUIContent("WD VR Distance (approx)", "Set LOD distances for VR.");
                vrDistance = EditorGUILayout.Toggle(vrDistanceLabel, vrDistance);
                if (vrDistance)
                {
                    GUILayout.Space(10);
                    GUIContent tweakLodBiasLabel = new GUIContent("Tweak LOD Bias", "Adjust this slider to get accurate results when in VR.");
                    tweakLodBias = EditorGUILayout.Slider(tweakLodBiasLabel, tweakLodBias, 2.5f, 4f);
                }
                GUILayout.Space(10);
                GUILayout.Label("Camera FOV:");

                GUIContent useCustomFOVLabel = new GUIContent("Use custom FOV", "Use a custom field of view for LOD calculations.");
                useCustomFOV = EditorGUILayout.BeginToggleGroup(useCustomFOVLabel, useCustomFOV);
                customFOV = EditorGUILayout.FloatField("Custom FOV", customFOV);

                EditorGUILayout.EndToggleGroup();

                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

                GUIContent protectLastLODLabel = new GUIContent("Protect Last LOD (Culling)", "Prevent the last LOD level from being culled.");
                GUILayout.Label(protectLastLODLabel, EditorStyles.boldLabel);
                protectLastLOD = EditorGUILayout.Toggle(protectLastLOD);
                if (protectLastLOD)
                {
                    GUILayout.Space(10);
                    GUIContent cullingDistanceLabel = new GUIContent("Minimum Culling Distance", "Set the minimum distance for culling.");
                    cullingDistance = EditorGUILayout.Slider(cullingDistanceLabel, cullingDistance, 0, 2000);
                }

                GUILayout.Space(10);
                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
                GUILayout.Label("Modify only:", EditorStyles.boldLabel);
                GUILayout.Space(10);

                GUIContent smallerThanLabel = new GUIContent("Smaller than", "Modify only GameObjects smaller than the specified size.");
                smallerThan = EditorGUILayout.BeginToggleGroup(smallerThanLabel, smallerThan);
                smallerThanSize = EditorGUILayout.FloatField("Size", smallerThanSize);
                EditorGUILayout.EndToggleGroup();

                GUIContent biggerThanLabel = new GUIContent("Bigger than", "Modify only GameObjects bigger than the specified size.");
                biggerThan = EditorGUILayout.BeginToggleGroup(biggerThanLabel, biggerThan);
                biggerThanSize = EditorGUILayout.FloatField("Size", biggerThanSize);
                EditorGUILayout.EndToggleGroup();

                GUILayout.Space(10);
                EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

                GUIContent applyDistancesLabel = new GUIContent("Apply Distances", "Apply the specified distances to the selected LOD Groups.");
                Color col3 = GUI.contentColor;
                GUI.contentColor = Color.red;
                GUILayout.Label("WARNING : NO UNDO. SAVE YOUR SCENE", EditorStyles.boldLabel);
                GUI.contentColor = col3;
                if (GUILayout.Button(applyDistancesLabel, GUILayout.Height(40)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    ApplyLODDistances();
                }

                // GUI.color = defaultColor;
                break;
            case 5:
                EditorGUILayout.Space();
                if (showHelp)
                    EditorGUILayout.HelpBox("This tool will replace selected game objects with your prefab.", MessageType.Info);
                EditorGUILayout.Space();
                prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", prefab, typeof(GameObject), false);


                EditorGUILayout.Space();
                if (showHelp)
                    EditorGUILayout.HelpBox("If random selected, it will replace selected game objects randomly with prefabs from the list below ", MessageType.Info);
                randomReplacement = EditorGUILayout.Toggle("Random Replacement", randomReplacement);
                if (randomReplacement)
                {
                    EditorGUILayout.LabelField("Prefabs for random replacement:");
                    int newLength = EditorGUILayout.IntField("Size", prefabs == null ? 0 : prefabs.Length);
                    if (newLength != (prefabs == null ? 0 : prefabs.Length))
                    {
                        System.Array.Resize(ref prefabs, newLength);
                    }

                    for (int i = 0; i < (prefabs == null ? 0 : prefabs.Length); i++)
                    {
                        prefabs[i] = (GameObject)EditorGUILayout.ObjectField("Prefab " + (i + 1), prefabs[i], typeof(GameObject), false);
                    }
                }

                if (GUILayout.Button("Replace"))
                {
                    if (saveSceneBeforeOperation)
                    {
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            return;
                        }
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    var selection = Selection.gameObjects;

                    for (var i = selection.Length - 1; i >= 0; --i)
                    {
                        var selected = selection[i];
                        GameObject selectedPrefab = prefab;

                        if (randomReplacement && prefabs != null && prefabs.Length > 0)
                        {
                            int randomIndex = UnityEngine.Random.Range(0, prefabs.Length);
                            selectedPrefab = prefabs[randomIndex];
                        }

                        var prefabType = PrefabUtility.GetPrefabType(selectedPrefab);
                        GameObject newObject;

                        if (prefabType == PrefabType.Prefab)
                        {
                            newObject = (GameObject)PrefabUtility.InstantiatePrefab(selectedPrefab);
                        }
                        else
                        {
                            newObject = Instantiate(selectedPrefab);
                            newObject.name = selectedPrefab.name;
                        }

                        if (newObject == null)
                        {
                            Debug.LogError("Error instantiating prefab");
                            break;
                        }

                        Undo.RegisterCreatedObjectUndo(newObject, "Replace With Prefabs");
                        newObject.transform.parent = selected.transform.parent;
                        newObject.transform.localPosition = selected.transform.localPosition;
                        newObject.transform.localRotation = selected.transform.localRotation;
                        newObject.transform.localScale = selected.transform.localScale;
                        newObject.transform.SetSiblingIndex(selected.transform.GetSiblingIndex());
                        Undo.DestroyObjectImmediate(selected);
                    }
                }


                if (GUILayout.Button("Undo"))
                {
                    Undo.PerformUndo();
                }


                GUI.enabled = false;
                EditorGUILayout.LabelField("Selection count: " + Selection.objects.Length);
                break;
            case 6:
                EditorGUILayout.BeginVertical("Box");
                GUILayout.Label("Change Children Tags and Layers", EditorStyles.boldLabel);
                if (showHelp)
                    EditorGUILayout.HelpBox("This tool allows you to change the tags and layers of selected objects and their children. You can choose to change only objects with colliders or all objects.", MessageType.Info);

                GUILayout.Space(10);

                changeOnlyObjectsWithColliders = EditorGUILayout.Toggle("Only objects with colliders", changeOnlyObjectsWithColliders);

                GUILayout.Space(10);

                EditorGUILayout.BeginVertical("Box");
                GUILayout.Label("Change Tags", EditorStyles.boldLabel);

                selectedTagIndex = EditorGUILayout.Popup("Select Tag", selectedTagIndex, tags);

                if (GUILayout.Button("Change Children Tags"))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    ChangeChildrenTags(tags[selectedTagIndex]);
                }
                EditorGUILayout.EndVertical();

                GUILayout.Space(10);

                EditorGUILayout.BeginVertical("Box");
                GUILayout.Label("Change Layers", EditorStyles.boldLabel);

                selectedLayerIndex = EditorGUILayout.LayerField("Select Layer", selectedLayerIndex);

                if (GUILayout.Button("Change Children Layers"))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    ChangeChildrenLayers(selectedLayerIndex);
                }
                EditorGUILayout.EndVertical();

                GUILayout.Space(10);

                EditorGUILayout.BeginVertical("Box");
                GUILayout.Label("Make Terrain and Terrain Trees Climbable", EditorStyles.boldLabel);

                if (GUILayout.Button("Make terrain and terrain trees climbable"))

                {
                    MakeTerrainClimbable();
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                }
                EditorGUILayout.EndVertical();

                GUILayout.Space(10);

                EditorGUILayout.EndVertical();
                break;
            case 7:
                EditorGUILayout.BeginVertical("Box");
                GUILayout.Label("GameObject Analyzer", EditorStyles.boldLabel);
                if (showHelp)
                    EditorGUILayout.HelpBox("This tool allows you to analyze a GameObject and its children. The tool will display the number of components, materials, textures, meshes, etc. in the GameObject and its children.", MessageType.Info);
                targetGameObject = (GameObject)EditorGUILayout.ObjectField("Target GameObject", targetGameObject, typeof(GameObject), true);
                if (GUILayout.Button("Analyze GameObject", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    string report = AnalyzeGameObjectString();
                    GameObjectAnalyzerWindow window = EditorWindow.GetWindow<GameObjectAnalyzerWindow>();
                    window.titleContent = new GUIContent("GameObject Analyzer");
                    window.SetReport(report);
                    window.Show();
                }

                EditorGUILayout.BeginVertical("Box");
                GUILayout.Label("Material Analyzer", EditorStyles.boldLabel);
                if (showHelp)
                    EditorGUILayout.HelpBox("This tool will analyze your material and suggest improvements", MessageType.Info);

                targetMaterial = (Material)EditorGUILayout.ObjectField("Target Material", targetMaterial, typeof(Material), false);

                if (GUILayout.Button("Analyze Material", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    texturesInMaterial.Clear();
                    string report = AnalyzeMaterial();

                    GameObjectAnalyzerWindow window = EditorWindow.GetWindow<GameObjectAnalyzerWindow>();
                    window.titleContent = new GUIContent("Material Analyzer");
                    window.SetReport(report);
                    window.Show();


                }
                if (texturesInMaterial.Count > 0)
                {
                    EditorGUILayout.LabelField("Textures in Material:");
                    foreach (Texture2D texture in texturesInMaterial)
                    {
                        EditorGUILayout.ObjectField(texture, typeof(Texture2D), false);
                    }

                }
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndVertical();

                break;
            case 8:
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.Space();
                if (showHelp)

                    EditorGUILayout.HelpBox("It will save all meshes in selection (and children) to files in DevMultiTool/SavedMeshes folder. Saved mesh will be assigned to game object automatically. OPTIONAL: Choose save path folder.", MessageType.Info);
                GUILayout.BeginHorizontal();


                if (GUILayout.Button("CHOOSE FOLDER", GUILayout.Width(150), GUILayout.Height(20)))
                {
                    string chosenFolderPath = EditorUtility.OpenFolderPanel("Choose Folder for Saved Meshes", selectedFolderPath, "");
                    if (!string.IsNullOrEmpty(chosenFolderPath))
                    {
                        chosenFolderPath = FileUtil.GetProjectRelativePath(chosenFolderPath);
                        if (!string.IsNullOrEmpty(chosenFolderPath))
                        {
                            selectedFolderPath = chosenFolderPath;
                        }
                    }
                }

                if (GUILayout.Button("SAVE MESHES", GUILayout.Width(230), GUILayout.Height(20)))
                {
                    if (saveSceneBeforeOperation)
                    {
                        // Open window dialog to save scene
                        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                        {
                            // User cancelled the save scene operation, return from OnGUI
                            return;
                        }
                        // Save the scene
                        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    }
                    float amount = 0;

                    foreach (GameObject go2 in Selection.gameObjects)
                    {
                        foreach (Transform child in go2.GetComponentsInChildren<Transform>())
                        {
                            MeshFilter meshFilter = child.gameObject.GetComponent<MeshFilter>();
                            if (meshFilter != null)
                            {
                                Mesh m = meshFilter.sharedMesh;
                                originalMeshes[child.gameObject] = m; // Save the original mesh reference

                                string randomName;
                                do
                                {
                                    randomName = "Mesh_" + UnityEngine.Random.Range(1, 100000001) + ".asset";
                                } while (File.Exists("DevMultiTool/SavedMeshes/" + randomName));

                                if (m != null)
                                {
                                    m.name = randomName;
                                    SaveMesh(m, m.name, true, true);
                                    meshFilter.sharedMesh = meshToSave;
                                    amount++;
                                }
                            }
                        }
                    }
                    Debug.LogWarning(amount + " meshes saved");
                }

                // Undo button
                if (GUILayout.Button("UNDO", GUILayout.Width(80), GUILayout.Height(20)))
                {
                    foreach (KeyValuePair<GameObject, Mesh> entry in originalMeshes)
                    {
                        MeshFilter meshFilter = entry.Key.GetComponent<MeshFilter>();
                        if (meshFilter != null)
                        {
                            meshFilter.sharedMesh = entry.Value;
                        }
                    }

                    originalMeshes.Clear();

                    Debug.LogWarning("Saved meshes changes undone");
                }
                GUILayout.EndHorizontal();
                EditorGUILayout.LabelField("Current Path: " + selectedFolderPath);
                EditorGUILayout.EndVertical();
                EditorGUILayout.Space();
                break;




        }
        EditorGUILayout.EndScrollView();


    }
    private GameObject targetGameObject;
    private Vector2 scrollPosition;
    private string report = "";
    private Material targetMaterial;

    private List<Texture2D> texturesInMaterial = new List<Texture2D>();
    private string AnalyzeMaterial()
    {
        if (targetMaterial == null)
        {
            report = "No Material selected.";
            return null;
        }

        StringBuilder sb = new StringBuilder();

        CheckTextureSizes(targetMaterial, sb);
        CheckTextureCompression(targetMaterial, sb);
        CheckTextureMipmaps(targetMaterial, sb);

        CheckMaterialProperties(targetMaterial, sb);
        CheckShaderKeywords(targetMaterial, sb);
        CheckUnnecessaryAlphaChannels(targetMaterial, sb);
        CheckTransparency(targetMaterial, sb);
        CheckUnusedNormalMaps(targetMaterial, sb);

        int totalTextures = CountTotalTextures(targetMaterial);
        SuggestBuiltInShader(targetMaterial, sb, totalTextures);
        sb.AppendLine($"Total Textures: {totalTextures}");

        return sb.ToString();

    }
    private void CheckTextureSizes(Material material, StringBuilder sb)
    {
        string[] texturePropertyNames = material.GetTexturePropertyNames();

        foreach (string propertyName in texturePropertyNames)
        {
            if (material.HasProperty(propertyName))
            {
                Texture texture = material.GetTexture(propertyName);


                if (texture != null)
                {
                    if (texture.width > 2048 || texture.height > 2048)

                    {

                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a generally high-resolution texture ({texture.width}x{texture.height}). Consider using lower resolution textures for better performance.</color>");
                    }
                    if (propertyName.Contains("Normal") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution normal map ({texture.width}x{texture.height}). Consider using lower resolution normal maps for better performance. Maybe 1024 would be enough?</color>");
                    }
                    if (propertyName.Contains("Bump") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution bump map ({texture.width}x{texture.height}). Consider using lower resolution bump maps for better performance. Maybe 1024 would be enough?</color>");
                    }
                    if (propertyName.Contains("Spec") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution specular map ({texture.width}x{texture.height}). Consider using lower resolution specular maps for better performance. Maybe 256 would be enough?</color>");
                    }
                    if (propertyName.Contains("Metal") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution metallic map ({texture.width}x{texture.height}). Consider using lower resolution metallic maps for better performance. Maybe 256 would be enough?</color>");
                    }
                    if (propertyName.Contains("Occlusion") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution occlusion map ({texture.width}x{texture.height}). Consider using lower resolution occlusion maps for better performance. Maybe 256 would be enough?</color>");
                    }
                    if (propertyName.Contains("Emission") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution emission map ({texture.width}x{texture.height}). Consider using lower resolution emission maps for better performance. Maybe 128/256 would be enough?</color>");
                    }
                    if (propertyName.Contains("Detail") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution detail map ({texture.width}x{texture.height}). Consider using lower resolution detail maps for better performance.</color>");
                    }
                    if (propertyName.Contains("Parallax") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution parallax map ({texture.width}x{texture.height}). Consider using lower resolution parallax maps for better performance.</color>");
                    }
                    if (propertyName.Contains("Mask") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution mask map ({texture.width}x{texture.height}). Consider using lower resolution mask maps for better performance. Maybe 256 would be enough?</color>");
                    }
                    if (propertyName.Contains("Albedo") && (texture.width > 2048 || texture.height > 2048))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution albedo map ({texture.width}x{texture.height}). Consider using lower resolution albedo maps for better performance.</color>");
                    }
                    if (propertyName.Contains("Diffuse") && (texture.width > 2048 || texture.height > 2048))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution diffuse map ({texture.width}x{texture.height}). Consider using lower resolution diffuse maps for better performance.</color>");
                    }
                    if (propertyName.Contains("Ambient") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution ambient map ({texture.width}x{texture.height}). Consider using lower resolution ambient maps for better performance. Maybe 256 would be enough?</color>");
                    }
                    if (propertyName.Contains("Height") && (texture.width > 1024 || texture.height > 1024))
                    {
                        sb.AppendLine($"<color=orange>Warning: {texture.name} is a high-resolution height map ({texture.width}x{texture.height}). Consider using lower resolution height maps for better performance. Maybe 256 would be enough?</color>");
                    }
                }
            }
        }
    }
    private void CheckUnnecessaryAlphaChannels(Material material, StringBuilder sb)
    {
        if (material == null)
        {
            return;
        }

        Shader shader = material.shader;
        if (shader == null)
        {
            return;
        }

        int propertyCount = ShaderUtil.GetPropertyCount(shader);
        for (int i = 0; i < propertyCount; i++)
        {
            if (ShaderUtil.GetPropertyType(shader, i) == ShaderUtil.ShaderPropertyType.TexEnv)
            {
                string propertyName = ShaderUtil.GetPropertyName(shader, i);
                Texture texture = material.GetTexture(propertyName);
                if (texture is Texture2D texture2D)
                {
                    TextureFormat format = texture2D.format;
                    if (format == TextureFormat.ARGB32 || format == TextureFormat.RGBA32)
                    {
                        sb.AppendLine($"<color=orange>Warning: Texture '{texture.name}' with property name '{propertyName}' has an unnecessary alpha channel. Consider removing the alpha channel if it's not needed to save memory.</color>");
                    }
                }
            }
        }
    }
    private int CountTotalTextures(Material material)
    {
        int textureCount = 0;

        if (material == null)
        {
            return textureCount;
        }

        Shader shader = material.shader;
        if (shader == null)
        {
            return textureCount;
        }

        int propertyCount = ShaderUtil.GetPropertyCount(shader);
        for (int i = 0; i < propertyCount; i++)
        {
            if (ShaderUtil.GetPropertyType(shader, i) == ShaderUtil.ShaderPropertyType.TexEnv)
            {
                string propertyName = ShaderUtil.GetPropertyName(shader, i);
                if (material.HasProperty(propertyName))
                {
                    Texture texture = material.GetTexture(propertyName);
                    if (texture != null)
                    {
                        if (texture is Texture2D)
                        {
                            texturesInMaterial.Add((Texture2D)texture);
                            textureCount++;
                        }
                        else if (texture is Cubemap)
                        {
                            Cubemap cubemap = (Cubemap)texture;
                            for (int j = 0; j < 6; j++)
                            {
                                Texture2D texture2D = new Texture2D(cubemap.width, cubemap.height);
                                texture2D.SetPixels(cubemap.GetPixels((CubemapFace)j));
                                texture2D.Apply();
                                texturesInMaterial.Add(texture2D);
                            }
                            textureCount += 6;
                        }
                    }
                }
            }
        }

        return textureCount;
    }
    private void CheckTransparency(Material material, StringBuilder sb)
    {
        if (material == null)
        {
            return;
        }

        if (material.HasProperty("_Mode") && material.GetFloat("_Mode") == 2)
        {
            sb.AppendLine("<color=orange><b>Warning: Material uses transparency. Consider using a non-transparent shader if transparency is not required.</b></color>");
        }
    }
    private void CheckUnusedNormalMaps(Material material, StringBuilder sb)
    {
        if (material == null)
        {
            return;
        }

        if (material.HasProperty("_BumpMap") && material.GetTexture("_BumpMap") == null)
        {
            sb.AppendLine("<color=orange><b>Warning: Material shader supports normal maps, but no normal map is assigned. Consider using a shader without normal map support if not needed.</b></color>");
        }
    }

    private void CheckTextureCompression(Material material, StringBuilder sb)
    {
        string[] texturePropertyNames = material.GetTexturePropertyNames();

        foreach (string propertyName in texturePropertyNames)
        {
            if (material.HasProperty(propertyName))
            {
                Texture texture = material.GetTexture(propertyName);

                if (texture is Texture2D texture2D)
                {
                    TextureImporter textureImporter = (TextureImporter)TextureImporter.GetAtPath(AssetDatabase.GetAssetPath(texture2D));
                    if (textureImporter.textureCompression != TextureImporterCompression.Compressed)
                    {
                        sb.AppendLine($"Suggestion: {texture.name} is not compressed. Consider enabling texture compression for better performance.");
                    }
                }
            }
        }
    }
    private void CheckMaterialProperties(Material material, StringBuilder sb)
    {
        Shader shader = material.shader;
        if (shader == null)
        {
            return;
        }

        int propertyCount = ShaderUtil.GetPropertyCount(shader);
        for (int i = 0; i < propertyCount; i++)
        {
            string propertyName = ShaderUtil.GetPropertyName(shader, i);
            ShaderUtil.ShaderPropertyType propertyType = ShaderUtil.GetPropertyType(shader, i);

            if (propertyType == ShaderUtil.ShaderPropertyType.Range || propertyType == ShaderUtil.ShaderPropertyType.Float)
            {
                float propertyValue = material.GetFloat(propertyName);
                if (propertyValue == 0.0f)
                {
                    sb.AppendLine($"Suggestion: Property '{propertyName}' has a value of 0. Consider removing it if it's not needed.");
                }
            }
            else if (propertyType == ShaderUtil.ShaderPropertyType.Color)
            {
                Color propertyValue = material.GetColor(propertyName);
                if (propertyValue == Color.black)
                {
                    sb.AppendLine($"Suggestion: Property '{propertyName}' has a color value of black. Consider removing it if it's not needed.");
                }
            }
        }
    }
    private void CheckShaderKeywords(Material material, StringBuilder sb)
    {
        string[] shaderKeywords = material.shaderKeywords;
        if (shaderKeywords.Length > 0)
        {
            sb.AppendLine("Suggestion: The material has the following shader keywords enabled:");

            foreach (string keyword in shaderKeywords)
            {
                sb.AppendLine($"- {keyword}");
            }

            sb.AppendLine("Consider disabling unused keywords to improve performance.");
        }
    }
    private void CheckTextureMipmaps(Material material, StringBuilder sb)
    {
        string[] texturePropertyNames = material.GetTexturePropertyNames();

        foreach (string propertyName in texturePropertyNames)
        {
            if (material.HasProperty(propertyName))
            {
                Texture texture = material.GetTexture(propertyName);

                if (texture is Texture2D texture2D)
                {
                    TextureImporter textureImporter = (TextureImporter)TextureImporter.GetAtPath(AssetDatabase.GetAssetPath(texture2D));
                    if (!textureImporter.mipmapEnabled)
                    {
                        sb.AppendLine($"Suggestion: {texture.name} does not have mipmaps enabled. Consider enabling mipmaps for better performance.");
                    }
                }
            }
        }
    }
    private void SuggestBuiltInShader(Material material, StringBuilder sb, int textureCount)
    {


        if (textureCount <= 2)
        {
            sb.AppendLine("Suggestion: Consider using simple shaders (Diffuse, VertexLit etc.) as it is suitable for materials with a low number of textures.Ignore it if used already");
        }

        else if (textureCount >= 4)
        {
            sb.AppendLine("Suggestion: Consider using the Unity High Definition Render Pipeline/Lit or BetterLit shader as it is suitable for materials with a high number of textures.");
        }
        if (textureCount > 1)
        {
            sb.AppendLine("Suggestion: Material has more than 1 texture. Consider using Material Baker if you want to use this material on mobile devices or lower LOD levels.");
        }

    }






    private string AnalyzeGameObjectString()
    {
        if (targetGameObject == null)
        {
            return "No GameObject selected.";
        }

        StringBuilder sb = new StringBuilder();
        AnalyzeChildrenRecursive(targetGameObject.transform, sb);

        return sb.ToString();
    }


    private void AnalyzeGameObject(GameObject gameObject, StringBuilder sb)
    {
        sb.AppendLine();
        sb.AppendLine("GameObject: " + gameObject.name);
        sb.AppendLine();
        MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
        MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();

        // get the static flags for the game object
        StaticEditorFlags staticFlags = GameObjectUtility.GetStaticEditorFlags(gameObject);

        // create a list to hold the names of enabled static flags
        List<string> enabledFlags = new List<string>();

        // iterate over each flag value in the StaticEditorFlags enum
        foreach (StaticEditorFlags flag in Enum.GetValues(typeof(StaticEditorFlags)))
        {
            // check if the flag is enabled in the staticFlags value for the game object
            if ((staticFlags & flag) == flag)
            {
                // if the flag is enabled, add its name to the list of enabled flags
                enabledFlags.Add(flag.ToString());
            }
        }

        // add the list of enabled static flags to the string builder
        sb.AppendLine($"Enabled Static Flags: {string.Join(", ", enabledFlags)}");
        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            Bounds bounds = meshFilter.sharedMesh.bounds;
            Vector3 worldScale = Vector3.Scale(gameObject.transform.lossyScale, gameObject.transform.localScale);
            Vector3 worldBoundsSize = Vector3.Scale(bounds.size, worldScale);
            bool isSmallerThanOne = worldBoundsSize.x < 1f && worldBoundsSize.y < 1f && worldBoundsSize.z < 2f;
            bool isOccluderStatic = (staticFlags & StaticEditorFlags.OccluderStatic) != 0;

            // check if the mesh boundary box is smaller than 2 in all axes and the game object is marked as occluder static
            if (isSmallerThanOne && isOccluderStatic && meshRenderer != null)
            {
                sb.AppendLine("<color=orange><b>WARNING: Game object with MeshRenderer and MeshFilter, marked as Occluder Static, and smaller than 2 in all axes. Consider disabling Occluder Static to lower occlusion culling bake time and overhead.</b></color>");
            }
        }
        LODGroup lodGroup = gameObject.GetComponent<LODGroup>();
        // Triangle and vertices count

        int triangleCount = 0;
        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            int vertexCount = meshFilter.sharedMesh.vertexCount;
            triangleCount = meshFilter.sharedMesh.triangles.Length / 3;
            sb.AppendLine($"Vertices: {vertexCount}");
            sb.AppendLine($"Triangles: {triangleCount}");
        }
        if (meshFilter != null && meshFilter.sharedMesh != null)
        {
            Bounds bounds = meshFilter.sharedMesh.bounds;
            Vector3 worldScale = Vector3.Scale(gameObject.transform.lossyScale, gameObject.transform.localScale);
            Vector3 worldBoundsSize = Vector3.Scale(bounds.size, worldScale);
            bool isSmallerThanOne = worldBoundsSize.x < 1f && worldBoundsSize.y < 1f && worldBoundsSize.z < 1f;

            // get the triangle count for the mesh

            // Check if gameObject or its parent is part of an LODGroup
            //   LODGroup lodGroup = gameObject.GetComponent<LODGroup>();
            LODGroup parentLodGroup = gameObject.transform.parent != null ? gameObject.transform.GetComponentInParent<LODGroup>() : null;

            // check if the mesh boundary box is smaller than 1 in all axes and the triangle count is more than 100
            if (isSmallerThanOne && triangleCount > 100 && lodGroup == null && parentLodGroup == null)
            {
                sb.AppendLine("<color=orange><b>WARNING: Small object with more than 100 triangles. Consider LOD or mesh simplification. Ignore it if it's part of the LOD group</b></color>");
            }
        }


        // Mesh Renderer settings

        if (meshRenderer != null)
        {
            sb.AppendLine("Mesh Renderer Settings:");
            sb.AppendLine($"- Cast Shadows: {meshRenderer.shadowCastingMode}");
            sb.AppendLine($"- Receive Shadows: {meshRenderer.receiveShadows}");
            sb.AppendLine($"- Light Probes: {meshRenderer.lightProbeUsage}");
            sb.AppendLine($"- Reflection Probes: {meshRenderer.reflectionProbeUsage}");
        }
        ReflectionProbe reflectionProbe = gameObject.GetComponent<ReflectionProbe>();
        if (reflectionProbe != null)
        {

            sb.AppendLine("Reflection Probe Settings:");
            sb.AppendLine($"- Resolution: {reflectionProbe.resolution}");
            sb.AppendLine($"- Refresh Mode: {reflectionProbe.refreshMode}");
            sb.AppendLine($"- Time Slicing: {reflectionProbe.timeSlicingMode}");
            sb.AppendLine($"- Intensity: {reflectionProbe.intensity}");
            if (reflectionProbe.bakedTexture != null)
            {
                sb.AppendLine($"- Baked Texture Size: {reflectionProbe.bakedTexture.width}x{reflectionProbe.bakedTexture.height}");
            }
            else
            {
                sb.AppendLine("<color=orange><b>Warning: Reflection Probe is not baked</b></color>");
            }
            if (reflectionProbe.mode == UnityEngine.Rendering.ReflectionProbeMode.Realtime)
            {
                sb.AppendLine("<color=orange><b>Warning: Reflection Probe is set to Realtime. Consider baking the reflection probe</b></color>");
            }
            if (reflectionProbe.resolution > 128)
            {
                sb.AppendLine("<color=orange><b>Warning: Reflection Probe resolution is higher than 128. Consider lowering the resolution</b></color>");
            }
        }

        // Add all the checks and suggestions from the previous responses here
        Renderer renderer = gameObject.GetComponent<Renderer>();
        if (renderer != null && renderer.sharedMaterials.Length > 0)
        {
            if (renderer.sharedMaterials.Length > 1)
            {


                sb.AppendLine("<color=orange><b>Warning: Multiple materials detected. This GameObject has multiple materials. This can be a performance issue. Consider using a single material for this GameObject or separate submeshes</b></color>");

            }

            sb.AppendLine("Materials:");
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material != null)
                {
                    sb.AppendLine($"- Material Name: {material.name}");
                    sb.AppendLine($"- Shader Name: {material.shader.name}");

                    // Analyze textures
                    int textureCount = 0;

                    Shader shader = material.shader;
                    int propertyCount = ShaderUtil.GetPropertyCount(shader);
                    for (int i = 0; i < propertyCount; i++)
                    {
                        if (ShaderUtil.GetPropertyType(shader, i) == ShaderUtil.ShaderPropertyType.TexEnv)
                        {
                            string propertyName = ShaderUtil.GetPropertyName(shader, i);
                            Texture texture = material.GetTexture(propertyName);
                            if (texture != null)
                            {
                                textureCount++;
                                sb.AppendLine($"  - Texture Name: {texture.name}");
                                sb.AppendLine($"  - Texture Resolution: {texture.width}x{texture.height}");
                            }
                        }
                    }

                    sb.AppendLine($"  - Texture Count: {textureCount}");
                }
            }
        }

        // Check for LOD Group

        if (lodGroup == null && renderer != null && triangleCount > 1000)
        {
            sb.AppendLine("Suggestion: Consider adding an LOD Group to the GameObject to optimize performance. Object has more than 1000 triangles. Ignore it if it's part of the LOD group");
        }

        MeshCollider meshCollider = gameObject.GetComponent<MeshCollider>();
        if (meshCollider != null)
        {
            sb.AppendLine("<color=orange><b>Warning: MeshCollider found. Consider using primitive colliders (BoxCollider, SphereCollider, CapsuleCollider) for better performance.</b></color>");
        }

        Collider collider = gameObject.GetComponent<Collider>();
        if (collider == null && meshFilter != null && meshFilter.sharedMesh != null && renderer != null && renderer.enabled)
        {
            sb.AppendLine("<color=orange><b>Warning: No collider found on the visible GameObject. Ignore it if it's part of the LOD group or it suppose to have no collider</b></color>");
        }


        // Analyze Rigidbody settings
        Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            sb.AppendLine("Rigidbody Settings:");
            sb.AppendLine($"- Mass: {rb.mass}");
            sb.AppendLine($"- Drag: {rb.linearDamping}");
            sb.AppendLine($"- Angular Drag: {rb.angularDamping}");
            sb.AppendLine($"- Gravity: {rb.useGravity}");
            sb.AppendLine($"- Interpolation: {rb.interpolation}");
            sb.AppendLine($"- Collision Detection: {rb.collisionDetectionMode}");
        }


        // Check for redundant components
        var componentCounts = new Dictionary<Type, int>();
        foreach (var component in gameObject.GetComponents<Component>())
        {
            var type = component.GetType();
            if (!componentCounts.ContainsKey(type))
            {
                componentCounts[type] = 0;
            }
            componentCounts[type]++;
        }
        foreach (var pair in componentCounts)
        {
            if (pair.Value > 1 && !typeof(Transform).IsAssignableFrom(pair.Key))
            {
                sb.AppendLine($"<color=orange><b>Warning: Found {pair.Value} {pair.Key.Name} components on the GameObject.</b></color>");
            }
        }

        // Check for unnecessary update methods
        var updateMethods = new HashSet<string> { "Update", "FixedUpdate", "LateUpdate" };
        foreach (var script in gameObject.GetComponents<MonoBehaviour>())
        {
            var type = script.GetType();
            foreach (var method in updateMethods)
            {
                var foundMethod = type.GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (foundMethod != null && foundMethod.DeclaringType == type)
                {
                    sb.AppendLine($"<color=orange><b>Warning: {type.Name} has an {method} method, consider optimizing it or removing it if not required.</b></color>");
                }
            }
        }
        // Analyze Light component settings
        Light light = gameObject.GetComponent<Light>();
        if (light != null)
        {
            sb.AppendLine("Light Settings:");
            sb.AppendLine($"- Type: {light.type}");
            sb.AppendLine($"- Range: {light.range}");
            sb.AppendLine($"- Intensity: {light.intensity}");
            sb.AppendLine($"- Shadows: {light.shadows}");
            sb.AppendLine($"- Shadow Resolution: {QualitySettings.GetQualityLevel()}");
            sb.AppendLine($"- Baking: {light.bakingOutput.isBaked}");

        }
        // Analyze AudioSource settings
        AudioSource audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource != null)
        {
            sb.AppendLine("AudioSource Settings:");
            sb.AppendLine($"- Clip: {audioSource.clip}");
            sb.AppendLine($"- Volume: {audioSource.volume}");
            sb.AppendLine($"- Pitch: {audioSource.pitch}");
            sb.AppendLine($"- Loop: {audioSource.loop}");
            sb.AppendLine($"- Mute: {audioSource.mute}");
            sb.AppendLine($"- Spatial Blend: {audioSource.spatialBlend}");
            sb.AppendLine($"- Doppler Level: {audioSource.dopplerLevel}");
            sb.AppendLine($"- Min Distance: {audioSource.minDistance}");
            sb.AppendLine($"- Max Distance: {audioSource.maxDistance}");
        }
        // Renderer renderer = gameObject.GetComponent<Renderer>();
        if (renderer != null)
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material != null)
                {
                    Shader shader = material.shader;
                    if (shader != null)
                    {
                        string[] texturePropertyNames = material.GetTexturePropertyNames();

                        foreach (string propertyName in texturePropertyNames)
                        {
                            if (material.HasProperty(propertyName))
                            {
                                Texture texture = material.GetTexture(propertyName);

                                if (texture != null)
                                {
                                    if (texture.width > 2048 || texture.height > 2048)
                                    {
                                        sb.AppendLine($"<color=orange><b>Warning: {propertyName} ({texture.name}) is a high-resolution texture ({texture.width}x{texture.height}). Consider using lower resolution textures for better performance.</b></color>");
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        ParticleSystem particleSystem = gameObject.GetComponent<ParticleSystem>();
        if (particleSystem != null)
        {
            ParticleSystem.MainModule main = particleSystem.main;
            if (main.maxParticles > 1000)
            {
                sb.AppendLine($"<color=orange><b>Warning: Particle System has a high maximum particle count. Consider reducing the maxParticles value for better performance.</b></color>");
            }
            if (main.simulationSpace == ParticleSystemSimulationSpace.World)
            {
                sb.AppendLine("Suggestion: If possible, use Local simulation space for better performance in Particle System.");
            }
        }
        // Check for inefficient LOD setup
        //LODGroup lodGroup = gameObject.GetComponent<LODGroup>();
        if (lodGroup != null)
        {
            LOD[] lods = lodGroup.GetLODs();
            for (int i = 0; i < lods.Length; i++)
            {
                if (lods[i].renderers.Length == 0)
                {
                    sb.AppendLine($"<color=orange><b>Warning: LOD level {i} in LODGroup has no renderers. Consider adding renderers or removing the empty LOD level.</b></color>");
                }
            }
        }
        Animator animator = gameObject.GetComponent<Animator>();
        if (animator != null)
        {
            // Check Animator culling mode
            if (animator.cullingMode == AnimatorCullingMode.AlwaysAnimate)
            {
                sb.AppendLine("Suggestion: Change Animator culling mode to 'Cull Completely' or 'Cull Update Transforms' for better performance.");
            }

            // Check for unused Animator controller
            if (animator.runtimeAnimatorController == null)
            {
                sb.AppendLine("<color=orange><b>Warning: Animator has no controller. Remove Animator controller, because it seems it's not in use</b></color>");
            }

            // Check for root motion
            if (animator.applyRootMotion)
            {
                sb.AppendLine("Suggestion: Disable 'Apply Root Motion' on the Animator component for better performance.");
            }

            // Check for excessive layer count
            if (animator.layerCount > 4)
            {
                sb.AppendLine($"Suggestion: Reduce the number of layers in the Animator component. A high layer count can impact performance.");
            }

        }
        // Check for rigidbody interpolation
        // Rigidbody rb = gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (rb.interpolation != RigidbodyInterpolation.None)
            {
                sb.AppendLine("Suggestion: Set Rigidbody interpolation to 'None' for better performance, unless smooth motion is required.");
            }
        }
        // Check for unnecessary update calls
        MonoBehaviour[] monoBehaviours = gameObject.GetComponents<MonoBehaviour>();
        foreach (MonoBehaviour mb in monoBehaviours)
        {
            MethodInfo updateMethod = mb.GetType().GetMethod("Update", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (updateMethod != null)
            {
                sb.AppendLine($"<color=orange><b>Warning: {mb.GetType().Name} has an Update() method. Consider using coroutines, events, or other methods to reduce the number of Update calls for better performance.</b></color>");

            }
        }
        // Check for non-static batching
        if (renderer != null && renderer.enabled && !gameObject.isStatic)
        {
            sb.AppendLine("Suggestion: Enable 'Static' flag on GameObjects that do not move for better performance and static batching compatibility.");
        }

        // Check for inactive components
        foreach (Component component in gameObject.GetComponents<Component>())
        {
            if (component is Behaviour behaviour && !behaviour.enabled)
            {
                sb.AppendLine($"<color=orange><b>Warning: {component.GetType().Name} is disabled on this GameObject. Consider removing it if it's not needed.</b></color>");
            }
        }
        // Check for multiple colliders
        Collider[] colliders = gameObject.GetComponents<Collider>();
        if (colliders.Length > 1)
        {
            sb.AppendLine($"<color=orange><b>Warning: {colliders.Length} colliders found on this GameObject. Consider using a single collider for better performance.</b></color>");
        }
        // Check for non-uniform scaling
        if (gameObject.transform.localScale.x != gameObject.transform.localScale.y || gameObject.transform.localScale.x != gameObject.transform.localScale.z)
        {
            sb.AppendLine($"<color=orange><b>Warning: Non-uniform scaling detected. This can lead to visual artifacts and performance issues. Consider using uniform scaling.</b></color>");
        }
        // Check for excessive AudioSource components
        AudioSource[] audioSources = gameObject.GetComponents<AudioSource>();
        if (audioSources.Length > 1)
        {
            sb.AppendLine($"<color=orange><b>Warning: {audioSources.Length} AudioSource components found on this GameObject. Consider using a single AudioSource or an AudioSource pool for better performance.</b></color>");
        }
        // Check for long animation clips
        Animation animationComponent = gameObject.GetComponent<Animation>();
        if (animationComponent != null)
        {
            foreach (AnimationState state in animationComponent)
            {
                if (state.length > 10.0f)
                {
                    sb.AppendLine($"<color=orange><b>Warning: Animation clip '{state.clip.name}' has a duration of {state.length} seconds. Consider using shorter clips for better performance.</b></color>");
                }
            }
        }
        // Check for empty mesh filters
        // MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
        if (meshFilter != null && meshFilter.sharedMesh == null)
        {
            sb.AppendLine("Warning: MeshFilter component found with no mesh assigned. Consider removing it or assigning a mesh.");
        }
        // Check for missing texture in the material
        if (renderer != null && renderer.sharedMaterial != null)
        {
            foreach (string textureName in renderer.sharedMaterial.GetTexturePropertyNames())
            {
                if (renderer.sharedMaterial.GetTexture(textureName) == null)
                {
                    sb.AppendLine($"Unused texture slots : Material '{renderer.sharedMaterial.name}' has a missing texture assigned to the property '{textureName}'. Consider using different shaders for less shader variants in build.");
                }
            }
        }
        // Check for excessive LineRenderer positions
        LineRenderer lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer != null)
        {
            if (lineRenderer.positionCount > 100)
            {
                sb.AppendLine($"Warning: LineRenderer has {lineRenderer.positionCount} positions. Consider using fewer positions or a different method for better performance.");
            }
        }
        // Check for missing MeshCollider mesh
        // MeshCollider meshCollider = gameObject.GetComponent<MeshCollider>();
        if (meshCollider != null && meshCollider.sharedMesh == null)
        {
            sb.AppendLine($"<color=orange><b>Warning: MeshCollider component found with no mesh assigned. Consider removing it or assigning a mesh.</b></color>");
        }
        // Check for excessive TrailRenderer positions
        TrailRenderer trailRenderer = gameObject.GetComponent<TrailRenderer>();
        if (trailRenderer != null)
        {
            if (trailRenderer.positionCount > 100)
            {
                sb.AppendLine($"<color=orange><b>Warning: TrailRenderer has {trailRenderer.positionCount} positions. Consider using fewer positions or a different method for better performance.</b></color>");
            }
        }
        // Check for inefficient particle systems
        //ParticleSystem particleSystem = gameObject.GetComponent<ParticleSystem>();
        if (particleSystem != null)
        {
            ParticleSystem.MainModule mainModule = particleSystem.main;
            if (mainModule.maxParticles > 1000)
            {
                sb.AppendLine($"<color=orange><b>Warning: ParticleSystem has a Max Particles value of {mainModule.maxParticles}. Consider reducing the number of particles for better performance.</b></color>");
            }
            if (mainModule.simulationSpace == ParticleSystemSimulationSpace.World)
            {
                sb.AppendLine("Suggestion: Set ParticleSystem simulation space to 'Local' if possible for better performance.");
            }
        }
        // Check for inefficient LOD settings
        // LODGroup lodGroup = gameObject.GetComponent<LODGroup>();
        if (lodGroup != null)
        {
            LOD[] lods = lodGroup.GetLODs();
            for (int i = 0; i < lods.Length - 1; i++)
            {
                float transitionHeightDifference = lods[i].screenRelativeTransitionHeight - lods[i + 1].screenRelativeTransitionHeight;

                if (transitionHeightDifference < 0.1f)
                {
                    sb.AppendLine($"<color=orange><b>Warning: LOD level {i} and {i + 1} have a screen relative transition height difference of {transitionHeightDifference}. Consider increasing the difference for better performance.</b></color>");
                }
            }
        }
        // Check for inefficient light settings
        //Light light = gameObject.GetComponent<Light>();
        if (light != null)
        {
            if (light.type == LightType.Point || light.type == LightType.Spot)
            {
                if (light.range > 100)
                {
                    sb.AppendLine($"<color=orange><b>Warning: {light.type} light has a range of {light.range}. Consider reducing the range for better performance.</b></color>");
                }
            }
            if (light.shadows != LightShadows.None && light.shadowResolution == UnityEngine.Rendering.LightShadowResolution.VeryHigh)
            {
                sb.AppendLine("Suggestion: Set light shadow resolution to a lower value for better performance.");
            }
        }
        // Check for inefficient Rigidbody settings
        Rigidbody rigidbody = gameObject.GetComponent<Rigidbody>();
        if (rigidbody != null)
        {
            if (rigidbody.linearDamping > 5)
            {
                sb.AppendLine($"<color=orange><b>Warning: Rigidbody has a high drag value of {rigidbody.linearDamping}. Consider reducing the drag for better performance.</b></color>");
            }
            if (rigidbody.angularDamping > 5)
            {
                sb.AppendLine($"<color=orange><b>Warning: Rigidbody has a high angular drag value of {rigidbody.angularDamping}. Consider reducing the angular drag for better performance.</b></color>");
            }
            if (rigidbody.maxDepenetrationVelocity < 1)
            {
                sb.AppendLine($"<color=orange><b>Warning: Rigidbody has a low maxDepenetrationVelocity value of {rigidbody.maxDepenetrationVelocity}. Consider increasing the value for better collision response.</b></color>");
            }

        }
        // Check for inefficient Canvas settings
        Canvas canvas = gameObject.GetComponent<Canvas>();
        if (canvas != null)
        {
            if (canvas.pixelPerfect)
            {
                sb.AppendLine("Suggestion: Disable 'Pixel Perfect' on the Canvas component for better performance.");
            }
            if (canvas.additionalShaderChannels != AdditionalCanvasShaderChannels.None)
            {
                sb.AppendLine("Suggestion: Set 'Additional Shader Channels' on the Canvas component to 'None' for better performance.");
            }
        }
        // Check for inefficient TextMeshPro settings
        TMPro.TextMeshProUGUI textMeshPro = gameObject.GetComponent<TMPro.TextMeshProUGUI>();
        if (textMeshPro != null)
        {
            if (textMeshPro.richText && textMeshPro.text.Length > 100)
            {
                sb.AppendLine("Suggestion: Disable 'Rich Text' on the TextMeshPro component for better performance.");
            }
            if (textMeshPro.enableWordWrapping)
            {
                sb.AppendLine("Suggestion: Disable 'Enable Word Wrapping' on the TextMeshPro component for better performance.");
            }
        }
        // Check for inefficient ParticleSystemRenderer settings
        ParticleSystemRenderer particleSystemRenderer = gameObject.GetComponent<ParticleSystemRenderer>();
        if (particleSystemRenderer != null)
        {
            if (particleSystemRenderer.enabled && particleSystemRenderer.renderMode == ParticleSystemRenderMode.Mesh)
            {
                sb.AppendLine("Suggestion: Consider using a different render mode for the ParticleSystemRenderer component for better performance.");
            }
        }
        // Check for inefficient Terrain settings
        Terrain terrain = gameObject.GetComponent<Terrain>();
        if (terrain != null)

        {

            TerrainData terrainData = terrain.terrainData;

            // Get terrain material
            Material terrainMaterial = terrain.materialTemplate;

            // Get the terrain's texture layers
            TerrainLayer[] terrainLayers = terrainData.terrainLayers;

            // Check textures in terrain material
            if (terrainMaterial != null)
            {
                int texturePropertyCount = ShaderUtil.GetPropertyCount(terrainMaterial.shader);
                for (int i = 0; i < texturePropertyCount; i++)
                {
                    if (ShaderUtil.GetPropertyType(terrainMaterial.shader, i) == ShaderUtil.ShaderPropertyType.TexEnv)
                    {
                        string propertyName = ShaderUtil.GetPropertyName(terrainMaterial.shader, i);
                        Texture texture = terrainMaterial.GetTexture(propertyName);
                        if (texture != null)
                        {
                            sb.AppendLine($"Texture in Terrain Material: {texture.name}");
                            sb.AppendLine($"Size: {texture.width}x{texture.height}");
                        }
                    }
                }
            }

            // Check textures in terrain layers
            foreach (TerrainLayer layer in terrainLayers)
            {
                Texture2D diffuseTexture = layer.diffuseTexture;
                Texture2D normalMapTexture = layer.normalMapTexture;

                if (diffuseTexture != null)
                {
                    sb.AppendLine($"Diffuse Texture in Terrain Layer: {diffuseTexture.name}");

                    if (diffuseTexture.width > 1024 || diffuseTexture.height > 1024)
                    {
                        sb.AppendLine($"<color=orange><b>Warning: Diffuse Texture in Terrain Layer: {diffuseTexture.name} has a resolution of {diffuseTexture.width}x{diffuseTexture.height}. Consider reducing the resolution for better performance. Maybe 1024 is enough?</b></color>");
                    }
                    else
                        sb.AppendLine($"Size: {diffuseTexture.width}x{diffuseTexture.height}");
                }

                if (normalMapTexture != null)
                {

                    sb.AppendLine($"Normal Map Texture in Terrain Layer: {normalMapTexture.name}");
                    if (normalMapTexture.width > 1024 || normalMapTexture.height > 1024)
                    {
                        sb.AppendLine($"<color=orange><b>Warning: Normal Texture in Terrain Layer: {diffuseTexture.name} has a resolution of {diffuseTexture.width}x{diffuseTexture.height}. Consider reducing the resolution for better performance. Maybe 1024 is enough?</b></color>");
                    }
                    else
                        sb.AppendLine($"Size: {normalMapTexture.width}x{normalMapTexture.height}");
                }
            }
            if (terrain.heightmapPixelError > 20)
            {
                sb.AppendLine($"<color=orange><b>Warning: Terrain has a high heightmap pixel error of {terrain.heightmapPixelError}. Consider reducing the value for better visual quality.</b></color>");
            }
            if (terrain.basemapDistance < 100)
            {
                sb.AppendLine($"Suggestion: Increase the basemap distance of the Terrain component to a higher value for better performance.");
            }

            if (terrain.treeDistance < 200 || terrain.treeDistance > 1000)
            {
                sb.AppendLine($"Suggestion: Adjust the tree distance to a value between 200 and 1000 to balance performance and visual quality.");
            }

            if (terrain.treeBillboardDistance < 50)
            {
                sb.AppendLine($"Suggestion: Increase the tree billboard distance to a higher value for better performance.");
            }

            if (terrain.treeCrossFadeLength < 5)
            {
                sb.AppendLine($"Suggestion: Increase the tree crossfade length to a higher value for smoother LOD transitions.");
            }

            if (terrain.detailObjectDistance < 30 || terrain.detailObjectDistance > 250)
            {
                sb.AppendLine($"Suggestion: Adjust the detail object distance to a value between 30 and 250 to balance performance and visual quality.");
            }

            if (terrain.detailObjectDensity < 0.1 || terrain.detailObjectDensity > 1)
            {
                sb.AppendLine($"Suggestion: Adjust the detail object density to a value between 0.1 and 1 to balance performance and visual quality.");
            }

            if (terrain.terrainData.alphamapResolution < 128 || terrain.terrainData.alphamapResolution > 2048)
            {
                sb.AppendLine($"Suggestion: Adjust the terrain's alphamap resolution to a value between 128 and 2048 to balance performance and visual quality.");
            }

            if (terrain.terrainData.heightmapResolution < 33 || terrain.terrainData.heightmapResolution > 4097)
            {
                sb.AppendLine($"Suggestion: Adjust the terrain's heightmap resolution to a value between 33 and 4097 to balance performance and visual quality.");
            }
            int treePrototypeCount = terrain.terrainData.treePrototypes.Length;
            if (treePrototypeCount > 10)
            {
                sb.AppendLine($"<color=orange><b>Warning: Terrain has {treePrototypeCount} tree prototypes. Consider reducing the number of tree prototypes for better performance.</b></color>");
            }

            int textureCount = terrain.terrainData.splatPrototypes.Length;
            if (textureCount > 4)
            {
                sb.AppendLine($"<color=orange><b>Warning: Terrain has {textureCount} textures. Consider reducing the number of textures for better performance.</b></color>");
            }
            else
            {
                sb.AppendLine($"Terrain has {textureCount} textures.");
            }
            if (terrain.terrainData.detailResolutionPerPatch <= 16)
            {
                sb.AppendLine($"Suggestion: Increase the detail resolution per patch to higher to reduce draw calls and improve performance. Be cautious of memory consumption and rendering time for each patch.");
            }
            else
            {
                sb.AppendLine($"Detail resolution per patch: {terrain.terrainData.detailResolutionPerPatch}");
            }
        }
        // Check for inefficient AudioSource settings
        //AudioSource audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource != null)
        {
            if (audioSource.spatialBlend < 0.5f)
            {
                sb.AppendLine($"Suggestion: Set the AudioSource component's spatial blend to a higher value for better 3D audio positioning.");
            }
            if (audioSource.dopplerLevel > 1)
            {
                sb.AppendLine($"Suggestion: Reduce the AudioSource component's doppler level for better performance.");
            }
        }
        // Check for inefficient Animator settings
        //Animator animator = gameObject.GetComponent<Animator>();

        //  Debug.Log(gameObject.name + " analyzed");







    }


    // private void AnalyzeGameObjectAndChildren(GameObject gameObject, StringBuilder sb)
    // {
    //     // AnalyzeGameObject(gameObject, sb);
    //     AnalyzeChildrenRecursive(gameObject.transform, sb);
    // }


    private void AnalyzeChildrenRecursive(Transform parentTransform, StringBuilder sb)
    {
        int counter = 0;
        foreach (Transform childTransform in parentTransform.GetComponentsInChildren<Transform>())
        {
            counter++;
            GameObject childGameObject = childTransform.gameObject;
            AnalyzeGameObject(childGameObject, sb);
            if (counter > 200)
            {
                Debug.LogError("Too many objects! More than 200 selected. Report will be not complete. Please select less objects.");
                //   EditorApplication.Beep();
                break;
            }
        }
    }


    public void SaveMesh(Mesh mesh, string name, bool makeNewInstance, bool optimizeMesh)
    {
        if (string.IsNullOrEmpty(selectedFolderPath)) return;

        if (!AssetDatabase.IsValidFolder(selectedFolderPath))
        {
            string guid = AssetDatabase.CreateFolder("Assets/DevMultiTool", "SavedMeshes");
            selectedFolderPath = AssetDatabase.GUIDToAssetPath(guid);
        }

        meshToSave = (makeNewInstance) ? Instantiate(mesh) as Mesh : mesh;

        if (optimizeMesh)
            MeshUtility.Optimize(meshToSave);

        AssetDatabase.CreateAsset(meshToSave, selectedFolderPath + "/" + name);
        AssetDatabase.SaveAssets();
    }
    public void ExportTrees()
    {
        if (_terrain == null)
        {
            Debug.LogError("No terrain selected");
            return;
        }
        int exportedTreesIndex = 1;
        string exportedTreesName = "Exported Trees from Terrain";
        GameObject exportedTrees = GameObject.Find(exportedTreesName);

        while (exportedTrees != null)
        {
            exportedTreesName = "Exported Trees from Terrain " + exportedTreesIndex;
            exportedTrees = GameObject.Find(exportedTreesName);
            exportedTreesIndex++;
        }

        exportedTrees = new GameObject(exportedTreesName);
        //GameObject exportedTrees = new GameObject("Exported Trees");
        TerrainData data = _terrain.terrainData;
        float width = data.size.x;
        float height = data.size.z;
        float y = data.size.y;
        TreePrototype[] treeProtoypes = _terrain.terrainData.treePrototypes;
        foreach (TreePrototype treeProtoype in treeProtoypes)
        {
            trees.Add(treeProtoype.prefab.gameObject);
        }

        //place the trees
        foreach (TreeInstance tree in data.treeInstances)
        {

            Vector3 position = new Vector3(tree.position.x * width, tree.position.y * y, tree.position.z * height);
            Vector3 scale = new Vector3(tree.widthScale, tree.heightScale, tree.widthScale);
            GameObject newTree = trees[tree.prototypeIndex];
            newTree.transform.localScale = scale;
            Instantiate(newTree, position, Quaternion.identity, exportedTrees.transform);
        }
    }


    public void Clear()
    {
        foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>())
        {
            if (obj.name.Contains("Exported Trees from Terrain"))
            {
                DestroyImmediate(obj);
            }
        }
    }
    private void BakeMaterial()
    {
        if (saveSceneBeforeOperation)
        {
            // Open window dialog to save scene
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                // User cancelled the save scene operation, return from OnGUI
                return;
            }
            // Save the scene
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }

        int maxTextureSize = SystemInfo.maxTextureSize;

        string sourcePath = AssetDatabase.GetAssetPath(sourceMaterial);
        string folderPath = "Assets";


        string roundyToolsPath = Path.Combine(folderPath, "DevMultiTool");
        if (!AssetDatabase.IsValidFolder(roundyToolsPath))
        {
            AssetDatabase.CreateFolder(folderPath, "DevMultiTool");
        }

        // Create the "MaterialOptimizer" folder if it doesn't exist
        string materialOptimizerPath = Path.Combine(roundyToolsPath, "MaterialBaker");
        if (!AssetDatabase.IsValidFolder(materialOptimizerPath))
        {
            AssetDatabase.CreateFolder(roundyToolsPath, "MaterialBaker");
        }

        // Create the "OptimizedMaterials" folder if it doesn't exist
        string optimizedMaterialsPath = Path.Combine(materialOptimizerPath, "OptimizedMaterials");
        if (!AssetDatabase.IsValidFolder(optimizedMaterialsPath))
        {
            AssetDatabase.CreateFolder(materialOptimizerPath, "OptimizedMaterials");
        }

        // Create the "BakedTextures" folder if it doesn't exist
        string bakedTexturesPath = Path.Combine(materialOptimizerPath, "BakedTextures");
        if (!AssetDatabase.IsValidFolder(bakedTexturesPath))
        {
            AssetDatabase.CreateFolder(materialOptimizerPath, "BakedTextures");
        }


        string fileName = Path.GetFileNameWithoutExtension(sourcePath);
        string newFileName = fileName + "_optimized";
        string newMaterialPath = Path.Combine(optimizedMaterialsPath, newFileName);


        Scene currentScene = SceneManager.GetActiveScene();
        Scene tempScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

        SceneManager.SetActiveScene(tempScene);

        GameObject quad = new GameObject("Quad");
        quad.AddComponent<MeshFilter>();
        quad.AddComponent<MeshRenderer>();
        quad.transform.localScale = new Vector3(bakeTiling.x, bakeTiling.y, 1);

        Mesh mesh = new Mesh();
        mesh.vertices = new Vector3[]
        {
            new Vector3(-0.5f, -0.5f, 0),
            new Vector3(0.5f, -0.5f, 0),
            new Vector3(-0.5f, 0.5f, 0),
            new Vector3(0.5f, 0.5f, 0)
        };
        mesh.triangles = new int[] { 0, 2, 1, 2, 3, 1 };
        mesh.normals = new Vector3[] { -Vector3.forward, -Vector3.forward, -Vector3.forward, -Vector3.forward };
        mesh.uv = new Vector2[]
        {
            new Vector2(0, 0),
            new Vector2(bakeTiling.x, 0),
            new Vector2(0, bakeTiling.y),
            new Vector2(bakeTiling.x, bakeTiling.y)
        };
        quad.GetComponent<MeshFilter>().mesh = mesh;
        quad.GetComponent<Renderer>().sharedMaterial = sourceMaterial;

        // Add Directional Light to the temporary scene
        GameObject lightObject = new GameObject("Directional Light");
        lightObject.AddComponent<Light>();
        lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);
        lightObject.GetComponent<Light>().type = LightType.Directional;

        // Modify light intensity based on environment lighting strength
        lightObject.GetComponent<Light>().intensity = brightness;

        Camera camera = new GameObject("Camera").AddComponent<Camera>();
        camera.transform.position = new Vector3(0, -1000, -1);
        quad.transform.position = new Vector3(0, -1000, 0);
        lightObject.transform.position = new Vector3(0, -1000, 0);
        camera.orthographic = true;
        camera.orthographicSize = 0.5f * Mathf.Max(bakeTiling.x, bakeTiling.y);
        // Set the camera's background color based on baking color and brightness
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.targetTexture = new RenderTexture((int)textureSize, (int)textureSize, 24, RenderTextureFormat.ARGB32);

        Shader shader = null;
        switch (selectedShader)
        {
            case ShaderType.Standard:
                shader = Shader.Find("Standard");
                break;
            case ShaderType.VertexLit:
                shader = Shader.Find("Legacy Shaders/VertexLit");
                break;
            case ShaderType.Diffuse:
                shader = Shader.Find("Legacy Shaders/Diffuse");
                break;
            case ShaderType.DiffuseFast:
                shader = Shader.Find("Legacy Shaders/Diffuse Fast");
                break;
        }
        Debug.Log($"Shader used: {shader.name}");
        Material newMaterial = new Material(shader);



        if (selectedShader == ShaderType.Standard)
        {
            newMaterial.SetFloat("_Glossiness", 0f);
        }
        newMaterial.enableInstancing = enableGpuInstancing;
        RenderTexture.active = camera.targetTexture;
        camera.Render();
        Texture2D newTexture = new Texture2D((int)textureSize, (int)textureSize, TextureFormat.RGB24, false);
        newTexture.ReadPixels(new Rect(0, 0, (int)textureSize, (int)textureSize), 0, 0);
        newTexture.Apply();
        RenderTexture.active = null;

        byte[] bytes = newTexture.EncodeToPNG();
        bakedTexturePath = Path.Combine(bakedTexturesPath, fileName + "_baked.png");

        File.WriteAllBytes(bakedTexturePath, bytes);
        AssetDatabase.ImportAsset(bakedTexturePath);
        Debug.Log($"Texture created: {fileName}_baked.png");
        Debug.Log($"Texture saved at path: {bakedTexturePath}");

        Texture2D importedTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(bakedTexturePath);
        TextureImporter textureImporter = AssetImporter.GetAtPath(bakedTexturePath) as TextureImporter;

        if (disableAnisotropicFiltering)
        {
            textureImporter.anisoLevel = 0;
        }
        else
        {
            textureImporter.anisoLevel = 1;
        }

        textureImporter.maxTextureSize = (int)textureSize;

        textureImporter.SaveAndReimport();
        AssetDatabase.SaveAssets();
        newMaterial.mainTexture = importedTexture;
        newMaterial.mainTextureScale = new Vector2(1f / bakeTiling.x, 1f / bakeTiling.y);
        bakedMaterialPath = newMaterialPath + ".mat";

        Material existingMaterial = null;
        List<GameObject> objectsWithExistingMaterial = null;

        if (File.Exists(bakedMaterialPath))
        {
            existingMaterial = AssetDatabase.LoadAssetAtPath<Material>(bakedMaterialPath);
            objectsWithExistingMaterial = FindObjectsWithMaterial(existingMaterial);
            AssetDatabase.DeleteAsset(bakedMaterialPath);
        }
        if (objectsWithExistingMaterial != null)
        {
            foreach (GameObject obj in objectsWithExistingMaterial)
            {
                obj.GetComponent<Renderer>().sharedMaterial = newMaterial;
            }
        }
        AssetDatabase.CreateAsset(newMaterial, newMaterialPath + ".mat");
        Debug.Log($"Material created: {newMaterial.name}");
        Debug.Log($"Material saved at path: {newMaterialPath}.mat");

        EditorSceneManager.CloseScene(tempScene, true);
        SceneManager.SetActiveScene(currentScene);
        bakedMaterialCache[sourceMaterial.name] = newMaterial;


    }
    private bool CheckSizeConditions(LODGroup lodGroup)
    {
        if (smallerThan || biggerThan)
        {
            Renderer[] lod0Renderers = lodGroup.GetLODs()[0].renderers;
            Bounds combinedBounds = new Bounds();
            bool isFirstBounds = true;

            foreach (Renderer renderer in lod0Renderers)
            {
                if (isFirstBounds)
                {
                    combinedBounds = renderer.bounds;
                    isFirstBounds = false;
                }
                else
                {
                    combinedBounds.Encapsulate(renderer.bounds);
                }
            }

            Vector3 boundsSize = combinedBounds.size;

            bool smallerThanCondition = !smallerThan || (boundsSize.x <= smallerThanSize && boundsSize.y <= smallerThanSize && boundsSize.z <= smallerThanSize);
            bool biggerThanCondition = !biggerThan || (boundsSize.x >= biggerThanSize || boundsSize.y >= biggerThanSize || boundsSize.z >= biggerThanSize);

            return smallerThanCondition && biggerThanCondition;
        }

        return true;
    }

    private void ApplyLODDistances()
    {
        float originalLODBias = QualitySettings.lodBias;

        if (vrDistance)
        {
            QualitySettings.lodBias = tweakLodBias;
        }

        int modifiedObjectsCount = 0;

        foreach (var obj in Selection.gameObjects)
        {
            lodGroups.Clear();
            FindLODGroupsInChildren(obj.transform);
            foreach (LODGroup lodGroup in lodGroups)
            {
                if (!CheckSizeConditions(lodGroup))
                {
                    continue;
                }

                Undo.RecordObject(lodGroup, "Apply LOD Distances");
                SetLODDistances(lodGroup);
                modifiedObjectsCount++;
                Debug.Log($"Modified object: {lodGroup.gameObject.name}");
            }
        }

        if (vrDistance)
        {
            QualitySettings.lodBias = originalLODBias;
        }

        Debug.Log($"Total modified objects: {modifiedObjectsCount}");
    }

    private void FindLODGroupsInChildren(Transform parent)
    {
        LODGroup lodGroup = parent.GetComponent<LODGroup>();
        if (lodGroup != null)
        {
            lodGroups.Add(lodGroup);
        }

        foreach (Transform child in parent)
        {
            FindLODGroupsInChildren(child);
        }
    }

    private void SetLODDistances(LODGroup lodGroup)
    {
        LOD[] lods = lodGroup.GetLODs();
        int numLODs = Mathf.Min(lods.Length, lodDistances.Length);

        float prevScreenRelativeHeight = 1.0f;

        for (int i = 0; i < numLODs; i++)
        {
            float screenRelativeHeight;

            if (protectLastLOD && i == numLODs - 1)
            {
                screenRelativeHeight = Mathf.Clamp(DistanceToScreenRelativeHeight(cullingDistance, lodGroup), 0.0f, prevScreenRelativeHeight - 0.01f);
            }
            else
            {
                screenRelativeHeight = Mathf.Clamp(DistanceToScreenRelativeHeight(lodDistances[i], lodGroup), 0.0f, prevScreenRelativeHeight - 0.01f);
            }

            if (i > 0)
            {
                screenRelativeHeight = Mathf.Min(screenRelativeHeight, 0.99f);
            }

            if (i == 0 && screenRelativeHeight == 0.99f)
            {
                Debug.LogWarning($"LOD0 distance is set to 0.99 for object '{lodGroup.gameObject.name}' because the object is too large to meet distance conditions.");
            }

            lods[i].screenRelativeTransitionHeight = screenRelativeHeight;
            prevScreenRelativeHeight = screenRelativeHeight;
        }

        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();
    }

    private float DistanceToScreenRelativeHeight(float distance, LODGroup lodGroup)
    {
        float usedFov;

        if (useCustomFOV)
        {
            usedFov = customFOV;
        }
        else if (SceneView.lastActiveSceneView != null)
        {
            Camera sceneCamera = SceneView.lastActiveSceneView.camera;
            usedFov = sceneCamera.fieldOfView;
        }
        else
        {
            return 0;
        }

        float halfFovTan = Mathf.Tan(usedFov * 0.5f * Mathf.Deg2Rad);
        float worldSpaceSize = lodGroup.size;
        Vector3 scale = lodGroup.transform.lossyScale;
        float largestScale = Mathf.Max(scale.x, Mathf.Max(scale.y, scale.z));
        worldSpaceSize *= largestScale;
        float screenHeight = (worldSpaceSize * halfFovTan) / distance;
        return screenHeight;
    }
    private Mesh GetSubmesh(Mesh mesh, int submeshIndex)
    {
        if (submeshIndex < 0 || submeshIndex >= mesh.subMeshCount)
        {
            Debug.LogError("Invalid submesh index.");
            return null;
        }

        int[] indices = mesh.GetIndices(submeshIndex);
        int vertexCount = indices.Length;
        Vector3[] vertices = new Vector3[vertexCount];
        Vector2[] uv = new Vector2[vertexCount];
        Vector3[] normals = new Vector3[vertexCount];
        Vector4[] tangents = new Vector4[vertexCount];

        for (int i = 0; i < vertexCount; i++)
        {
            int index = indices[i];
            vertices[i] = mesh.vertices[index];
            uv[i] = mesh.uv[index];
            normals[i] = mesh.normals[index];
            tangents[i] = mesh.tangents[index];
        }

        Mesh submesh = new Mesh();
        submesh.vertices = vertices;
        submesh.uv = uv;
        submesh.normals = normals;
        submesh.tangents = tangents;
        submesh.triangles = Enumerable.Range(0, vertexCount).ToArray();

        return submesh;
    }

    private void UnpackNestedPrefab(GameObject gameObject)
    {
        while (PrefabUtility.IsPartOfPrefabInstance(gameObject))
        {
            GameObject root = PrefabUtility.GetOutermostPrefabInstanceRoot(gameObject);
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }
    }

    private void RemoveRendererFromLODGroup(Renderer renderer, LODGroup lodGroup)
    {
        LOD[] lods = lodGroup.GetLODs();
        for (int i = 0; i < lods.Length; i++)
        {
            List<Renderer> lodRenderers = lods[i].renderers.ToList();
            if (lodRenderers.Contains(renderer))
            {
                lodRenderers.Remove(renderer);
                lods[i].renderers = lodRenderers.ToArray();
            }
        }
        lodGroup.SetLODs(lods);
        UnityEditor.EditorUtility.SetDirty(lodGroup);
    }
    private void CloneFromSelectedLODLevel()
    {
        string clonedFromLODsName = "ClonedFromLODs";
        GameObject clonedFromLODsParent = GameObject.Find(clonedFromLODsName);

        if (clonedFromLODsParent == null)
        {
            clonedFromLODsParent = new GameObject(clonedFromLODsName);
        }

        foreach (GameObject go in Selection.gameObjects)
        {
            LODGroup[] lodGroups = go.GetComponentsInChildren<LODGroup>();

            foreach (LODGroup lodGroup in lodGroups)
            {
                Renderer[] renderers = null;
                int clonedLODIndex = -1;

                for (int lodIndex = selectedLODLevel; lodIndex >= 0; lodIndex--)
                {
                    if (lodIndex < lodGroup.lodCount)
                    {
                        renderers = lodGroup.GetLODs()[lodIndex].renderers;

                        if (renderers.Length > 0)
                        {
                            clonedLODIndex = lodIndex;
                            break;
                        }
                    }
                }

                // If no LOD level was found, clone the highest available level.
                if (renderers == null || renderers.Length == 0)
                {
                    clonedLODIndex = lodGroup.lodCount - 1;
                    renderers = lodGroup.GetLODs()[clonedLODIndex].renderers;
                }

                // Clone the renderers and maintain their positions, rotations, and scales.
                if (renderers.Length > 0)
                {
                    foreach (Renderer renderer in renderers)
                    {
                        if (renderer != null)
                        {
                            GameObject clonedGO = Instantiate(renderer.gameObject);
                            clonedGO.transform.SetPositionAndRotation(renderer.transform.position, renderer.transform.rotation);
                            clonedGO.transform.localScale = renderer.transform.lossyScale;

                            clonedGO.name = renderer.gameObject.name + "_LOD" + clonedLODIndex;
                            clonedGO.transform.SetParent(clonedFromLODsParent.transform, true);
                        }
                    }
                    lodGroup.gameObject.SetActive(false);
                }
            }
        }
    }
    public void ChangeChildrenTags(string newTag)
    {
        GameObject[] selectedObjects = Selection.gameObjects;
        int changedObjectsCount = 0;

        foreach (GameObject selectedObject in selectedObjects)
        {
            if (selectedObject != null)
            {
                if (EditorUtility.DisplayDialog("Change child tags", "Do you really want to change the tags of the selected objects?", "Change tags", "Cancel"))
                {
                    changedObjectsCount += ApplyActionToObjects(selectedObject, obj =>
                    {
                        Undo.RecordObject(obj, "Change Tag");
                        obj.tag = newTag;
                    });
                }
            }
        }

        Debug.Log("Changed tags for " + changedObjectsCount + " objects.");
    }

    public void ChangeChildrenLayers(int newLayer)
    {
        GameObject[] selectedObjects = Selection.gameObjects;
        int changedObjectsCount = 0;

        foreach (GameObject selectedObject in selectedObjects)
        {
            if (selectedObject != null)
            {
                if (EditorUtility.DisplayDialog("Change child layers", "Do you really want to change the layers of the selected objects?", "Change layers", "Cancel"))
                {
                    changedObjectsCount += ApplyActionToObjects(selectedObject, obj =>
                    {
                        Undo.RecordObject(obj, "Change Layer");
                        obj.layer = newLayer;
                    });
                }
            }
        }

        Debug.Log("Changed layers for " + changedObjectsCount + " objects.");
    }

    private int ApplyActionToObjects(GameObject obj, System.Action<GameObject> action)
    {
        int changedObjectsCount = 0;

        if (!changeOnlyObjectsWithColliders || obj.GetComponent<Collider>() != null)
        {
            action(obj);
            changedObjectsCount++;
        }

        foreach (Transform childTransform in obj.transform)
        {
            changedObjectsCount += ApplyActionToObjects(childTransform.gameObject, action);
        }

        return changedObjectsCount;
    }
    private void MakeTerrainClimbable()
    {
        Terrain[] terrains = GameObject.FindObjectsOfType<Terrain>();
        int climbableLayer = 30;

        foreach (Terrain terrain in terrains)
        {

            Undo.RecordObject(terrain.gameObject, "Make Terrain Climbable");
            terrain.gameObject.layer = climbableLayer;
            Debug.Log("Terrain " + terrain.gameObject.name + " is now climbable");

        }
    }
    private void ModifyComponents(bool enable)
    {
        if (enable)
        {
            modifiedComponentsEnable.Clear();
            originalComponentStatesEnable.Clear();
        }
        else
        {
            modifiedComponentsDisable.Clear();
            originalComponentStatesDisable.Clear();
        }

        int amount = 0;

        foreach (GameObject go in Selection.gameObjects)
        {
            foreach (Transform child in go.GetComponentsInChildren<Transform>())
            {
                Component component = child.gameObject.GetComponent(searchType);
                if (component != null)
                {
                    Behaviour behaviour = component as Behaviour;
                    if (behaviour != null)
                    {
                        if (behaviour.enabled != enable)
                        {
                            if (enable)
                            {
                                modifiedComponentsEnable.Add(behaviour);
                                originalComponentStatesEnable.Add(behaviour.enabled);
                            }
                            else
                            {
                                modifiedComponentsDisable.Add(behaviour);
                                originalComponentStatesDisable.Add(behaviour.enabled);
                            }

                            behaviour.enabled = enable;
                            amount++;
                        }
                    }
                }
            }
        }

        Debug.LogWarning(amount + " components " + (enable ? "enabled" : "disabled"));
    }
    private void UndoEnableComponents()
    {
        for (int i = 0; i < modifiedComponentsEnable.Count; i++)
        {
            Behaviour behaviour = modifiedComponentsEnable[i] as Behaviour;
            bool originalState = originalComponentStatesEnable[i];

            if (behaviour != null)
            {
                behaviour.enabled = originalState;
            }
        }

        modifiedComponentsEnable.Clear();
        originalComponentStatesEnable.Clear();

        Debug.LogWarning("Enabled components changes undone");
    }

    private void UndoDisableComponents()
    {
        for (int i = 0; i < modifiedComponentsDisable.Count; i++)
        {
            Behaviour behaviour = modifiedComponentsDisable[i] as Behaviour;
            bool originalState = originalComponentStatesDisable[i];

            if (behaviour != null)
            {
                behaviour.enabled = originalState;
            }
        }

        modifiedComponentsDisable.Clear();
        originalComponentStatesDisable.Clear();

        Debug.LogWarning("Disabled components changes undone");
    }


    private void ReplaceLODMaterials()
    {
        if (sourceMaterial == null)
        {
            Debug.LogError("Source Material is missing.");
            return;
        }

        if (!bakedMaterialCache.ContainsKey(sourceMaterial.name))
        {
            Debug.LogError("No baked material found for the source material.");
            return;
        }
        int affectedRenderersCount = 0;


        Material bakedMaterial = bakedMaterialCache[sourceMaterial.name];

        GameObject[] selectedObjects = Selection.gameObjects;
        foreach (GameObject obj in selectedObjects)
        {
            LODGroup[] lodGroups = obj.GetComponentsInChildren<LODGroup>();
            foreach (LODGroup lodGroup in lodGroups)
            {
                LOD[] lods = lodGroup.GetLODs();

                int startingLODIndex = (int)selectedLODLevel2;
                for (int i = startingLODIndex; i < lods.Length; i++)
                {
                    Renderer[] renderers = lods[i].renderers;
                    foreach (Renderer renderer in renderers)
                    {
                        // Record the renderer object before making changes to its materials
                        Undo.RecordObject(renderer, "Replace Material in LOD Group");

                        Material[] materials = renderer.sharedMaterials;
                        bool affectedRenderer = false;
                        for (int j = 0; j < materials.Length; j++)
                        {
                            if (materials[j] == sourceMaterial)
                            {
                                materials[j] = bakedMaterial;
                                affectedRenderer = true;
                            }
                        }
                        renderer.sharedMaterials = materials;

                        if (affectedRenderer)
                        {
                            affectedRenderersCount++;
                        }
                    }
                }
            }
        }
        Debug.Log("Affected Renderers: " + affectedRenderersCount);
    }



}
