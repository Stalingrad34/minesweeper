namespace Game.Scripts.UI
{
    public class PopupModel : DisposableModel
    {
        protected void Close<T>() where T : PopupModel
        {
            UIManager.HidePopup<T>();
        }
    }
}