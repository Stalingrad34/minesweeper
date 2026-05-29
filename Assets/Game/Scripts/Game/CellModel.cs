using UniRx;
using UnityEngine;

namespace Game.Scripts.Game
{
  public class CellModel
  {
    public readonly ReactiveProperty<bool> IsMine = new();
    public readonly ReactiveProperty<bool> IsOpen = new();
    public readonly ReactiveProperty<bool> IsFlagged = new();
    public readonly ReactiveProperty<int> AdjacentMines = new();
    public readonly ReactiveCommand UpdateVisual = new();
    public readonly Vector2Int Position;
    private readonly BoardModel _boardModel;

    public CellModel(Vector2Int position, BoardModel boardModel)
    {
      Position = position;
      _boardModel = boardModel;
    }


    public void OnLeftClick()
    {
      _boardModel.HandleCellLeftClick(this);
    }

    public void OnRightClick()
    {
      _boardModel.HandleCellRightClick(this);
    }
  }
}