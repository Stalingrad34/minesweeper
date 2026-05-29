using Game.Scripts.States;
using UniRx;

namespace Game.Scripts.UI.ResultPopup
{
  public class ResultPopupModel : PopupModel
  {
    private readonly GameState _state;
    public readonly ReactiveProperty<string> Title = new();
    
    public ResultPopupModel(GameState state, bool isWin)
    {
      _state = state;
      Title.Value = isWin ? "You win!" : "Game Over";
    }

    public void Restart()
    {
      _state.Restart();
    }

    public void ToLobby()
    {
      _state.ToLobby();
    }
  }
}