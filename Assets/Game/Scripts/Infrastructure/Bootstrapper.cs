using Game.Scripts.States;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Infrastructure
{
  public class Bootstrapper : MonoBehaviour
  {
    private void Start()
    {
      Run();
    }

    private void Run()
    {
      Application.targetFrameRate = 60;

      UIManager.SetCameraStack(Camera.main);
      StateMachine.Init();
      StateMachine.Enter<LobbyState>();
    }
  }
}