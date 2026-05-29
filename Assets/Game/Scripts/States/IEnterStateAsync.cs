using Cysharp.Threading.Tasks;

namespace Game.Scripts.States
{
  public interface IEnterStateAsync : IState
  {
    UniTask Enter();
  }
}