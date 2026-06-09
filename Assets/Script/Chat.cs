using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Chat : MonoBehaviour
{
    public GameObject chatPanel;
    public Button nextButton;

    public TMP_Text[] nameTexts;
    public GameObject[] chatTexts;
    public GameObject[] avatars;

    int index = 0;

    void Start()
    {
        nextButton.onClick.AddListener(Next);
        HideAll();
        chatPanel.SetActive(true);
        Next();
    }

    void Next()
    {
        if (index >= chatTexts.Length)
        {
            chatPanel.SetActive(false);
            return;
        }

        HideAll();

        nameTexts[index].gameObject.SetActive(true);
        chatTexts[index].SetActive(true);
        avatars[index].SetActive(true);

        index++;
    }

    void HideAll()
    {
        for (int i = 0; i < nameTexts.Length; i++)
            nameTexts[i].gameObject.SetActive(false);

        for (int i = 0; i < chatTexts.Length; i++)
            chatTexts[i].SetActive(false);

        for (int i = 0; i < avatars.Length; i++)
            avatars[i].SetActive(false);
    }
}