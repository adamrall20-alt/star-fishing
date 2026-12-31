using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace StarFishing.Core
{
    public interface ISaveStorage
    {
        bool Exists(string key);
        string Read(string key);
        void Write(string key, string content);
        void Delete(string key);
    }

    public class FileSaveStorage : ISaveStorage
    {
        private readonly string _baseDirectory;

        public FileSaveStorage(string baseDirectory)
        {
            _baseDirectory = string.IsNullOrEmpty(baseDirectory)
                ? Application.persistentDataPath
                : baseDirectory;
        }

        public bool Exists(string key) => File.Exists(GetPath(key));

        public string Read(string key)
        {
            string path = GetPath(key);
            return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
        }

        public void Write(string key, string content)
        {
            if (!Directory.Exists(_baseDirectory))
            {
                Directory.CreateDirectory(_baseDirectory);
            }

            string path = GetPath(key);
            string tempPath = path + ".tmp";
            File.WriteAllText(tempPath, content ?? string.Empty, Encoding.UTF8);

            if (File.Exists(path))
            {
                string backupPath = path + ".bak";
                File.Replace(tempPath, path, backupPath, ignoreMetadataErrors: true);
            }
            else
            {
                File.Move(tempPath, path);
            }
        }

        public void Delete(string key)
        {
            string path = GetPath(key);
            if (File.Exists(path)) File.Delete(path);
        }

        private string GetPath(string key)
        {
            string safeKey = string.IsNullOrEmpty(key) ? "star_fishing_save" : key;
            return Path.Combine(_baseDirectory, safeKey + ".json");
        }
    }

    public class PlayerPrefsSaveStorage : ISaveStorage
    {
        public bool Exists(string key) => PlayerPrefs.HasKey(key);
        public string Read(string key) => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;

        public void Write(string key, string content)
        {
            PlayerPrefs.SetString(key, content ?? string.Empty);
            PlayerPrefs.Save();
        }

        public void Delete(string key)
        {
            if (PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }
    }

    public class InMemorySaveStorage : ISaveStorage
    {
        private readonly Dictionary<string, string> _store = new Dictionary<string, string>(StringComparer.Ordinal);

        public bool Exists(string key) => _store.ContainsKey(key);
        public string Read(string key) => _store.TryGetValue(key, out string val) ? val : null;
        public void Write(string key, string content) => _store[key] = content ?? string.Empty;
        public void Delete(string key) => _store.Remove(key);
    }
}
