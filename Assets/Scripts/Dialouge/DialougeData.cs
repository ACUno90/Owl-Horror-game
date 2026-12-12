using Unity.Multiplayer.Center.Common;
using UnityEngine;


[CreateAssetMenu( menuName = "Dialogue")]
public class DialougeData : ScriptableObject
{
    public string characterName;
    [TextArea] public string[] dialogueLines;
    public Choice[] choices;
}
[System.Serializable]
public class Choice
{
    public string Text;
    public DialougeData next;


}



