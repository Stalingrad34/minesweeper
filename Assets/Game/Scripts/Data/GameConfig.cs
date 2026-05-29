using UnityEngine;

namespace Game.Scripts.Data
{
  [CreateAssetMenu(menuName = "Data/Game config")]
  public class GameConfig : ScriptableObject
  {
    public int DefaultWidth;
    public int DefaultHeight;
    public int DefaultMines;
    public int MinWidth;
    public int MaxWidth;
    public int MinHeight;
    public int MaxHeight;
  }
}