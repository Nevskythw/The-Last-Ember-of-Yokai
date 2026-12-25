using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MenuStyle
{
    public string name = "Style";
    public Sprite background;
    public Color backgroundColor = new Color32(0x14, 0x10, 0x1C, 255);
    public Color titleColor = new Color32(0xF2, 0xA3, 0x3A, 255);
    public Color accentColor = new Color32(0xF2, 0xA3, 0x3A, 255);
    public AudioClip music;
    public string unlockAchievementId; // empty = always available
}

[CreateAssetMenu(fileName = "MenuStyles", menuName = "Game/Menu Styles")]
public class MenuStyleData : ScriptableObject
{
    public List<MenuStyle> styles = new List<MenuStyle>();

    [ContextMenu("Fill with starter styles")]
    private void FillStarter()
    {
        styles = new List<MenuStyle>
        {
            new MenuStyle
            {
                name = "Default",
                backgroundColor = new Color32(0x14, 0x10, 0x1C, 255),
                titleColor = new Color32(0xF2, 0xA3, 0x3A, 255),
                accentColor = new Color32(0xF2, 0xA3, 0x3A, 255),
            },
            new MenuStyle
            {
                name = "Ember",
                backgroundColor = new Color32(0x1C, 0x0D, 0x0A, 255),
                titleColor = new Color32(0xFF, 0x6A, 0x3D, 255),
                accentColor = new Color32(0xFF, 0xB3, 0x47, 255),
            },
            new MenuStyle
            {
                name = "Frost",
                backgroundColor = new Color32(0x0D, 0x15, 0x20, 255),
                titleColor = new Color32(0x8F, 0xD8, 0xFF, 255),
                accentColor = new Color32(0xC8, 0xEE, 0xFF, 255),
                unlockAchievementId = "first_steps" // change to a real reward later
            }
        };

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
