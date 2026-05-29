using Cysharp.Threading.Tasks;

namespace Game.Scripts.States
{
  public interface IEnterStateArgsAsync<in T> : IState
  {
    UniTask Enter(T args);
  }
}