using System;
using Game.Scripts.Data;
using Game.Scripts.States;
using UniRx;

namespace Game.Scripts.UI.MenuPopup
{
  public class MenuPopupModel : PopupModel
  {
    public readonly ReactiveProperty<int> BoardWidth = new ();
    public readonly ReactiveProperty<int> BoardHeight = new ();
    public readonly ReactiveProperty<int> MinesCount = new ();
    
    private readonly LobbyState _lobbyState;
    private readonly GameConfig _config;

    public MenuPopupModel(LobbyState lobbyState, GameConfig config)
    {
      _lobbyState = lobbyState;
      _config = config;
      
      BoardWidth.Value = _config.DefaultWidth;
      BoardHeight.Value = _config.DefaultHeight;
      MinesCount.Value = _config.DefaultMines;
    }

    public void StartClicked()
    {
      _lobbyState.StartGame(BoardWidth.Value, BoardHeight.Value, MinesCount.Value);
    }
    
    public void ChangeBoardWidth(string input)
    {
      if (!int.TryParse(input, out var width))
        return;
      
      BoardWidth.Value = Math.Clamp(width, _config.MinWidth, _config.MaxWidth);
      MinesCount.Value = Math.Min(MinesCount.Value, GetMaxMineCount());
    }
    
    public void ChangeBoardHeight(string input)
    {
      if (!int.TryParse(input, out var height))
        return;
      
      BoardHeight.Value = Math.Clamp(height, _config.MinHeight, _config.MaxHeight);
      MinesCount.Value = Math.Min(MinesCount.Value, GetMaxMineCount());
    }
    
    public void ChangeMinesCount(string input)
    {
      if (!int.TryParse(input, out var count))
        return;

      MinesCount.Value = Math.Clamp(count, 1, GetMaxMineCount());
    }
    
    private int GetMaxMineCount()
    {
      return BoardWidth.Value * BoardHeight.Value - 1;
    }
  }
}