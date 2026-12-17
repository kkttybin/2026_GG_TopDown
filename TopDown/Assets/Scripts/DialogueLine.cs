
using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string speaker;

    [TextArea]
    public string text;

    public Sprite portrait;

    [Header("글리치 효과")]
    public bool useGlitch = false;
}
