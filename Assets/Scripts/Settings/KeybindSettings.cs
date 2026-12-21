using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;

public static class KeybindSettings
{
    private const string UpKey = "Keybind_Up";
    private const string DownKey = "Keybind_Down";
    private const string LeftKey = "Keybind_Left";
    private const string RightKey = "Keybind_Right";
    private const string JumpKey = "Keybind_Jump";
    private const string DashKey = "Keybind_Dash";
    private const string LightAttackKey = "Keybind_LightAttack";
    private const string HeavyAttackKey = "Keybind_HeavyAttack";
    private const string WispFlameKey = "Keybind_WispFlame";
    private const string SoulRendKey = "Keybind_SoulRend";
    private const string WallClingKey = "Keybind_WallCling";

    private const string PlayerMapName = "Player";
    private const string KeyboardMouseStoreKey = "InputOverrides.KeyboardMouse.v1";
    private const string GamepadStoreKey = "InputOverrides.Gamepad.v1";
    private const string LegacyMigrationKey = "InputOverrides.LegacyKeyboardMouseMigration.v1";

    private const int StoreVersion = 1;

    public const string KeyboardMouseCategory = "KeyboardMouse";
    public const string GamepadCategory = "Gamepad";

    public static string Up => PlayerPrefs.GetString(UpKey, "<Keyboard>/w");
    public static string Down => PlayerPrefs.GetString(DownKey, "<Keyboard>/s");
    public static string Left => PlayerPrefs.GetString(LeftKey, "<Keyboard>/a");
    public static string Right => PlayerPrefs.GetString(RightKey, "<Keyboard>/d");
    public static string Jump => PlayerPrefs.GetString(JumpKey, "<Keyboard>/space");
    public static string Dash => PlayerPrefs.GetString(DashKey, "<Keyboard>/leftShift");
    public static string LightAttack => PlayerPrefs.GetString(LightAttackKey, "<Mouse>/leftButton");
    public static string HeavyAttack => PlayerPrefs.GetString(HeavyAttackKey, "<Mouse>/rightButton");
    public static string WispFlame => PlayerPrefs.GetString(WispFlameKey, "<Keyboard>/q");
    public static string SoulRend => PlayerPrefs.GetString(SoulRendKey, "<Keyboard>/e");
    public static string WallCling => PlayerPrefs.GetString(WallClingKey, "<Keyboard>/leftCtrl");

    [Serializable]
    public sealed class BindingOverrideStore
    {
        public int version;
        public string deviceCategory;
        public List<BindingOverrideRecord> bindings = new List<BindingOverrideRecord>();

        // Invalid records are retained here during recovery so they do not
        // compete with a validated active record for the same binding ID.
        public List<BindingOverrideRecord> rejectedBindings = new List<BindingOverrideRecord>();
    }

    [Serializable]
    public sealed class BindingOverrideRecord
    {
        public string bindingId;
        public string actionName;
        public string defaultPathAtSave;
        public string overridePath;
        public string overrideInteractions;
        public string overrideProcessors;
    }

    private enum ControlRequirement
    {
        ButtonAction,
        ButtonCompositePart,
        Vector2Action
    }

    private sealed class BindingDefinition
    {
        public readonly string id;
        public readonly string actionName;
        public readonly string defaultPath;
        public readonly string deviceCategory;
        public readonly string legacyPreferenceKey;
        public readonly ControlRequirement controlRequirement;

        public BindingDefinition(
            string id,
            string actionName,
            string defaultPath,
            string deviceCategory,
            ControlRequirement controlRequirement,
            string legacyPreferenceKey = null)
        {
            this.id = id;
            this.actionName = actionName;
            this.defaultPath = defaultPath;
            this.deviceCategory = deviceCategory;
            this.controlRequirement = controlRequirement;
            this.legacyPreferenceKey = legacyPreferenceKey;
        }
    }

    private sealed class StoreReadResult
    {
        public BindingOverrideStore store;
        public bool valid;
        public bool existed;
        public string originalJson;
        public HashSet<Guid> conflictingBindingIds = new HashSet<Guid>();
    }

    private static readonly BindingDefinition[] BindingDefinitions =
    {
        // Keyboard WASD composite parts: legacy migration targets.
        new BindingDefinition(
            "e2062cb9-1b15-46a2-838c-2f8d72a0bdd9",
            "Move", "<Keyboard>/w", KeyboardMouseCategory,
            ControlRequirement.ButtonCompositePart, UpKey),
        new BindingDefinition(
            "6add727b-3bbd-4477-9071-a1bcb46dbaf6",
            "Move", "<Keyboard>/s", KeyboardMouseCategory,
            ControlRequirement.ButtonCompositePart, DownKey),
        new BindingDefinition(
            "5f1d6316-91fe-4378-bb95-d8db09e922cf",
            "Move", "<Keyboard>/a", KeyboardMouseCategory,
            ControlRequirement.ButtonCompositePart, LeftKey),
        new BindingDefinition(
            "3147a127-a55e-46a3-9a4f-1e40b4396de1",
            "Move", "<Keyboard>/d", KeyboardMouseCategory,
            ControlRequirement.ButtonCompositePart, RightKey),

        // Additional arrow-key composite parts; not legacy migration targets.
        new BindingDefinition(
            "8180e8bd-4097-4f4e-ab88-4523101a6ce9",
            "Move", "<Keyboard>/upArrow", KeyboardMouseCategory,
            ControlRequirement.ButtonCompositePart),
        new BindingDefinition(
            "55c2f55f-5c50-4ad5-9304-0d4b454da39a",
            "Move", "<Keyboard>/downArrow", KeyboardMouseCategory,
            ControlRequirement.ButtonCompositePart),
        new BindingDefinition(
            "e9cc31ed-df01-40ee-8aae-f38f4662a417",
            "Move", "<Keyboard>/leftArrow", KeyboardMouseCategory,
            ControlRequirement.ButtonCompositePart),
        new BindingDefinition(
            "6f1cf2e2-83bb-4a1a-9782-a9c70a65800c",
            "Move", "<Keyboard>/rightArrow", KeyboardMouseCategory,
            ControlRequirement.ButtonCompositePart),

        // Keyboard/Mouse actions.
        new BindingDefinition(
            "05f6913d-c316-48b2-a6bb-e225f14c7960",
            "LightAttack", "<Mouse>/leftButton", KeyboardMouseCategory,
            ControlRequirement.ButtonAction, LightAttackKey),
        new BindingDefinition(
            "36e52cba-0905-478e-a818-f4bfcb9f3b9a",
            "HeavyAttack", "<Mouse>/rightButton", KeyboardMouseCategory,
            ControlRequirement.ButtonAction, HeavyAttackKey),
        new BindingDefinition(
            "eb40bb66-4559-4dfa-9a2f-820438abb426",
            "Jump", "<Keyboard>/space", KeyboardMouseCategory,
            ControlRequirement.ButtonAction, JumpKey),
        new BindingDefinition(
            "f2e9ba44-c423-42a7-ad56-f20975884794",
            "Dash", "<Keyboard>/leftShift", KeyboardMouseCategory,
            ControlRequirement.ButtonAction, DashKey),
        new BindingDefinition(
            "1534dc16-a6aa-499d-9c3a-22b47347b52a",
            "WispFlame", "<Keyboard>/q", KeyboardMouseCategory,
            ControlRequirement.ButtonAction, WispFlameKey),
        new BindingDefinition(
            "cbac6039-9c09-46a1-b5f2-4e5124ccb5ed",
            "SoulRend", "<Keyboard>/e", KeyboardMouseCategory,
            ControlRequirement.ButtonAction, SoulRendKey),
        new BindingDefinition(
            "1c04ea5f-b012-41d1-a6f7-02e963b52893",
            "Interact", "<Keyboard>/f", KeyboardMouseCategory,
            ControlRequirement.ButtonAction),
        new BindingDefinition(
            "19e06cf9-a717-4db1-9fbf-f987236b29f5",
            "WallCling", "<Keyboard>/leftCtrl", KeyboardMouseCategory,
            ControlRequirement.ButtonAction),

        // Gamepad Move actions.
        new BindingDefinition(
            "978bfe49-cc26-4a3d-ab7b-7d7a29327403",
            "Move", "<Gamepad>/leftStick", GamepadCategory,
            ControlRequirement.Vector2Action),
        new BindingDefinition(
            "bcc898e6-f773-40c7-9e64-6058ff993482",
            "Move", "<Gamepad>/dpad", GamepadCategory,
            ControlRequirement.Vector2Action),

        // Gamepad button actions; triggers are scalar AxisControls.
        new BindingDefinition(
            "143bb1cd-cc10-4eca-a2f0-a3664166fe91",
            "LightAttack", "<Gamepad>/rightShoulder", GamepadCategory,
            ControlRequirement.ButtonAction),
        new BindingDefinition(
            "4f4649ac-64a8-4a73-af11-b3faef356a4d",
            "HeavyAttack", "<Gamepad>/leftShoulder", GamepadCategory,
            ControlRequirement.ButtonAction),
        new BindingDefinition(
            "daba33a1-ad0c-4742-a909-43ad1cdfbeb6",
            "Jump", "<Gamepad>/buttonSouth", GamepadCategory,
            ControlRequirement.ButtonAction),
        new BindingDefinition(
            "8cbb2f4b-a784-49cc-8d5e-c010b8c7f4e6",
            "Dash", "<Gamepad>/buttonEast", GamepadCategory,
            ControlRequirement.ButtonAction),
        new BindingDefinition(
            "25060bbd-a3a6-476e-8fba-45ae484aad05",
            "WispFlame", "<Gamepad>/rightTrigger", GamepadCategory,
            ControlRequirement.ButtonAction),
        new BindingDefinition(
            "e15ca19d-e649-4852-97d5-7fe8ccc44e94",
            "SoulRend", "<Gamepad>/leftTrigger", GamepadCategory,
            ControlRequirement.ButtonAction),
        new BindingDefinition(
            "b3f66d0b-7751-423f-908b-a11c5bd95930",
            "Interact", "<Gamepad>/buttonNorth", GamepadCategory,
            ControlRequirement.ButtonAction),
        new BindingDefinition(
            "2f2cde20-f474-442a-b881-8d127655664b",
            "WallCling", "<Gamepad>/buttonWest", GamepadCategory,
            ControlRequirement.ButtonAction)
    };

    /// <summary>
    /// Clears known in-memory Player overrides, migrates legacy preferences
    /// when safe, then applies valid stores. Call before enabling Player.
    /// </summary>
    public static bool LoadAndApplyOverrides(InputActionAsset inputActionsAsset)
    {
        if (inputActionsAsset == null)
        {
            Debug.LogError(
                "Cannot load binding overrides: InputActionAsset is null.");
            return false;
        }

        InputActionMap playerMap;

        try
        {
            playerMap = inputActionsAsset.FindActionMap(
                "Player",
                throwIfNotFound: true);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "Cannot load binding overrides: Player map not found. " +
                exception.Message);
            return false;
        }

        // Clear known in-memory overrides even if their store is invalid.
        // This prevents stale known overrides on a shared asset from surviving
        // a scene reload when no usable configuration can be loaded.
        bool keyboardMouseCleared =
            ClearCategoryOverrides(playerMap, KeyboardMouseCategory);
        bool gamepadCleared =
            ClearCategoryOverrides(playerMap, GamepadCategory);

        StoreReadResult keyboardMouse =
            ReadStore(KeyboardMouseStoreKey, KeyboardMouseCategory);
        StoreReadResult gamepad =
            ReadStore(GamepadStoreKey, GamepadCategory);

        if (keyboardMouse.valid && keyboardMouseCleared)
        {
            TryMigrateLegacyPreferences(playerMap, keyboardMouse);

            if (keyboardMouse.valid)
                ApplyStore(playerMap, keyboardMouse);
        }
        else if (!keyboardMouse.valid)
        {
            Debug.LogWarning("Keyboard/Mouse store is malformed or unsupported. " + "It was preserved and not applied.");
        }

        if (gamepad.valid && gamepadCleared)
            ApplyStore(playerMap, gamepad);
        else if (!gamepad.valid)
            Debug.LogWarning("Gamepad store is malformed or unsupported. " + "It was preserved and not applied.");

        return keyboardMouse.valid &&
               gamepad.valid &&
               keyboardMouseCleared &&
               gamepadCleared;
    }

    /// <summary>
    /// Applies and persists a single validated override on a Player binding.
    /// </summary>
    public static bool SaveBindingOverride(InputActionMap playerMap, string bindingId, string deviceCategory, string overridePath)
    {
        if (!IsPlayerMap(playerMap) || !Guid.TryParse(bindingId, out Guid id))
        {
            Debug.LogWarning("Cannot save override: invalid Player map or binding ID.");
            return false;
        }

        BindingDefinition definition = FindDefinition(id);

        if (definition == null ||
            !string.Equals(
                definition.deviceCategory,
                deviceCategory,
                StringComparison.Ordinal) ||
            !TryResolveBinding(playerMap, definition, out InputBinding binding) ||
            !IsValidControlPath(overridePath, definition))
        {
            Debug.LogWarning(
                $"Override validation failed for binding '{bindingId}'.");
            return false;
        }

        StoreReadResult currentStore =
            ReadStore(GetStoreKey(deviceCategory), deviceCategory);

        if (!currentStore.valid)
        {
            Debug.LogWarning(
                $"The {deviceCategory} store is invalid and was not overwritten.");
            return false;
        }

        BindingOverrideStore updatedStore = CloneStore(currentStore.store);
        bool returningToDefault = string.Equals(
            binding.path,
            overridePath,
            StringComparison.OrdinalIgnoreCase);

        if (HasAnyRecord(updatedStore, id) &&
            !HasOneValidRecord(
                playerMap,
                updatedStore,
                currentStore.conflictingBindingIds,
                definition,
                id))
        {
            QuarantineRecords(
                updatedStore,
                currentStore.conflictingBindingIds,
                id);
        }

        if (returningToDefault)
        {
            RemoveRecord(updatedStore, id);
        }
        else
        {
            UpsertRecord(
                updatedStore,
                new BindingOverrideRecord
                {
                    bindingId = id.ToString("D"),
                    actionName = definition.actionName,
                    defaultPathAtSave = definition.defaultPath,
                    overridePath = overridePath
                });
        }

        try
        {
            int matches = returningToDefault
                ? playerMap.ApplyBindingOverride(new InputBinding { id = id })
                : playerMap.ApplyBindingOverride(
                    new InputBinding
                    {
                        id = id,
                        overridePath = overridePath
                    });

            if (matches != 1)
            {
                Debug.LogError(
                    $"Applying override for '{bindingId}' matched {matches} bindings.");
                return false;
            }
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Applying override for '{bindingId}' failed. " +
                exception.Message);
            return false;
        }

        if (WriteStore(
                updatedStore,
                deviceCategory,
                currentStore.existed,
                currentStore.originalJson))
        {
            return true;
        }

        bool rolledBack = RestoreBindingState(playerMap, id, binding);

        Debug.LogError(
            rolledBack
                ? $"Saving the {deviceCategory} store failed. " +
                  "The runtime binding was rolled back."
                : $"Saving the {deviceCategory} store failed, and runtime " +
                  $"rollback also failed for '{bindingId}'.");

        return false;
    }

    public static bool RestoreKeyboardMouseDefaults(InputActionMap playerMap)
    {
        return RestoreCategoryDefaults(playerMap, KeyboardMouseCategory);
    }

    public static bool RestoreGamepadDefaults(InputActionMap playerMap)
    {
        return RestoreCategoryDefaults(playerMap, GamepadCategory);
    }

    // Existing public API retained for KeybindUIController compatibility.
    public static void SetKey(string action, string bindingPath)
    {
        string preference = action switch
        {
            "Up" => UpKey,
            "Down" => DownKey,
            "Left" => LeftKey,
            "Right" => RightKey,
            "Jump" => JumpKey,
            "Dash" => DashKey,
            "LightAttack" => LightAttackKey,
            "HeavyAttack" => HeavyAttackKey,
            "WispFlame" => WispFlameKey,
            "SoulRend" => SoulRendKey,
            "WallCling" => WallClingKey,
            _ => null
        };

        if (preference == null)
            return;

        PlayerPrefs.SetString(preference, bindingPath);
        PlayerPrefs.Save();
    }

    // Preserved legacy behavior: this has no map reference and only deletes
    // the ten legacy values. New stores require the category-specific methods.
    public static void RestoreDefaults()
    {
        PlayerPrefs.DeleteKey(UpKey);
        PlayerPrefs.DeleteKey(DownKey);
        PlayerPrefs.DeleteKey(LeftKey);
        PlayerPrefs.DeleteKey(RightKey);
        PlayerPrefs.DeleteKey(JumpKey);
        PlayerPrefs.DeleteKey(DashKey);
        PlayerPrefs.DeleteKey(LightAttackKey);
        PlayerPrefs.DeleteKey(HeavyAttackKey);
        PlayerPrefs.DeleteKey(WispFlameKey);
        PlayerPrefs.DeleteKey(SoulRendKey);
        PlayerPrefs.DeleteKey(WallClingKey);
        PlayerPrefs.Save();
    }

    private static StoreReadResult ReadStore(
        string preferenceKey,
        string expectedCategory)
    {
        var result = new StoreReadResult
        {
            valid = true,
            existed = PlayerPrefs.HasKey(preferenceKey),
            store = NewStore(expectedCategory)
        };

        if (!result.existed)
            return result;

        result.originalJson = PlayerPrefs.GetString(preferenceKey, "");

        try
        {
            BindingOverrideStore parsed =
                JsonUtility.FromJson<BindingOverrideStore>(result.originalJson);

            if (parsed == null ||
                parsed.bindings == null ||
                parsed.version != StoreVersion ||
                !string.Equals(
                    parsed.deviceCategory,
                    expectedCategory,
                    StringComparison.Ordinal))
            {
                result.valid = false;
                return result;
            }

            if (parsed.rejectedBindings == null)
                parsed.rejectedBindings = new List<BindingOverrideRecord>();

            result.store = parsed;
            FindConflictingIds(parsed, result.conflictingBindingIds);
        }
        catch (Exception exception)
        {
            result.valid = false;
            Debug.LogWarning(
                $"Could not parse {expectedCategory} store. " +
                "Stored data was preserved. " + exception.Message);
        }

        return result;
    }

    private static void FindConflictingIds(
        BindingOverrideStore store,
        HashSet<Guid> conflictingIds)
    {
        var seen = new HashSet<Guid>();

        foreach (BindingOverrideRecord record in store.bindings)
        {
            if (record == null ||
                !Guid.TryParse(record.bindingId, out Guid id))
            {
                Debug.LogWarning(
                    $"Found a malformed record in the {store.deviceCategory} store. " +
                    "It was preserved and will not be applied.");
                continue;
            }

            if (!seen.Add(id))
            {
                conflictingIds.Add(id);
                Debug.LogWarning(
                    $"Found conflicting duplicate records for binding ID '{id}' " +
                    $"in the {store.deviceCategory} store. They were preserved " +
                    "and will not be applied.");
            }
        }
    }

    private static void TryMigrateLegacyPreferences(
        InputActionMap playerMap,
        StoreReadResult readResult)
    {
        if (PlayerPrefs.GetInt(LegacyMigrationKey, 0) == 1)
            return;

        bool allPresentValuesResolved = true;
        bool storeChanged = false;

        foreach (BindingDefinition definition in BindingDefinitions)
        {
            if (definition.legacyPreferenceKey == null ||
                !PlayerPrefs.HasKey(definition.legacyPreferenceKey))
            {
                continue;
            }

            string legacyPath =
                PlayerPrefs.GetString(definition.legacyPreferenceKey, "");

            if (!TryResolveBinding(playerMap, definition, out InputBinding binding) ||
                !IsValidControlPath(legacyPath, definition))
            {
                Debug.LogWarning(
                    $"Legacy preference '{definition.legacyPreferenceKey}' " +
                    "failed validation. Its value was retained.");
                allPresentValuesResolved = false;
                continue;
            }

            // A new-format record takes precedence only if exactly one record
            // exists and it passes all identity and path validation.
            if (HasOneValidRecord(
                    playerMap,
                    readResult.store,
                    readResult.conflictingBindingIds,
                    definition,
                    Guid.Parse(definition.id)))
            {
                continue;
            }

            if (HasAnyRecord(readResult.store, Guid.Parse(definition.id)))
            {
                QuarantineRecords(
                    readResult.store,
                    readResult.conflictingBindingIds,
                    Guid.Parse(definition.id));
                storeChanged = true;
            }

            if (!string.Equals(
                    binding.path,
                    legacyPath,
                    StringComparison.OrdinalIgnoreCase))
            {
                UpsertRecord(
                    readResult.store,
                    new BindingOverrideRecord
                    {
                        bindingId = definition.id,
                        actionName = definition.actionName,
                        defaultPathAtSave = definition.defaultPath,
                        overridePath = legacyPath
                    });

                storeChanged = true;
            }
        }

        if (storeChanged &&
            !WriteStore(
                readResult.store,
                KeyboardMouseCategory,
                readResult.existed,
                readResult.originalJson))
        {
            allPresentValuesResolved = false;
        }

        if (allPresentValuesResolved)
        {
            PlayerPrefs.SetInt(LegacyMigrationKey, 1);
            PlayerPrefs.Save();
        }
    }

    private static void ApplyStore(
        InputActionMap playerMap,
        StoreReadResult readResult)
    {
        BindingOverrideStore store = readResult.store;

        foreach (BindingOverrideRecord record in store.bindings)
        {
            if (record == null ||
                !Guid.TryParse(record.bindingId, out Guid id))
            {
                continue;
            }

            if (readResult.conflictingBindingIds.Contains(id))
                continue;

            BindingDefinition definition = FindDefinition(id);

            if (definition == null ||
                !IsValidRecord(
                    playerMap,
                    store,
                    record,
                    definition,
                    id))
            {
                Debug.LogWarning(
                    $"Skipped invalid or obsolete binding '{record.bindingId}'.");
                continue;
            }

            try
            {
                int matches = playerMap.ApplyBindingOverride(
                    new InputBinding
                    {
                        id = id,
                        overridePath = record.overridePath,
                        overrideInteractions = record.overrideInteractions,
                        overrideProcessors = record.overrideProcessors
                    });

                if (matches != 1)
                {
                    Debug.LogWarning(
                        $"Applying '{record.bindingId}' matched {matches} bindings.");
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    $"Could not apply '{record.bindingId}'. " + exception.Message);
            }
        }
    }

    private static bool IsValidRecord(
        InputActionMap playerMap,
        BindingOverrideStore store,
        BindingOverrideRecord record,
        BindingDefinition definition,
        Guid id)
    {
        return record != null &&
               string.Equals(
                   definition.deviceCategory,
                   store.deviceCategory,
                   StringComparison.Ordinal) &&
               string.Equals(
                   definition.actionName,
                   record.actionName,
                   StringComparison.Ordinal) &&
               string.Equals(
                   definition.defaultPath,
                   record.defaultPathAtSave,
                   StringComparison.OrdinalIgnoreCase) &&
               IsValidControlPath(record.overridePath, definition) &&
               TryResolveBinding(playerMap, definition, out _) &&
               Guid.TryParse(record.bindingId, out Guid recordId) &&
               recordId == id;
    }

    private static bool HasOneValidRecord(
        InputActionMap playerMap,
        BindingOverrideStore store,
        HashSet<Guid> conflictingIds,
        BindingDefinition definition,
        Guid id)
    {
        if (conflictingIds.Contains(id))
            return false;

        BindingOverrideRecord found = null;
        int count = 0;

        foreach (BindingOverrideRecord record in store.bindings)
        {
            if (record != null &&
                Guid.TryParse(record.bindingId, out Guid recordId) &&
                recordId == id)
            {
                found = record;
                count++;
            }
        }

        return count == 1 &&
               IsValidRecord(playerMap, store, found, definition, id);
    }

    private static bool HasAnyRecord(
        BindingOverrideStore store,
        Guid id)
    {
        foreach (BindingOverrideRecord record in store.bindings)
        {
            if (record != null &&
                Guid.TryParse(record.bindingId, out Guid recordId) &&
                recordId == id)
            {
                return true;
            }
        }

        return false;
    }

    private static void QuarantineRecords(
        BindingOverrideStore store,
        HashSet<Guid> conflictingIds,
        Guid id)
    {
        for (int i = store.bindings.Count - 1; i >= 0; i--)
        {
            BindingOverrideRecord record = store.bindings[i];

            if (record != null &&
                Guid.TryParse(record.bindingId, out Guid recordId) &&
                recordId == id)
            {
                store.rejectedBindings.Add(CloneRecord(record));
                store.bindings.RemoveAt(i);
            }
        }

        conflictingIds.Remove(id);

        Debug.LogWarning(
            $"Invalid active record(s) for binding '{id}' were preserved in " +
            "the store's rejectedBindings list so a validated legacy value " +
            "could be migrated.");
    }

    private static bool RestoreCategoryDefaults(
        InputActionMap playerMap,
        string deviceCategory)
    {
        if (!IsPlayerMap(playerMap))
        {
            Debug.LogError(
                "Cannot restore defaults: a Player action map is required.");
            return false;
        }

        if (!ClearCategoryOverrides(playerMap, deviceCategory))
        {
            Debug.LogError(
                $"Could not clear every {deviceCategory} override. " +
                "Its stored configuration was retained.");
            return false;
        }

        PlayerPrefs.DeleteKey(GetStoreKey(deviceCategory));
        PlayerPrefs.Save();
        return true;
    }

    private static bool ClearCategoryOverrides(
        InputActionMap playerMap,
        string deviceCategory)
    {
        bool success = true;

        foreach (BindingDefinition definition in BindingDefinitions)
        {
            if (!string.Equals(
                    definition.deviceCategory,
                    deviceCategory,
                    StringComparison.Ordinal))
            {
                continue;
            }

            if (!Guid.TryParse(definition.id, out Guid id) ||
                !TryResolveBinding(playerMap, definition, out _))
            {
                success = false;
                continue;
            }

            try
            {
                int matches = playerMap.ApplyBindingOverride(
                    new InputBinding { id = id });

                if (matches != 1)
                {
                    Debug.LogWarning(
                        $"Clearing '{definition.id}' matched {matches} bindings.");
                    success = false;
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    $"Could not clear '{definition.id}'. " + exception.Message);
                success = false;
            }
        }

        return success;
    }

    private static bool TryResolveBinding(
        InputActionMap playerMap,
        BindingDefinition definition,
        out InputBinding resolvedBinding)
    {
        resolvedBinding = default;

        if (!IsPlayerMap(playerMap) ||
            !Guid.TryParse(definition.id, out Guid expectedId))
        {
            return false;
        }

        int matchCount = 0;
        var bindings = playerMap.bindings;

        for (int i = 0; i < bindings.Count; i++)
        {
            InputBinding candidate = bindings[i];

            if (candidate.id != expectedId)
                continue;

            matchCount++;
            resolvedBinding = candidate;
        }

        if (matchCount != 1 ||
            !string.Equals(
                resolvedBinding.action,
                definition.actionName,
                StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(
                resolvedBinding.path,
                definition.defaultPath,
                StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogWarning(
                $"Binding '{definition.id}' is missing, duplicated, or no " +
                "longer matches its approved identity.");
            return false;
        }

        return true;
    }

    private static bool IsValidControlPath(
        string path,
        BindingDefinition definition)
    {
        if (string.IsNullOrWhiteSpace(path) ||
            path.IndexOfAny(new[] { '*', '?' }) >= 0)
        {
            return false;
        }

        try
        {
            string deviceLayout = InputControlPath.TryGetDeviceLayout(path);
            string controlLayoutName =
                InputControlPath.TryGetControlLayout(path);

            if (string.IsNullOrEmpty(deviceLayout) ||
                string.IsNullOrEmpty(controlLayoutName))
            {
                return false;
            }

            InputControlLayout controlLayout =
                InputSystem.LoadLayout(controlLayoutName);

            if (controlLayout == null || controlLayout.type == null)
                return false;

            bool isKeyboard =
                InputSystem.IsFirstLayoutBasedOnSecond(deviceLayout, "Keyboard");
            bool isMouse =
                InputSystem.IsFirstLayoutBasedOnSecond(deviceLayout, "Mouse");
            bool isGamepad =
                InputSystem.IsFirstLayoutBasedOnSecond(deviceLayout, "Gamepad");

            bool categoryMatches =
                definition.deviceCategory == KeyboardMouseCategory
                    ? isKeyboard || isMouse
                    : isGamepad;

            if (!categoryMatches)
                return false;

            switch (definition.controlRequirement)
            {
                case ControlRequirement.Vector2Action:
                    return typeof(Vector2Control).IsAssignableFrom(
                        controlLayout.type);

                case ControlRequirement.ButtonCompositePart:
                    return typeof(ButtonControl).IsAssignableFrom(
                        controlLayout.type);

                case ControlRequirement.ButtonAction:
                    // ButtonControls and scalar AxisControls such as triggers.
                    return typeof(AxisControl).IsAssignableFrom(
                        controlLayout.type);

                default:
                    return false;
            }
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static bool RestoreBindingState(
        InputActionMap playerMap,
        Guid id,
        InputBinding previousBinding)
    {
        try
        {
            return playerMap.ApplyBindingOverride(
                new InputBinding
                {
                    id = id,
                    overridePath = previousBinding.overridePath,
                    overrideInteractions = previousBinding.overrideInteractions,
                    overrideProcessors = previousBinding.overrideProcessors
                }) == 1;
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Could not roll back binding '{id}'. " + exception.Message);
            return false;
        }
    }

    private static bool IsPlayerMap(InputActionMap playerMap)
    {
        return playerMap != null &&
               string.Equals(
                   playerMap.name,
                   PlayerMapName,
                   StringComparison.Ordinal);
    }

    private static BindingDefinition FindDefinition(Guid id)
    {
        foreach (BindingDefinition definition in BindingDefinitions)
        {
            if (Guid.TryParse(definition.id, out Guid candidate) &&
                candidate == id)
            {
                return definition;
            }
        }

        return null;
    }

    private static BindingOverrideStore NewStore(string category)
    {
        return new BindingOverrideStore
        {
            version = StoreVersion,
            deviceCategory = category,
            bindings = new List<BindingOverrideRecord>(),
            rejectedBindings = new List<BindingOverrideRecord>()
        };
    }

    private static string GetStoreKey(string category)
    {
        if (category == KeyboardMouseCategory)
            return KeyboardMouseStoreKey;
        if (category == GamepadCategory)
            return GamepadStoreKey;
        return null;
    }

    private static bool WriteStore(
        BindingOverrideStore store,
        string category,
        bool hadPreviousValue,
        string previousJson)
    {
        string key = GetStoreKey(category);

        if (key == null ||
            store == null ||
            store.version != StoreVersion ||
            store.deviceCategory != category)
        {
            return false;
        }

        try
        {
            string json = JsonUtility.ToJson(store);
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
            return true;
        }
        catch (Exception exception)
        {
            try
            {
                if (hadPreviousValue)
                    PlayerPrefs.SetString(key, previousJson);
                else
                    PlayerPrefs.DeleteKey(key);

                PlayerPrefs.Save();
            }
            catch (Exception rollbackException)
            {
                Debug.LogError(
                    $"Preference rollback also failed: " +
                    rollbackException.Message);
            }

            Debug.LogError(
                $"Could not save {category} overrides. " + exception.Message);
            return false;
        }
    }

    private static BindingOverrideStore CloneStore(
        BindingOverrideStore source)
    {
        var clone = NewStore(source.deviceCategory);

        foreach (BindingOverrideRecord record in source.bindings)
            clone.bindings.Add(record == null ? null : CloneRecord(record));

        foreach (BindingOverrideRecord record in source.rejectedBindings)
            clone.rejectedBindings.Add(record == null ? null : CloneRecord(record));

        return clone;
    }

    private static BindingOverrideRecord CloneRecord(
        BindingOverrideRecord record)
    {
        return new BindingOverrideRecord
        {
            bindingId = record.bindingId,
            actionName = record.actionName,
            defaultPathAtSave = record.defaultPathAtSave,
            overridePath = record.overridePath,
            overrideInteractions = record.overrideInteractions,
            overrideProcessors = record.overrideProcessors
        };
    }

    private static void UpsertRecord(
        BindingOverrideStore store,
        BindingOverrideRecord newRecord)
    {
        Guid newId = Guid.Parse(newRecord.bindingId);
        int firstIndex = -1;

        for (int i = store.bindings.Count - 1; i >= 0; i--)
        {
            BindingOverrideRecord existing = store.bindings[i];

            if (existing == null ||
                !Guid.TryParse(existing.bindingId, out Guid existingId) ||
                existingId != newId)
            {
                continue;
            }

            if (firstIndex == -1)
            {
                firstIndex = i;
                store.bindings[i] = newRecord;
            }
            else
            {
                store.bindings.RemoveAt(i);
            }
        }

        if (firstIndex == -1)
            store.bindings.Add(newRecord);
    }

    private static void RemoveRecord(
        BindingOverrideStore store,
        Guid bindingId)
    {
        for (int i = store.bindings.Count - 1; i >= 0; i--)
        {
            BindingOverrideRecord record = store.bindings[i];

            if (record != null &&
                Guid.TryParse(record.bindingId, out Guid recordId) &&
                recordId == bindingId)
            {
                store.bindings.RemoveAt(i);
            }
        }
    }
}