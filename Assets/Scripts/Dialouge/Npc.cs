using UnityEngine;
using UnityEngine.InputSystem;

public class Npc : MonoBehaviour
{
    public DialougeData dialogue;
    public GameObject prompt;
    private bool IsPlayerNear;
    // Update is called once per frame
    void Update()
    {
        bool canTalk = IsPlayerNear && !DialougeManager.instance.IsTalking;
        if(prompt)
            prompt.SetActive(canTalk);

        if(canTalk && Keyboard.current.lKey.wasPressedThisFrame)
        {
            DialougeManager.instance.StartDialogue(dialogue);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            IsPlayerNear = true;
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            IsPlayerNear = false;
        }
    }
}
