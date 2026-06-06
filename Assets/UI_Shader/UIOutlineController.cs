using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // 必須引用，才能偵測 UI 事件

public class UIOutlineController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image _image;
    private Material _material;

    // 對應 Shader 中的變數名稱，務必確保字串一模一樣
    private static readonly int IsHoverProperty = Shader.PropertyToID("_IsHover");

    void Awake()
    {
        // 取得 Image 組件並獲取它的材質
        _image = GetComponent<Image>();

        // 為了不影響到其他共用同一材質的物體，建議實例化一份材質
        if (_image.material != null)
        {
            _image.material = new Material(_image.material);
            _material = _image.material;
        }
    }

    // 當滑鼠移入時觸發
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_material != null)
        {
            _material.SetFloat(IsHoverProperty, 1.0f);
        }
    }

    // 當滑鼠移出時觸發
    public void OnPointerExit(PointerEventData eventData)
    {
        if (_material != null)
        {
            _material.SetFloat(IsHoverProperty, 0.0f);
        }
    }
}