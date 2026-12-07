
using System.IO;
using System.Text.Json;
using BoardGame.Models;

namespace BoardGame.Services
{
    /// <summary>
    /// Сохраняет и загружает состояние игры.
    /// </summary>
    public class SaveService
    {
        private const string FileName = "savegame.json";

        public void Save(GameSave save)
        {
            string json = JsonSerializer.Serialize(
                save,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(FileName, json);
        }

        public GameSave? Load()
        {
            if (!File.Exists(FileName))
            {
                return null;
            }

            string json = File.ReadAllText(FileName);

            return JsonSerializer.Deserialize<GameSave>(json);
        }
    }
}