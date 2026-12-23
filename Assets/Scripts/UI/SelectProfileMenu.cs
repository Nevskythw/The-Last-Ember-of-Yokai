using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectProfileMenu : MonoBehaviour
{
    [Serializable]
    private class SlotUI
    {
        public Button main;
        public TMP_Text title;
        public TMP_Text info;
        public Button revert;
        public Button delete;
    }

    [SerializeField] private SlotUI[] slots = new SlotUI[SaveManager.SlotCount];
    [SerializeField] private MenuNavigator navigator;
    [SerializeField] private ConfirmDialog confirm;
    [SerializeField] private MenuPanel confirmPanel;
    [SerializeField] private string newGameScene = "MovementTest";

    private void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            int slot = i;
            slots[i].main.onClick.AddListener(() => OnMain(slot));
            slots[i].revert.onClick.AddListener(() => OnRevert(slot));
            slots[i].delete.onClick.AddListener(() => OnDelete(slot));
        }
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            var ui = slots[i];
            bool exists = SaveManager.Exists(i);
            SaveData data = exists ? SaveManager.Load(i) : null;

            ui.title.text = exists ? "Profile " + (i + 1) : "New Game";
            ui.info.text = !exists ? "Empty Slot" : data == null ? "Save could not be read" : Describe(data);

            ui.revert.gameObject.SetActive(exists && SaveManager.HasBackup(i));
            ui.delete.gameObject.SetActive(exists);
        }
    }

    private void OnMain(int slot)
    {
        if (SaveManager.Exists(slot))
        {
            if (!SaveManager.ContinueGame(slot))
                return;
        }
        else
        {
            SaveManager.StartNewGame(slot, newGameScene);
        }

        navigator.LoadScene(SaveManager.Current.sceneName);
    }

    private void OnDelete(int slot)
    {
        confirm.Show("Delete Profile " + (slot + 1) + "?\nThis cannot be undone.", () => SaveManager.Delete(slot));
        navigator.Open(confirmPanel);
    }

    private void OnRevert(int slot)
    {
        confirm.Show("Revert Profile " + (slot + 1) + " to its previous save?", () => SaveManager.Revert(slot));
        navigator.Open(confirmPanel);
    }

    private static string Describe(SaveData d)
    {
        var t = TimeSpan.FromSeconds(d.playTime);
        string time = string.Format("{0:00}:{1:00}:{2:00}", (int)t.TotalHours, t.Minutes, t.Seconds);

        string date = "";
        if (DateTime.TryParse(d.savedAtUtc, null, DateTimeStyles.RoundtripKind, out var saved)) date = saved.ToLocalTime().ToString("yyyy-MM-dd HH:mm");

        return "Play time " + time + "     Health " + d.health + "/" + d.maxHealth + "     " + date;
    }
}
