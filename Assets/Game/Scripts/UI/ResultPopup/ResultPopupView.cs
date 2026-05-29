using Game.Scripts.Infrastructure;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.ResultPopup
{
  public class ResultPopupView : PopupView<ResultPopupModel>
  {
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private Button restartBtn;
    [SerializeField] private Button lobbyBtn;
    
    protected override void SetModel(ResultPopupModel model)
    {
      model.Title.SubscribeToTMP(title).AddTo(gameObject);
      
      restartBtn.OnClick(model.Restart).AddTo(gameObject);
      lobbyBtn.OnClick(model.ToLobby).AddTo(gameObject);
    }
  }
}