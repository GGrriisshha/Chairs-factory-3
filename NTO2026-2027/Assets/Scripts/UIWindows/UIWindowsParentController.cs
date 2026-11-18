using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace UIWindows
{
    public class UIWindowsParentController
    {
        private static UIWindowsParentController _instance;

        private readonly UIWindowsParentView _view;
        private readonly UIWindowsParentModel _model;

        public static UIWindowsParentView Create() => new UIWindowsParentController()._view;

        private UIWindowsParentController()
        {
            _view = new UIWindowsParentView();
            _model = new UIWindowsParentModel();

            _instance = this;
        }

        public static void Update()
        {
            if (_instance == null)
                throw new Exception();

            var controllersToUpdate = new List<UIWindowController>(_instance._model.Controllers);
            foreach (var windowController in controllersToUpdate.Where(windowController => 
                         _instance._model.Controllers.Contains(windowController)))
            {
                windowController.Update();
            }
        }

        public static UIWindowController OpenWindow(UIWindowController controller)
        {
            if (_instance == null)
                throw new Exception();

            var c = _instance._model.Controllers.Find(c => c.Id == controller.Id);
            if (c != null)
                return c;

            controller.Controller = _instance;
            _instance._model.Controllers.Add(controller);
            _instance._view.AddView(controller.GetView());

            controller.Opened();
            return controller;
        }

        public static void CloseWindow(string id)
        {
            if (_instance == null)
                throw new Exception();

            var controller = _instance._model.Controllers.Find(c => c.Id == id);
            if (controller == null)
                return;

            _instance._model.Controllers.Remove(controller);
            _instance._view.RemoveView(controller.GetView());

            controller.Closed();
            controller.Controller = null;
        }

        public static UIWindowController GetController(string id) =>
            _instance == null ? throw new Exception() : _instance._model.Controllers.Find(c => c.Id == id);
        
        public static T GetController<T>() where T : UIWindowController =>
            _instance == null ? throw new Exception() : _instance._model.Controllers.Find(c => c is T) as T;

        public static T GetController<T>(string id) where T : UIWindowController =>
            _instance == null
                ? throw new Exception()
                : _instance._model.Controllers.Find(c => c is T && c.Id == id) as T;
    }
}