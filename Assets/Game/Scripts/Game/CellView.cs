using Game.Scripts.Infrastructure;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.Game
{
  public class CellView : MonoBehaviour, IPointerClickHandler
  {
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Image icon;
    [SerializeField] private Button actionBtn;
    [SerializeField] private Sprite mineSprite;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite flagSprite;
    [SerializeField] private Sprite coveredSprite;
    
    private CellModel _model;

    public void Setup(CellModel model)
    {
      _model = model;
      _model.UpdateVisual.SubscribeCommand(UpdateCellVisual).AddTo(gameObject);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
      if (eventData.button == PointerEventData.InputButton.Left)
        _model.OnLeftClick();
    
      if (eventData.button == PointerEventData.InputButton.Right)
        _model.OnRightClick();
    }
    
    private void UpdateCellVisual()
    {
      if (_model.IsOpen.Value)
      {
        if (_model.IsMine.Value)
        {
          icon.sprite = mineSprite;
          text.text = "*";
        }
        else
        {
          icon.sprite = openSprite;
          text.text = _model.AdjacentMines.Value == 0 ? string.Empty : _model.AdjacentMines.Value.ToString();
          text.color = GetNumberColor(_model.AdjacentMines.Value);
        }
      }
      else if (_model.IsFlagged.Value)
      {
        icon.sprite = flagSprite;
        text.text = string.Empty;
      }
      else
        icon.sprite = coveredSprite;
    }
    
    private Color GetNumberColor(int number)
    {
      switch (number)
      {
        case 1:
          return new Color(0.46f, 0.78f, 1f);
        case 2:
          return new Color(0.35f, 1f, 0.46f);
        case 3:
          return new Color(1f, 0.2f, 0.24f);
        case 4:
          return new Color(0.45f, 0.55f, 1f);
        case 5:
          return new Color(0.78f, 0.16f, 0.16f);
        case 6:
          return new Color(0.35f, 1f, 0.95f);
        default:
          return Color.black;
      }
    }
  }
}