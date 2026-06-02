using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

public class SpritePaletteEditor : EditorWindow
{
    enum Category { Tudo, Edificios, Unidades, Terreno, FX, UI }

    Category _category = Category.Tudo;
    Sprite _selected;
    bool _painting;

    float _scale = 1f;
    int _sortOrder = 0;
    float _snapSize = 0.5f;
    bool _useSnap = true;
    bool _firstFrameOnly = true;
    string _parentName = "SceneObjects";
    string _search = "";

    List<SpriteEntry> _all = new();
    List<SpriteEntry> _filtered = new();
    Vector2 _scroll;

    const float THUMB = 72f;
    const float PAD   = 4f;

    struct SpriteEntry { public string path; public Sprite sprite; public Texture2D preview; }

    [MenuItem("FiniConquest/Paleta de Sprites (Scene Builder)")]
    public static void Open() => GetWindow<SpritePaletteEditor>("Paleta de Sprites");

    void OnEnable()
    {
        titleContent = new GUIContent("Paleta de Sprites");
        AssetPreview.SetPreviewTextureCacheSize(512);
        LoadSprites();
        SceneView.duringSceneGui += OnSceneGUI;
        EditorApplication.update += CheckPreviewsReady;
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        EditorApplication.update -= CheckPreviewsReady;
        _painting = false;
    }

    // Called on Editor update tick — fills in previews and repaints once they arrive
    void CheckPreviewsReady()
    {
        bool anyNew = false;
        for (int i = 0; i < _filtered.Count; i++)
        {
            if (_filtered[i].preview != null) continue;
            var p = AssetPreview.GetAssetPreview(_filtered[i].sprite);
            if (p == null) continue;
            var e = _filtered[i]; e.preview = p; _filtered[i] = e;
            int ai = _all.FindIndex(x => x.sprite == _filtered[i].sprite);
            if (ai >= 0) { var a = _all[ai]; a.preview = p; _all[ai] = a; }
            anyNew = true;
        }
        if (anyNew) Repaint();
    }

    void LoadSprites()
    {
        _all.Clear();
        const string ROOT = "Assets/SPRITES E TEXTURES/Tiny Swords (Free Pack)";
        var guids = AssetDatabase.FindAssets("t:Sprite", new[] { ROOT });

        var seenPaths = new HashSet<string>();
        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var subSprites = AssetDatabase.LoadAllAssetsAtPath(path)
                             .OfType<Sprite>()
                             .OrderBy(s => s.name)
                             .ToArray();

            if (subSprites.Length == 0) continue;

            if (_firstFrameOnly)
            {
                if (seenPaths.Contains(path)) continue;
                seenPaths.Add(path);
                Sprite pick = subSprites.FirstOrDefault(s => s.name.ToLower().Contains("intact"))
                           ?? subSprites.FirstOrDefault(s => s.name.ToLower().Contains("idle"))
                           ?? subSprites[0];
                _all.Add(new SpriteEntry { path = path, sprite = pick });
            }
            else
            {
                foreach (var s in subSprites)
                    _all.Add(new SpriteEntry { path = path, sprite = s });
            }
        }
        ApplyFilter();
    }

    void ApplyFilter()
    {
        _filtered = _all.Where(e =>
        {
            if (_category != Category.Tudo && PathCategory(e.path) != _category) return false;
            if (_search.Length > 0 && !e.sprite.name.ToLower().Contains(_search.ToLower())) return false;
            return true;
        }).ToList();
    }

    Category PathCategory(string p)
    {
        if (p.Contains("/Buildings/") || p.Contains("/Factions/")) return Category.Edificios;
        if (p.Contains("/Units/"))     return Category.Unidades;
        if (p.Contains("/Terrain/") || p.Contains("/Tileset/") || p.Contains("/Tiles/")) return Category.Terreno;
        if (p.Contains("/Particle")  || p.Contains("/FX/") || p.Contains("/Effects/"))  return Category.FX;
        if (p.Contains("/UI/"))        return Category.UI;
        return Category.Tudo;
    }

    void OnGUI()
    {
        DrawToolbar();
        DrawSettings();
        DrawSelectedBar();
        DrawGrid();
    }

    void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        foreach (Category c in System.Enum.GetValues(typeof(Category)))
        {
            bool was = _category == c;
            bool now = GUILayout.Toggle(was, c.ToString(), EditorStyles.toolbarButton);
            if (now && !was) { _category = c; ApplyFilter(); }
        }
        GUILayout.FlexibleSpace();
        bool wasFf = _firstFrameOnly;
        _firstFrameOnly = GUILayout.Toggle(_firstFrameOnly, "1a Frame", EditorStyles.toolbarButton, GUILayout.Width(60));
        if (_firstFrameOnly != wasFf) LoadSprites();
        if (GUILayout.Button("Reload", EditorStyles.toolbarButton, GUILayout.Width(50))) LoadSprites();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        GUILayout.Label("Busca:", GUILayout.Width(42));
        string newSearch = EditorGUILayout.TextField(_search, EditorStyles.toolbarSearchField);
        if (newSearch != _search) { _search = newSearch; ApplyFilter(); }
        if (GUILayout.Button("X", EditorStyles.toolbarButton, GUILayout.Width(22))) { _search = ""; ApplyFilter(); }
        EditorGUILayout.EndHorizontal();
    }

    void DrawSettings()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
        _useSnap = EditorGUILayout.ToggleLeft("Snap", _useSnap, GUILayout.Width(55));
        _snapSize = EditorGUILayout.FloatField(_snapSize, GUILayout.Width(36));
        GUILayout.Space(6);
        GUILayout.Label("Escala:", GUILayout.Width(46));
        _scale = EditorGUILayout.FloatField(_scale, GUILayout.Width(36));
        GUILayout.Space(6);
        GUILayout.Label("Ordem:", GUILayout.Width(46));
        _sortOrder = EditorGUILayout.IntField(_sortOrder, GUILayout.Width(36));
        GUILayout.Space(6);
        GUILayout.Label("Parent:", GUILayout.Width(44));
        _parentName = EditorGUILayout.TextField(_parentName, GUILayout.Width(90));
        EditorGUILayout.EndHorizontal();
    }

    void DrawSelectedBar()
    {
        if (_selected == null) return;
        EditorGUILayout.BeginHorizontal(GUI.skin.box);
        GUI.backgroundColor = _painting ? new Color(0.3f, 1f, 0.3f) : new Color(0.9f, 0.9f, 0.9f);
        if (GUILayout.Button(_painting ? "COLOCANDO  (Shift=multiplos | ESC=sair)" : "Colocar na Cena", GUILayout.Height(26)))
        {
            _painting = !_painting;
            if (_painting) SceneView.lastActiveSceneView?.Focus();
        }
        GUI.backgroundColor = Color.white;
        Texture2D prev = AssetPreview.GetAssetPreview(_selected);
        if (prev != null) GUILayout.Label(prev, GUILayout.Width(26), GUILayout.Height(26));
        GUILayout.Label(_selected.name, EditorStyles.boldLabel);
        EditorGUILayout.EndHorizontal();
    }

    void DrawGrid()
    {
        if (_filtered.Count == 0)
        {
            EditorGUILayout.HelpBox("Nenhum sprite encontrado.", MessageType.Info);
            return;
        }

        float panelW = position.width - 20;
        int cols = Mathf.Max(1, (int)(panelW / (THUMB + PAD * 2)));

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        int idx = 0;
        while (idx < _filtered.Count)
        {
            EditorGUILayout.BeginHorizontal();
            for (int c = 0; c < cols && idx < _filtered.Count; c++, idx++)
            {
                var item = _filtered[idx];

                if (item.preview == null)
                {
                    var p = AssetPreview.GetAssetPreview(item.sprite);
                    if (p != null)
                    {
                        var e2 = item; e2.preview = p;
                        _filtered[idx] = e2;
                        int ai = _all.FindIndex(x => x.sprite == item.sprite);
                        if (ai >= 0) { var a2 = _all[ai]; a2.preview = p; _all[ai] = a2; }
                    }
                }

                bool isSel = _selected == item.sprite;
                float totalW = THUMB + PAD * 2;
                float totalH = THUMB + PAD * 2 + 14;
                Rect btnRect = GUILayoutUtility.GetRect(totalW, totalH, GUILayout.Width(totalW));

                EditorGUI.DrawRect(btnRect,
                    isSel ? new Color(0.25f, 0.6f, 1f, 0.55f) : new Color(0.18f, 0.18f, 0.18f, 0.4f));

                Rect thumbR = new Rect(btnRect.x + PAD, btnRect.y + PAD, THUMB, THUMB);
                if (item.preview != null)
                    GUI.DrawTexture(thumbR, item.preview, ScaleMode.ScaleToFit, true);
                else
                    GUI.Label(thumbR, "...", EditorStyles.centeredGreyMiniLabel);

                GUI.Label(new Rect(btnRect.x, btnRect.y + THUMB + PAD + 1, totalW, 13),
                    item.sprite.name, EditorStyles.centeredGreyMiniLabel);

                if (Event.current.type == EventType.MouseDown && btnRect.Contains(Event.current.mousePosition))
                {
                    _selected = item.sprite;
                    _painting = true;
                    SceneView.lastActiveSceneView?.Focus();
                    Event.current.Use();
                }
            }
            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.HelpBox(_filtered.Count + " sprites  |  Clique num sprite para comecar a colocar.", MessageType.None);
    }

    void OnSceneGUI(SceneView sv)
    {
        if (!_painting || _selected == null) return;

        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

        Event e = Event.current;

        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
        {
            _painting = false;
            e.Use();
            Repaint();
            sv.Repaint();
            return;
        }

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        Vector3 worldPos = ray.origin;
        worldPos.z = 0f;

        if (_useSnap)
        {
            worldPos.x = Mathf.Round(worldPos.x / _snapSize) * _snapSize;
            worldPos.y = Mathf.Round(worldPos.y / _snapSize) * _snapSize;
        }

        float ppu = _selected.pixelsPerUnit > 0 ? _selected.pixelsPerUnit : 48f;
        float hw = (_selected.rect.width  / ppu) * _scale * 0.5f;
        float hh = (_selected.rect.height / ppu) * _scale * 0.5f;

        Handles.color = new Color(0.2f, 0.85f, 1f, 0.9f);
        Vector3[] box = {
            worldPos + new Vector3(-hw, -hh, 0),
            worldPos + new Vector3( hw, -hh, 0),
            worldPos + new Vector3( hw,  hh, 0),
            worldPos + new Vector3(-hw,  hh, 0),
            worldPos + new Vector3(-hw, -hh, 0),
        };
        Handles.DrawPolyLine(box);
        Handles.DrawWireDisc(worldPos, Vector3.forward, 0.08f);

        Handles.color = Color.white;
        Handles.Label(worldPos + new Vector3(hw + 0.1f, hh, 0),
            _selected.name + "\n(" + worldPos.x.ToString("0.0") + ", " + worldPos.y.ToString("0.0") + ")",
            EditorStyles.miniLabel);

        if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0 && !e.alt)
        {
            if (e.type == EventType.MouseDown || e.shift)
            {
                PlaceSprite(worldPos);
                if (e.type == EventType.MouseDown && !e.shift)
                    _painting = false;
                e.Use();
            }
        }

        sv.Repaint();
    }

    void PlaceSprite(Vector3 pos)
    {
        GameObject parent = GameObject.Find(_parentName);
        if (parent == null)
        {
            parent = new GameObject(_parentName);
            Undo.RegisterCreatedObjectUndo(parent, "Create Parent");
        }

        var go = new GameObject(_selected.name);
        Undo.RegisterCreatedObjectUndo(go, "Place " + _selected.name);
        go.transform.SetParent(parent.transform, true);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * _scale;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _selected;
        sr.sortingOrder = _sortOrder;

        Selection.activeGameObject = go;
        EditorUtility.SetDirty(go);
        UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
    }
}
