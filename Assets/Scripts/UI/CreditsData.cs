using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CreditsSection
{
    public string heading;
    [TextArea(1, 3)] public string[] lines;
}

[CreateAssetMenu(fileName = "CreditsData", menuName = "Game/Credits Data")]
public class CreditsData : ScriptableObject
{
    public string gameTitle = "The Last Ember of Yokai";
    public List<CreditsSection> sections = new List<CreditsSection>();
    public string closingLine = "Thank you for playing";

    [ContextMenu("Fill with starter ccredits")]
    private void FillStarter()
    {
        sections = new List<CreditsSection>
        {
            new CreditsSection {heading = "Game Design", lines = new[] {"Vicente Silva" } },
            new CreditsSection {heading = "Programming", lines = new[] {"Vicente Silva & Claudio"} },
            new CreditsSection {heading = "Art", lines = new[] {"Yoss"} },
            new CreditsSection {heading = "Animation", lines = new[] {"Yoss"} },
            new CreditsSection {heading = "Music", lines = new[] {"TBD"} },
            new CreditsSection {heading = "Sound", lines = new[] {"TBD"} },
            new CreditsSection {heading = "Special Thanks", lines = new[] {"Diogo Frade & Duarte Lourenco"} },
            new CreditsSection
            {
                heading = "Third-Party Notices",
                lines = new[]
                {
                    "Pixelify Sans by Stefie Justprince",
                    "SIL Open Font License 1.1",
                    "Fusion Pixel Font by TakWolf",
                    "SIL Open Font License 1.1",
                    "04B_03 by Yuji Oshimoto",
                    "Made with Unity"
                }
            }
        };

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
