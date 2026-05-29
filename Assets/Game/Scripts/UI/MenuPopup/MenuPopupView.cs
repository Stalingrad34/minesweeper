using Game.Scripts.Infrastructure;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.MenuPopup
{
  public class MenuPopupView : PopupView<MenuPopupModel>
  {
    [SerializeField] private TMP_InputField widthInput;
    [SerializeField] private TMP_InputField heightInput;
    [SerializeField] private TMP_InputField mineCountInput;
    [SerializeField] private Button startBtn;
    
    protected override void SetModel(MenuPopupModel model)
    {
      model.BoardWidth.SubscribeToInputField(widthInput).AddTo(gameObject);
      model.BoardHeight.SubscribeToInputField(heightInput).AddTo(gameObject);
      model.MinesCount.SubscribeToInputField(mineCountInput).AddTo(gameObject);
      
      widthInput.onEndEdit.AddListener(model.ChangeBoardWidth);
      heightInput.onEndEdit.AddListener(model.ChangeBoardHeight);
      mineCountInput.onEndEdit.AddListener(model.ChangeMinesCount);
      
      startBtn.OnClick(model.StartClicked).AddTo(gameObject);
    }

    private void OnDestroy()
    {
      widthInput.onEndEdit.RemoveAllListeners();
      heightInput.onEndEdit.RemoveAllListeners();
      mineCountInput.onEndEdit.RemoveAllListeners();
    }
  }
}