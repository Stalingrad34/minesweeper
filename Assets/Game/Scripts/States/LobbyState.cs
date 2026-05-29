using Game.Scripts.Infrastructure;
using Game.Scripts.UI;
using Game.Scripts.UI.MenuPopup;

namespace Game.Scripts.States
{
  public class LobbyState : IEnterState
  {
    public void Enter()
    {
      var config = AssetProvider.GetConfig();
      var model = new MenuPopupModel(this, config);
      UIManager.ShowPopup<MenuPopupView, MenuPopupModel>(model);
    }

    public void StartGame(int boardWidthValue, int boardHeightValue, int minesCountValue)
    {
      var data = new GameState.Data()
      {
        Weight = boardWidthValue,
        Height = boardHeightValue,
        MinesCount = minesCountValue,
      };
      
      StateMachine.Enter<GameState, GameState.Data>(data);
    }
  }
}