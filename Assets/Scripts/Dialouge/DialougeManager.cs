using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
public class DialougeManager : MonoBehaviour
{
    public static DialougeManager instance;

    public GameObject panel;
    public TMP_Text characterNameText;
    public TMP_Text dialogueText;
    public Transform choicesContainer;
    public Button choiceButtonPrefab;
    public float typingSpeed = 0.02f;

    public bool IsTalking { get; private set; }

    private DialougeData currentDialogue;
    private int index;
    private bool isTyping;
    private bool IsChoosing;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        panel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsTalking || IsChoosing)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (isTyping)
                SkipTyping();
            else
                nextLine();
        }
    }

    public void StartDialogue(DialougeData data)
    {
        StopAllCoroutines();
        currentDialogue = data;
        index = 0;
        IsTalking = true;
        panel.SetActive(true);
        characterNameText.text = data.characterName;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.text = "";
        foreach (char c in currentDialogue.dialogueLines[index])
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        FinishLine();
    }

    void FinishLine()
    {
        isTyping = false;
        if (index == currentDialogue.dialogueLines.Length - 1)
            ShowChoices();
      
    }

    void SkipTyping()
    {
        StopAllCoroutines();
        dialogueText.text = currentDialogue.dialogueLines[index];
        FinishLine();
    }

    void ShowChoices()
    {
    
        if (currentDialogue.choices == null || currentDialogue.choices.Length == 0)
            return;
        IsChoosing = true;
        foreach (Choice choice in currentDialogue.choices)
        {
            Button button = Instantiate(choiceButtonPrefab, choicesContainer);
            button.GetComponentInChildren<TMP_Text>().text = choice.Text;
            button.onClick.AddListener(() => PickChoice(choice));
        }

    }

    void PickChoice(Choice choice)
    {
        foreach (Transform child in choicesContainer)
        {
            Destroy(child.gameObject);
        }
        IsChoosing = false;
        if(choice.next != null)
        {
            StartDialogue(choice.next);
        }
        else
        {
            EndDialogue();
        }

    }

    void EndDialogue()
    {
        IsTalking = false;
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void nextLine()
    {
        index++;

        if (index < currentDialogue.dialogueLines.Length - 1)
       
            StartCoroutine(TypeLine());
        
        else
        
         EndDialogue();
        
    }
}
