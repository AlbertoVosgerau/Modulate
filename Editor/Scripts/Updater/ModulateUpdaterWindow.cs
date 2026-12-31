using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace DandyDino.Modulate
{
    /// <summary>Modulate! > Check For Updates: updates Modulate! and Dandy Dino Elements to their newest tags. Only looks when
    /// it's opened or asked to.</summary>
    internal class ModulateUpdaterWindow : EditorWindow
    {
        private const string MENU_PATH = "Modulate!/Check For Updates";
        private const string MODULATE_PACKAGE = "com.dandydino.modulate";
        private const string ELEMENTS_PACKAGE = "com.dandydino.elements";

        private List<PackageUpdate> _packages = new List<PackageUpdate>();
        private bool _isBusy;
        private string _error;

        [MenuItem(MENU_PATH)]
        private static void Open()
        {
            ModulateUpdaterWindow window = GetWindow<ModulateUpdaterWindow>(true, "Modulate! Updates");
            window.minSize = new Vector2(420f, 130f);
        }

        private async void OnEnable()
        {
            await CheckAsync();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space();
            foreach (PackageUpdate package in _packages)
            {
                EditorGUILayout.LabelField(package.DisplayName, package.Status);
            }

            if (!string.IsNullOrEmpty(_error))
            {
                EditorGUILayout.HelpBox(_error, MessageType.Error);
            }

            GUILayout.FlexibleSpace();
            using (new EditorGUI.DisabledScope(_isBusy))
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Check Again"))
                {
                    _ = CheckAsync();
                }

                using (new EditorGUI.DisabledScope(!_packages.Any(package => package.CanUpdate)))
                {
                    if (GUILayout.Button("Update"))
                    {
                        _ = UpdateAsync();
                    }
                }
            }

            EditorGUILayout.Space();
        }

        private async Task CheckAsync()
        {
            _isBusy = true;
            _error = null;
            _packages = new List<PackageUpdate> { new PackageUpdate(MODULATE_PACKAGE), new PackageUpdate(ELEMENTS_PACKAGE) };
            await Task.WhenAll(_packages.Select(package => package.CheckAsync()));
            Finish();
        }

        // Both in one go: a new Modulate! may need the new Elements
        private async Task UpdateAsync()
        {
            _isBusy = true;
            _error = null;
            string[] updates = _packages.Where(package => package.CanUpdate).Select(package => package.UpdateId).ToArray();
            AddAndRemoveRequest request = Client.AddAndRemove(updates);
            while (!request.IsCompleted)
            {
                await Task.Yield();
            }

            if (request.Status == StatusCode.Failure)
            {
                _error = request.Error.message;
                Finish();
                return;
            }

            await CheckAsync();
        }

        private void Finish()
        {
            _isBusy = false;
            if (this) // not closed meanwhile
            {
                Repaint();
            }
        }
    }
}
