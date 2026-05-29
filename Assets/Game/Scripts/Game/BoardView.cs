using Game.Scripts.Infrastructure;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Game
{
  public class BoardView : MonoBehaviour
  {
    [SerializeField] private TextMeshProUGUI minesCount;
    [SerializeField] private TextMeshProUGUI timer;
    [SerializeField] private CellView cellView;
    [SerializeField] private GridLayoutGroup cellsRoot;
    
    public void Setup(BoardModel model)
    {
      model.Width.Subscribe(WidthChanged).AddTo(gameObject);
      model.Cells.Subscribe(CellsChanged).AddTo(gameObject);
      model.MinesCount.Subscribe(MinesCountChanged).AddTo(gameObject);
      model.Timer.SubscribeToTMP(timer).AddTo(gameObject);
    }

    private void WidthChanged(int width)
    {
      cellsRoot.constraintCount = width;
    }

    private void CellsChanged(CellModel[,] cells)
    {
      for (int y = 0; y < cells.GetLength(1); y++)
      {
        for (int x = 0; x < cells.GetLength(0); x++)
        {
          var view = Instantiate(cellView, cellsRoot.transform);
          view.Setup(cells[x, y]);
          view.gameObject.SetActive(true);
          view.gameObject.name = $"Cell {x},{y}";
        }
      }
    }

    private void MinesCountChanged(int count)
    {
      minesCount.text = count.ToString("000");
    }
  }
}