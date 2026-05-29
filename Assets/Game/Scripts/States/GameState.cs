using Game.Scripts.Game;
using Game.Scripts.UI;
using Game.Scripts.UI.GameGUI;
using Game.Scripts.UI.PausePopup;
using Game.Scripts.UI.ResultPopup;

namespace Game.Scripts.States
{
  public class GameState : IEnterStateArgs<GameState.Data>
  {
    public class Data
    {
      public int Weight;
      public int Height;
      public int MinesCount;
    }

    private BoardModel _boardModel;
    private GameGUIModel _gameGUIModel;
    private Data _data;

    public void Enter(Data data)
    {
      _data = data;
      _boardModel = new BoardModel(data.Weight, data.Height, data.MinesCount, this);
      _gameGUIModel = new GameGUIModel(_boardModel, this);
      UIManager.ShowGUI<GameGUIView, GameGUIModel>(_gameGUIModel);
    }

    public void LoseGame()
    {
      ShowResultPopup(false);
    }

    public void WinGame()
    {
      ShowResultPopup(true);
    }

    private void ShowResultPopup(bool isWin)
    {
      var model = new ResultPopupModel(this, isWin);
      UIManager.ShowPopup<ResultPopupView, ResultPopupModel>(model);
    }

    public void ShowPause()
    {
      _boardModel.SetPause(true);
      var model = new PausePopupModel(this);
      UIManager.ShowPopup<PausePopupView, PausePopupModel>(model);
    }
    
    public void HidePause()
    {
      _boardModel.SetPause(false);
      UIManager.HidePopup<PausePopupModel>();
    }

    public void ToLobby()
    {
      StateMachine.Enter<LobbyState>();
    }

    public void Restart()
    {
      StateMachine.Enter<GameState, Data>(_data);
    }
  }
}