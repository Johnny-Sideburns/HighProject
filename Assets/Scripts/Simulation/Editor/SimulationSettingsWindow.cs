using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace HighProject.Simulation.Editor
{
    // Tools > Simulation Settings: shows simulation.json as normal fields and saves them back to the file.
    // The file stays the only place the values live. A new field in SimulationConfigData shows up here by itself.
    public sealed class SimulationSettingsWindow : EditorWindow
    {
        const string AssetPath = "Assets/StreamingAssets/" + SimulationConfigData.FileName;

        static readonly string[] JobModeNames = Enum.GetNames(typeof(JobMode));

        // Serialized so that unsaved edits survive a recompile and entering Play mode.
        [SerializeField] SimulationConfigData data = new SimulationConfigData();
        [SerializeField] string savedJson = "";
        [SerializeField] string fileText = "";
        [SerializeField] string readError = "";
        [SerializeField] bool loaded;

        bool changedOnDisk;
        SerializedObject serializedWindow;

        [MenuItem("Tools/Simulation Settings")]
        static void Open()
        {
            GetWindow<SimulationSettingsWindow>("Simulation Settings");
        }

        void OnEnable()
        {
            saveChangesMessage = $"{SimulationConfigData.FileName} has unsaved changes.";
            serializedWindow = new SerializedObject(this);
            if (loaded)
            {
                CheckFile();
            }
            else
            {
                Load();
            }
        }

        void OnDisable()
        {
            serializedWindow.Dispose();
        }

        void OnFocus()
        {
            if (loaded)
            {
                CheckFile();
            }
        }

        void OnGUI()
        {
            serializedWindow.Update();
            DrawFields();
            serializedWindow.ApplyModifiedProperties();
            UpdateUnsavedState();

            DrawMessages();

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Reload from file"))
                {
                    GUI.FocusControl(null);
                    Load();
                }

                using (new EditorGUI.DisabledScope(!hasUnsavedChanges))
                {
                    if (GUILayout.Button("Save"))
                    {
                        GUI.FocusControl(null);
                        SaveChanges();
                    }
                }
            }
        }

        public override void SaveChanges()
        {
            data.Sanitize();
            string json = JsonUtility.ToJson(data, true);
            string text = json + "\n";

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AssetPath));
                File.WriteAllText(AssetPath, text);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogError($"[Simulation] {AssetPath} could not be saved ({exception.Message}).");
                return;
            }

            savedJson = json;
            fileText = text;
            readError = "";
            changedOnDisk = false;
            AssetDatabase.ImportAsset(AssetPath);
            base.SaveChanges();
        }

        void DrawFields()
        {
            SerializedProperty property = serializedWindow.FindProperty(nameof(data));
            SerializedProperty end = property.GetEndProperty();
            property.NextVisible(true);
            while (!SerializedProperty.EqualContents(property, end))
            {
                if (property.name == nameof(SimulationConfigData.jobMode))
                {
                    DrawJobMode(property);
                }
                else
                {
                    EditorGUILayout.PropertyField(property, true);
                }

                if (!property.NextVisible(false))
                {
                    break;
                }
            }
        }

        // The file stores the job mode as text, a list is easier to pick from.
        static void DrawJobMode(SerializedProperty property)
        {
            string current = property.stringValue;
            int index = Array.FindIndex(JobModeNames, name => string.Equals(name, current, StringComparison.OrdinalIgnoreCase));
            int selected = EditorGUILayout.Popup(property.displayName, index, JobModeNames);
            if (selected != index)
            {
                property.stringValue = JobModeNames[selected];
            }
        }

        void DrawMessages()
        {
            if (readError.Length > 0)
            {
                EditorGUILayout.HelpBox($"{readError} The fields show the default settings. Save replaces the file.", MessageType.Error);
            }

            if (changedOnDisk)
            {
                EditorGUILayout.HelpBox("The file was changed outside this window. Save overwrites it, Reload drops your edits.", MessageType.Warning);
            }

            // Checked on a copy, so that a value is not corrected while it is still being typed.
            var copy = JsonUtility.FromJson<SimulationConfigData>(JsonUtility.ToJson(data));
            foreach (string note in copy.Sanitize())
            {
                EditorGUILayout.HelpBox("On save: " + note, MessageType.Warning);
            }

            EditorGUILayout.HelpBox("Saved values are used the next time you press Play.", MessageType.Info);
        }

        void Load()
        {
            data = new SimulationConfigData();
            readError = "";
            changedOnDisk = false;
            loaded = true;
            fileText = ReadFile();

            if (fileText.Length == 0)
            {
                readError = $"{AssetPath} is missing or empty.";
            }
            else
            {
                try
                {
                    JsonUtility.FromJsonOverwrite(fileText, data);
                }
                catch (ArgumentException exception)
                {
                    data = new SimulationConfigData();
                    readError = $"{AssetPath} could not be read ({exception.Message}).";
                }
            }

            // Without a readable file there is nothing saved yet, so Save stays available.
            savedJson = readError.Length > 0 ? "" : JsonUtility.ToJson(data, true);
            UpdateUnsavedState();
            Repaint();
        }

        // Picks up changes made in a text editor or by git, but never throws away edits made here.
        void CheckFile()
        {
            UpdateUnsavedState();
            if (ReadFile() == fileText)
            {
                changedOnDisk = false;
            }
            else if (hasUnsavedChanges && readError.Length == 0)
            {
                changedOnDisk = true;
            }
            else
            {
                Load();
            }
        }

        void UpdateUnsavedState()
        {
            hasUnsavedChanges = JsonUtility.ToJson(data, true) != savedJson;
        }

        static string ReadFile()
        {
            try
            {
                return File.Exists(AssetPath) ? File.ReadAllText(AssetPath) : "";
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"[Simulation] {AssetPath} could not be read ({exception.Message}).");
                return "";
            }
        }
    }
}
