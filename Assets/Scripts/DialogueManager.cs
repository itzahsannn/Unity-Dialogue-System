using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class Choice {
    public string text;
    public int nextNodeIndex;
    public int weight = 1; // Base weight
    [HideInInspector] public int pickCount = 0; // Times selected
}

[System.Serializable]
public class DialogueNode {
    public string speaker;
    public string line;
    public List<Choice> choices;
}

public class DialogueManager : MonoBehaviour {
    [Header("UI References")]
    public TextMeshProUGUI speakerNameText;
    public TextMeshProUGUI dialogueText;
    public Transform choiceContainer;
    public Button choiceButtonPrefab;

    [Header("Dialogue Data")]
    public List<DialogueNode> dialogueNodes;

    private int currentNode = 0;
    private List<Button> spawnedButtons = new List<Button>();
    private List<Choice> previousChoices = new List<Choice>(); // Storing previous picks

    private Coroutine typingCoroutine;

    void Start() { ShowNode(0); }

    // For typing animation
    private void TypeText(string fullText) {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeTextCoroutine(fullText));
    }

    private IEnumerator TypeTextCoroutine(string fullText) {
        dialogueText.text = "";
        foreach (char c in fullText) {
            dialogueText.text += c;
            yield return new WaitForSeconds(0.03f);
        }
    }

    public void ShowNode(int nodeIndex) {
        currentNode = nodeIndex;
        DialogueNode node = dialogueNodes[nodeIndex];
        speakerNameText.text = node.speaker;
        TypeText(node.line);
        CreateChoices(node);
    }

    private void CreateChoices(DialogueNode node) {
        ClearChoices();
        foreach (Choice c in node.choices) {
            Button newBtn = Instantiate(choiceButtonPrefab, choiceContainer);
            newBtn.GetComponentInChildren<TextMeshProUGUI>().text = c.text;

            string choiceTextCopy = c.text;
            int nextIndexCopy = c.nextNodeIndex;
            Choice choiceCopy = c; // capture reference
            int dynamicWeightCopy = GetDynamicWeight(c);

            newBtn.onClick.AddListener(() => OnChoiceSelected(choiceTextCopy, nextIndexCopy, choiceCopy, dynamicWeightCopy));
            spawnedButtons.Add(newBtn);
        }
    }

    private int GetDynamicWeight(Choice currentChoice) {
        int dynamicWeight = currentChoice.weight;
        foreach (Choice prev in previousChoices) {
            dynamicWeight += prev.weight;
        }
        return dynamicWeight;
    }

    void OnChoiceSelected(string choiceText, int nextIndex, Choice choiceObj, int dynamicWeight) {
        choiceObj.pickCount++;
        previousChoices.Add(choiceObj);
        Debug.Log($"Choice '{choiceText}' picked. PickCount = {choiceObj.pickCount}, DynamicWeight = {dynamicWeight}");

        if (nextIndex == -1) {
            dialogueText.text = "Conversation ended.";
            speakerNameText.text = "";
            ClearChoices();
            return;
        }

        ShowNode(nextIndex);
    }

    private void ClearChoices() {
        foreach (Button btn in spawnedButtons) Destroy(btn.gameObject);
        spawnedButtons.Clear();
    }
}
