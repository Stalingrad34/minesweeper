using Game.Scripts.Game;
using Game.Scripts.States;
using UniRx;

namespace Game.Scripts.UI.GameGUI
{
  public class GameGUIModel : GUIModel
  {
    public readonly ReactiveProperty<BoardModel> Board = new();
    private readonly GameState _state;

    public GameGUIModel(BoardModel board, GameState state)
    {
      Board.Value = board;
      _state = state;
      
      disposables.Add(board);
    }
    
    public void OnPause()
    {
      _state.ShowPause();
    }
  }
}