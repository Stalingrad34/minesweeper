using Game.Scripts.Infrastructure;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.PausePopup
{
  public class PausePopupView : PopupView<PausePopupModel>
  {
    [SerializeField] private Button continueBtn;
    [SerializeField] private Button restartBtn;
    [SerializeField] private Button lobbyBtn;
    
    protected override void SetModel(PausePopupModel model)
    {
      continueBtn.OnClick(model.Continue).AddTo(gameObject);
      restartBtn.OnClick(model.Restart).AddTo(gameObject);
      lobbyBtn.OnClick(model.ToLobby).AddTo(gameObject);
    }
  }
}