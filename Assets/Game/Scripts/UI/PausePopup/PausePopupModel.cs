using Game.Scripts.States;

namespace Game.Scripts.UI.PausePopup
{
  public class PausePopupModel : PopupModel
  {
    private readonly GameState _state;

    public PausePopupModel(GameState state)
    {
      _state = state;
    }
    
    public void Continue()
    {
      _state.HidePause();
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