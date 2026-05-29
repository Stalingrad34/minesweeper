using Game.Scripts.Game;
using Game.Scripts.Infrastructure;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.GameGUI
{
  public class GameGUIView : GUIView<GameGUIModel>
  {
    [SerializeField] private BoardView boardView;
    [SerializeField] private Button pauseBtn;
    
    protected override void SetModel(GameGUIModel model)
    {
      model.Board.Subscribe(boardView.Setup).AddTo(gameObject);
      pauseBtn.OnClick(model.OnPause).AddTo(gameObject);
    }
  }
}