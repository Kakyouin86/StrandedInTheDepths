#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// (2026-12-17 #STRANDED-SETTINGS1) Inspector of StrandedInTheDepthsSettings (Assets/Resources/StrandedInTheDepthsSettings.asset),
/// opened by Tools ▸ Stranded In The Depths Settings. Same as the other games' settings: every field with its header and tooltip
/// (one that does nothing now is hidden, and each test button is under its field; "Restore Defaults" on top, drawn in the header by SettingsResetDefaultsHeader), then
/// "QA cheats (Play only)": every button of the cheat panel except Go to scene, same sections, order and labels, as
/// coloured rows. Each row calls StrandedInTheDepthsCheatPanel.Do / PickSpeed, the same code the panel's buttons call, so the
/// two can never drift. Repaints at ~10 Hz in Play only.
/// </summary>
[CustomEditor(typeof(StrandedInTheDepthsSettings))]
public class StrandedInTheDepthsSettingsEditor : Editor
{
    static readonly Color Jade = new Color(0.35f, 0.85f, 0.45f);
    static readonly Color Sky = new Color(0.30f, 0.75f, 0.98f);
    static readonly Color Ember = new Color(0.98f, 0.55f, 0.18f);
    static readonly Color Gold = new Color(0.98f, 0.82f, 0.25f);
    static readonly Color Violet = new Color(0.72f, 0.55f, 0.98f);
    static readonly Color On = new Color(0.25f, 0.95f, 0.40f);

    const float TitleWidth = 70f;

    public override void OnInspectorGUI()
    {
        // Live ON switches and "Last:" line in Play at ~10 Hz; nothing in Edit mode.
        InspectorLiveRepaint.Keep(this);

        DrawFieldsWithTests(serializedObject); // (#SETTINGS-TEST-PLACE1) each test right under its fields

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("QA cheats (Play only)", EditorStyles.boldLabel);
        DrawCheats();
    }

    /// <summary>(Rev-2026-12-18 #SETTINGS-TEST-PLACE1) Leo: "por que eso lo pones TAN abajo cuando los cheats estan arriba? no
    /// tiene sentido". Every field as DrawDefaultInspector drew it (headers, tooltips, sliders), each test button right
    /// after the field it tests instead of at the very end.</summary>
    static void DrawFieldsWithTests(SerializedObject so)
    {
        so.UpdateIfRequiredOrScript();
        var settings = (StrandedInTheDepthsSettings)so.targetObject;
        SerializedProperty it = so.GetIterator();
        bool enterChildren = true;
        while (it.NextVisible(enterChildren))
        {
            enterChildren = false;
            if (DoesNothingNow(it.propertyPath, settings))
                continue;
            using (new EditorGUI.DisabledScope(it.propertyPath == "m_Script"))
                EditorGUILayout.PropertyField(it, true);
            if (it.propertyPath == "cheatSoundClips")
                DrawCheatSoundTest();
            if (it.propertyPath == "levelDarkness")
                DrawFadeTest();
        }
        so.ApplyModifiedProperties();
    }

    /// <summary>(2026-12-24 #SETTINGS-HIDE1) A field that changes nothing with the other options as they are now. Hidden only: its
    /// value stays.</summary>
    static bool DoesNothingNow(string field, StrandedInTheDepthsSettings s)
    {
        switch (field)
        {
            case nameof(StrandedInTheDepthsSettings.cheatPanelKey):
                return s.cheatPanel == StrandedInTheDepthsSettings.OnOff.Off;
            case nameof(StrandedInTheDepthsSettings.cheatSound):
                return s.typedCheatCodes == StrandedInTheDepthsSettings.OnOff.Off;
            case nameof(StrandedInTheDepthsSettings.cheatVolume):
            case nameof(StrandedInTheDepthsSettings.cheatSoundClips):
                return s.typedCheatCodes == StrandedInTheDepthsSettings.OnOff.Off
                    || s.cheatSound == StrandedInTheDepthsSettings.CheatSoundMode.Off;
            case nameof(StrandedInTheDepthsSettings.vibrationStrength):
                return s.vibration == StrandedInTheDepthsSettings.VibrationMode.Off;
            case nameof(StrandedInTheDepthsSettings.engineVibration):
                return s.vibration == StrandedInTheDepthsSettings.VibrationMode.Off
                    || s.vibration == StrandedInTheDepthsSettings.VibrationMode.PhoneOnly;
            case nameof(StrandedInTheDepthsSettings.outOfLevelMargin):
                return s.outOfLevel == StrandedInTheDepthsSettings.OutOfLevelRule.Nothing;
            case nameof(StrandedInTheDepthsSettings.socialIconRow):
                return s.socialIcons == StrandedInTheDepthsSettings.SocialIconsMode.Hidden;
            default:
                return false;
        }
    }

    /// <summary>(#STRANDED-FADE1) "Test the fade": plays the level's fade from black again, ending at Level Darkness.
    /// Play only, in a level (it needs the level's HUD); it does not need the cheat panel.</summary>
    static void DrawFadeTest()
    {
        bool inLevel = Application.isPlaying && UIController.instance != null;
        using (new EditorGUI.DisabledScope(!inLevel))
        using (Row("Levels", Gold))
        {
            if (Tinted("Test the fade", Gold, false, "Plays the fade from black of the start of the level again, from full black "
                + "down to Level Darkness (the slider above). Move the slider after it: the level follows it at once. Play only, in a level."))
                UIController.instance.ReplayFadeFromBlack();
        }
        if (!inLevel)
            EditorGUILayout.HelpBox("Test the fade: enter Play and open a level (Level 01 to Level 07).", MessageType.None);
    }

    /// <summary>(2026-12-18 #CHEAT-SFX1) "Test the cheat sound": plays Cheat Sound at Cheat Volume, as a typed code does.
    /// Play only (any scene).</summary>
    static void DrawCheatSoundTest()
    {
        bool playing = Application.isPlaying;
        using (new EditorGUI.DisabledScope(!playing))
        using (Row("Sound", Violet))
        {
            if (Tinted("Test the cheat sound", Violet, false, "Plays the Cheat Sound chosen above at Cheat Volume, the same as "
                + "typing IDKFA or IDDQD. Change the choice and press again to compare. Play only."))
                StrandedCheatSound.Play();
        }
        if (!playing)
            EditorGUILayout.HelpBox("Test the cheat sound: enter Play (any scene).", MessageType.None);
    }

    /// <summary>The cheat panel's sections in its order: Level, Rocket, Run, Speed, Screen (Go to scene stays in the panel).</summary>
    static void DrawCheats()
    {
        bool ready = Application.isPlaying && StrandedInTheDepthsCheatPanel.Ready;
        string last = ready ? StrandedInTheDepthsCheatPanel.LastStatus : "";
        string note = "The same cheats as the cheat panel (the panel also has Go to scene).";
        if (!Application.isPlaying)
            note += "\nEnter Play, then use these.";
        else if (!ready)
            note += "\nCheat Panel is Off (now or when Play started): these need it On.";
        if (!string.IsNullOrEmpty(last))
            note += "\nLast: " + last;
        EditorGUILayout.HelpBox(note, ready ? MessageType.None : MessageType.Info);

        using (new EditorGUI.DisabledScope(!ready))
        {
            using (Row("Level", Jade))
            {
                Do(StrandedInTheDepthsCheatPanel.Cheat.NextLevel, Jade);
                Do(StrandedInTheDepthsCheatPanel.Cheat.RestartLevel, Jade);
                Do(StrandedInTheDepthsCheatPanel.Cheat.FinishLevel, Jade);
            }

            using (Row("Rocket", Ember))
            {
                Switch(StrandedInTheDepthsCheatPanel.Cheat.NoCrash, Ember);
                Switch(StrandedInTheDepthsCheatPanel.Cheat.InfiniteFuel, Ember);
                Do(StrandedInTheDepthsCheatPanel.Cheat.Refuel, Ember);
            }

            using (Row("Run", Violet))
                Do(StrandedInTheDepthsCheatPanel.Cheat.ResetRun, Violet);

            using (Row("Speed", Sky))
            {
                float[] speeds = StrandedInTheDepthsCheatPanel.SpeedChoices;
                for (int i = 0; i < speeds.Length; i++)
                {
                    bool on = ready && Mathf.Approximately(StrandedInTheDepthsCheatPanel.CurrentSpeed, speeds[i]);
                    if (Tinted(StrandedInTheDepthsCheatPanel.SpeedLabel(speeds[i]), on ? On : Sky, true, "Game speed " + StrandedInTheDepthsCheatPanel.SpeedLabel(speeds[i]) + "."))
                        StrandedInTheDepthsCheatPanel.PickSpeed(speeds[i]);
                }
            }

            using (Row("Screen", Gold))
                Switch(StrandedInTheDepthsCheatPanel.Cheat.HideUi, Gold);
        }
    }

    /// <summary>A coloured row: the section name in its colour on the left, the buttons after it.</summary>
    static EditorGUILayout.HorizontalScope Row(string title, Color color)
    {
        var scope = new EditorGUILayout.HorizontalScope();
        Color prev = GUI.contentColor;
        GUI.contentColor = color;
        EditorGUILayout.LabelField(title, GUILayout.Width(TitleWidth));
        GUI.contentColor = prev;
        return scope;
    }

    static GUIStyle s_narrow;

    static bool Tinted(string label, Color color, bool narrow, string tip)
    {
        if (narrow && s_narrow == null)
        {
            // Eight speed buttons on one row: 2 px side padding keeps "x0.25" readable (as in the panel).
            GUIStyle b = GUI.skin.button;
            s_narrow = new GUIStyle(b) { padding = new RectOffset(2, 2, b.padding.top, b.padding.bottom) };
        }
        Color was = GUI.backgroundColor;
        GUI.backgroundColor = color;
        // Equal parts per row whatever the text says.
        bool clicked = GUILayout.Button(new GUIContent(label, tip), narrow ? s_narrow : GUI.skin.button,
            GUILayout.Height(22), GUILayout.MinWidth(0f), GUILayout.MaxWidth(10000f));
        GUI.backgroundColor = was;
        return clicked;
    }

    static void Do(StrandedInTheDepthsCheatPanel.Cheat cheat, Color color)
    {
        using (new EditorGUI.DisabledScope(!StrandedInTheDepthsCheatPanel.CanDo(cheat)))
        {
            if (Tinted(StrandedInTheDepthsCheatPanel.Label(cheat), color, false, CheatTip(cheat)))
                StrandedInTheDepthsCheatPanel.Do(cheat);
        }
    }

    /// <summary>OFF = the row colour darkened, ON = bright green. The label is the panel's own (it says the state).</summary>
    static void Switch(StrandedInTheDepthsCheatPanel.Cheat cheat, Color color)
    {
        bool on = StrandedInTheDepthsCheatPanel.IsOn(cheat);
        using (new EditorGUI.DisabledScope(!StrandedInTheDepthsCheatPanel.CanDo(cheat)))
        {
            if (Tinted(StrandedInTheDepthsCheatPanel.Label(cheat), on ? On : Color.Lerp(color, Color.black, 0.45f), false, CheatTip(cheat)))
                StrandedInTheDepthsCheatPanel.Do(cheat);
        }
    }

    /// <summary>The tooltip of a QA cheats button: what it does, and that it is the panel's own button.</summary>
    static string CheatTip(StrandedInTheDepthsCheatPanel.Cheat cheat)
    {
        return StrandedInTheDepthsCheatPanel.Explain(cheat) + "\nThe cheat panel's \"" + StrandedInTheDepthsCheatPanel.Label(cheat)
            + "\" button: the same code, the same status message (Last:) and the same log. Play only.";
    }
}
#endif
