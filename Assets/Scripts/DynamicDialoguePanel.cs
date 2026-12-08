using UnityEngine;
using TMPro;

[ExecuteAlways]
public class DynamicDialoguePanel : MonoBehaviour
{
    public TMP_Text dialogueText;
    public RectTransform dialoguePanel;

    public float maxWidth = 450f;
    public float horizontalPadding = 40f;
    public float verticalPadding = 24f;

    void LateUpdate()
    {
        if (dialogueText == null || dialoguePanel == null)
            return;

        // Calculate the natural width of the text.
        float preferredWidth = dialogueText.GetPreferredValues(
            dialogueText.text,
            Mathf.Infinity,
            Mathf.Infinity
        ).x;

        // Prevent the panel from becoming too wide.
        float panelWidth = Mathf.Min(
            preferredWidth + horizontalPadding,
            maxWidth
        );

        // Calculate available space inside the panel.
        float textWidth = panelWidth - horizontalPadding;

        // Calculate height after text wrapping.
        float textHeight = dialogueText.GetPreferredValues(
            dialogueText.text,
            textWidth,
            Mathf.Infinity
        ).y;

        // Resize the dialogue panel.
        dialoguePanel.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            panelWidth
        );

        dialoguePanel.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            textHeight + verticalPadding
        );
    }
}