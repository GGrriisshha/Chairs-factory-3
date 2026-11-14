using System;
using System.Linq;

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

            foreach (var windowController in _instance._model.Controllers.Where(windowController =>
                         windowController.Active))
                windowController.Update();
        }

        public static void OpenWindow(UIWindowController controller)
        {
            if (_instance == null)
                throw new Exception();

            var c = _instance._model.Controllers.Find(c => c.Id == controller.Id);
            if (c != null)
            {
                c.Active = true;
                return;
            }

            controller.Controller = _instance;
            _instance._model.Controllers.Add(controller);
            _instance._view.AddView(controller.GetView());

            controller.Opened();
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
    }
}