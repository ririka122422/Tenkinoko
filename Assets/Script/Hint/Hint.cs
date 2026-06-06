using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Hint : MonoBehaviour
{
    public static Hint Instance;

    private List<string> PanUpHintsList = new List<string>();
    public List<GameObject>  PanUpTexts;

    [SerializeField] GameObject PanUpPanel;
    [SerializeField] Animator PanUpAnimator;

    [SerializeField] GameObject StaticHintPanel;
    [SerializeField] TMP_Text StaticHintText;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void initialize()
    {
        HideHint();
        ResetShowText();
        PanUpPanel.SetActive(false);
    }

    public void ShowHint(string hint)
    {
        StaticHintPanel.SetActive(true);
        StaticHintText.text = hint;
    }

    public void HideHint()
    {
        StaticHintPanel.SetActive(false);
    }

    public void addPanUpHint(string hint)
    {
        if(PanUpHintsList.Count >= 5)
        {
            PanUpHintsList[4] = "......";
        }
        else
        {
            PanUpHintsList.Add(hint);
        }
    }

    public IEnumerator DisplayHintAnimation()
    {
        PanUpPanel.SetActive(true);
        SetUpShowText();
        PanUpAnimator.SetTrigger("Show");
        yield return new WaitForSeconds(1.5f);
        initialize();
    }
    private void SetUpShowText()
    {
        for (int i = 0; i < PanUpHintsList.Count; i++)
        {
            PanUpTexts[i].SetActive(true);
            TMP_Text panUpText = PanUpTexts[i].transform.GetChild(0).GetComponent<TMP_Text>();
            panUpText.text = PanUpHintsList[i];
        }
    }
    private void ResetShowText()
    {
        for (int i = 0; i < PanUpTexts.Count; i++)
        {
            PanUpTexts[i].SetActive(false);
        }
        PanUpHintsList.Clear();
    }
}
