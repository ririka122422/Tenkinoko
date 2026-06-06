using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GalleryManager : MonoBehaviour
{
    public static GalleryManager Instance;

    public GameObject RootPanel;
    public Animator Animator;

    [SerializeField] Button Button_Back;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Initilize()
    {
        Button_Back.onClick.AddListener(OnClickBack);
    }

    public void ShowGalleryPanel()
    {
        if (SceneController.Instance.CurrentStateEnum == SceneType.EditScene)
        {
            Debug.LogWarning("非遊戲中無法使用");
            return;
        }
        StartCoroutine(ShowUI());
    }


    private void OnClickBack()
    {
        StartCoroutine(HideUI());
    }

    private IEnumerator ShowUI()
    {
        Animator.SetBool("isShow", true);
        yield return new WaitForEndOfFrame();
        CameraSetting.Instance.SetBlurTo(15, 0.2f);

        yield return new WaitForSeconds(0.3f);
    }

    private IEnumerator HideUI()
    {
        Animator.SetBool("isShow", false);
        yield return new WaitForEndOfFrame();
        CameraSetting.Instance.SetBlurTo(0, 0.2f);

        yield return new WaitForSeconds(0.3f);
    }
}
