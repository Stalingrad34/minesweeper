using Cysharp.Threading.Tasks;

namespace Game.Scripts.States
{
  public interface IExitStateAsync
  {
    UniTask ExitAsync();
  }
}