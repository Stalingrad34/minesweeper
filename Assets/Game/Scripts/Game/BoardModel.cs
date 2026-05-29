using System;
using System.Collections.Generic;
using Game.Scripts.States;
using UniRx;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.Game
{
  public class BoardModel : IDisposable
  {
    public readonly ReactiveProperty<int> Width = new();
    public readonly ReactiveProperty<int> Height = new();
    public readonly ReactiveProperty<int> MinesCount = new();
    public readonly ReactiveProperty<int> Timer = new();
    public readonly ReactiveProperty<CellModel[,]> Cells = new();
    
    private readonly Vector2Int[] _neighborOffsets = 
    { 
      new (-1, -1), new (0, -1), new (1, -1), new (-1, 0),
      new (1, 0), new (-1, 1), new (0, 1), new (1, 1)
    };

    private readonly int _minesCount;
    private readonly GameState _gameState;
    private int _openedSafeCells;
    private int _flagsPlaced;
    private bool _isStarted;
    private bool _isPaused;
    private IDisposable _timer;
    
    public BoardModel(int weight, int height, int minesCount, GameState gameState)
    {
      Width.Value = weight;
      Height.Value = height;
      MinesCount.Value = minesCount;
      
      _minesCount = minesCount;
      _gameState = gameState;
      
      CreateBoardCells(weight, height);
    }
    
    public void HandleCellRightClick(CellModel cellModel)
    {
      if (cellModel.IsOpen.Value)
        return;
      
      var x = cellModel.Position.x;
      var y = cellModel.Position.y;
      
      Cells.Value[x, y].IsFlagged.Value = !Cells.Value[x, y].IsFlagged.Value;
      _flagsPlaced += Cells.Value[x, y].IsFlagged.Value ? 1 : -1;
      cellModel.UpdateVisual.Execute();
      CheckForWin();
    }

    public void HandleCellLeftClick(CellModel cellModel)
    {
      if (!_isStarted)
      {
        PlaceMines(cellModel.Position);
        StartTimer();
        _isStarted = true;
      }
      
      if (cellModel.IsMine.Value)
      {
        cellModel.IsOpen.Value = true;
        RevealBoard();
        StopTimer();
        _gameState.LoseGame();
        return;
      }

      MinesCount.Value = _minesCount - _flagsPlaced;
      OpenSafeArea(cellModel.Position);
      CheckForWin();
    }

    private void PlaceMines(Vector2Int safePosition)
    {
      var width = Width.Value;
      var height = Height.Value;
      var candidates = new List<Vector2Int>(width * height - 1);
      
      for (int y = 0; y < height; y++)
      {
        for (int x = 0; x < width; x++)
        {
          if (x != safePosition.x || y != safePosition.y)
          {
            candidates.Add(new Vector2Int(x, y));
          }
        }
      }

      for (int i = 0; i < candidates.Count; i++)
      {
        int swapIndex = Random.Range(i, candidates.Count);
        (candidates[i], candidates[swapIndex]) = (candidates[swapIndex], candidates[i]);
      }

      for (int i = 0; i < MinesCount.Value; i++)
      {
        Vector2Int position = candidates[i];
        Cells.Value[position.x, position.y].IsMine.Value = true;
      }

      for (int y = 0; y < height; y++)
      {
        for (int x = 0; x < width; x++)
        {
          Cells.Value[x, y].AdjacentMines.Value = CountAdjacentMines(x, y);
        }
      }
    }
    
    private int CountAdjacentMines(int x, int y)
    {
      int count = 0;
      for (int i = 0; i < _neighborOffsets.Length; i++)
      {
        int nx = x + _neighborOffsets[i].x;
        int ny = y + _neighborOffsets[i].y;
        if (IsInsideBoard(nx, ny) && Cells.Value[nx, ny].IsMine.Value)
        {
          count++;
        }
      }

      return count;
    }
    
    private bool IsInsideBoard(int x, int y)
    {
      return x >= 0 && x < Width.Value && y >= 0 && y < Height.Value;
    }
    
    private void RevealBoard()
    {
      for (int y = 0; y < Height.Value; y++)
      {
        for (int x = 0; x < Width.Value; x++)
        {
          if (Cells.Value[x, y].IsMine.Value)
            Cells.Value[x, y].IsOpen.Value = true;
       
          Cells.Value[x, y].UpdateVisual.Execute();
        }
      }
    }
    
    private void OpenSafeArea(Vector2Int cellPosition)
    {
      Queue<Vector2Int> queue = new Queue<Vector2Int>();
      queue.Enqueue(cellPosition);

      while (queue.Count > 0)
      {
        var position = queue.Dequeue();
        var x = position.x;
        var y = position.y;

        if (!CanSafeOpen(x, y))
          continue;

        Cells.Value[x, y].IsOpen.Value = true;
        _openedSafeCells++;
        Cells.Value[x, y].UpdateVisual.Execute();

        if (Cells.Value[x, y].AdjacentMines.Value != 0)
          continue;
   
        foreach (var t in _neighborOffsets)
          queue.Enqueue(new Vector2Int(x + t.x, y + t.y));
      }
    }

    private bool CanSafeOpen(int x, int y)
    {
      if (!IsInsideBoard(x, y))
        return false;
      
      var result = true;
      
      result &= !Cells.Value[x, y].IsOpen.Value;
      result &= !Cells.Value[x, y].IsMine.Value;
      result &= !Cells.Value[x, y].IsFlagged.Value;

      return result;
    }
    
    private void CheckForWin()
    {
      if (_openedSafeCells >= Width.Value * Height.Value - _minesCount || AreAllMinesFlagged())
      {
        StopTimer();
        CompleteBoardForWin();
        _gameState.WinGame();
      }
    }
    
    private bool AreAllMinesFlagged()
    {
      for (int y = 0; y < Height.Value; y++)
      {
        for (int x = 0; x < Width.Value; x++)
        {
          if (Cells.Value[x, y].IsMine.Value && !Cells.Value[x, y].IsFlagged.Value)
          {
            return false;
          }
        }
      }

      return true;
    }
    
    private void CompleteBoardForWin()
    {
      _openedSafeCells = Width.Value * Height.Value - MinesCount.Value;
      _flagsPlaced = MinesCount.Value;

      for (int y = 0; y < Height.Value; y++)
      {
        for (int x = 0; x < Width.Value; x++)
        {
          if (Cells.Value[x, y].IsMine.Value)
          {
            Cells.Value[x, y].IsFlagged.Value = true;
            Cells.Value[x, y].IsOpen.Value = false;
          }
          else
          {
            Cells.Value[x, y].IsFlagged.Value = false;
            Cells.Value[x, y].IsOpen.Value = true;
          }

          Cells.Value[x, y].UpdateVisual.Execute();
        }
      }
    }

    private void CreateBoardCells(int width, int height)
    {
      Cells.Value = new CellModel[width, height];
      
      for (int y = 0; y < height; y++)
      {
        for (int x = 0; x < width; x++)
        {
          var cellModel = new CellModel(new  Vector2Int(x, y), this);
          Cells.Value[x, y] = cellModel;
        }
      }
    }
    
    public void SetPause(bool isPaused)
    {
      _isPaused = isPaused;
    }

    private void StartTimer()
    {
      _timer = Observable.Interval(TimeSpan.FromSeconds(1)).Subscribe(_ =>
      {
        if (!_isPaused)
          Timer.Value++;
      });
    }

    public void Dispose()
    {
      StopTimer();
    }

    private void StopTimer()
    {
      _timer?.Dispose();
    }
  }
}