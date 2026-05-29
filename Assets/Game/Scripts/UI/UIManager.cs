using System;
using System.Collections.Generic;
using Game.Scripts.Infrastructure;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Scripts.UI
{
  public class UIManager : MonoBehaviour
  {
    private static UIManager _instance;

    [SerializeField] private Canvas guiCanvas;
    [SerializeField] private CanvasHolder canvasHolder;
    [SerializeField] private Transform popupRoot;
    [SerializeField] private Camera uiCamera;
    [SerializeField] private Camera guiCamera;

    private readonly Dictionary<Type, PopupViewBase> _popups = new();
    private readonly Dictionary<GUIModel, GUIViewBase> _gui = new();

    private void Awake()
    {
      DontDestroyOnLoad(this);
      _instance = this;
    }

    public static TView ShowGUI<TView, TModel>(TModel model) where TView : GUIView<TModel> where TModel : GUIModel
    {
      var resource = AssetProvider.GetGUI<TView, TModel>();
      var view = Instantiate(resource, _instance.guiCanvas.transform);
      view.Init(model);
      _instance._gui[model] = view;

      return view;
    }

    public static TView ShowPopup<TView, TModel>(TModel model)
      where TView : PopupView<TModel> where TModel : PopupModel
    {
      if (_instance._popups.ContainsKey(typeof(TModel)))
        return _instance._popups[typeof(TModel)] as TView;

      var res = AssetProvider.GetPopup<TView, TModel>();
      var canvas = GetPopupCanvas();
      var popupView = Instantiate(res, canvas.transform, false);

      popupView.Init(model, canvas);
      _instance._popups[typeof(TModel)] = popupView;
      
      return popupView;
    }
    
    public static void HidePopup<T>() where T : PopupModel
    {
      var view = _instance._popups[typeof(T)];
      view.SetInputActive(false);

      DestroyPopup<T>();
    }

    public static void Clear()
    {
      foreach (var popup in _instance._popups.Values)
        popup.Destroy();

      foreach (var gui in _instance._gui.Values)
        Destroy(gui.gameObject);

      _instance._popups.Clear();
      _instance._gui.Clear();
    }

    private static CanvasHolder GetPopupCanvas()
    {
      var canvas = Instantiate(_instance.canvasHolder, _instance.popupRoot);
      canvas.name = $"Canvas {_instance._popups.Count}";
      canvas.SetCamera(_instance.uiCamera);

      return canvas;
    }

    private static void DestroyPopup<T>() where T : PopupModel
    {
      var view = _instance._popups[typeof(T)];
      view.Destroy();
      _instance._popups.Remove(typeof(T));
    }
    
    public static void SetCameraStack(Camera main)
    {
      var cameraData = main.GetUniversalAdditionalCameraData();
      cameraData.cameraStack.Add(_instance.guiCamera);
      cameraData.cameraStack.Add(_instance.uiCamera);
    }
  }
}