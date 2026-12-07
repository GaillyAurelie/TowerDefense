using System.Text.Json;

namespace TowerDefense.Core;

public class WaveLoader
{
    private readonly EnemyFactory factory;

    public WaveLoader(EnemyFactory factory)
    {
        this.factory = factory;
    }

    public List<Wave> LoadFromFile(string path)
    {
        return LoadFromJson(File.ReadAllText(path));
    }
    public List<Wave> LoadFromJson(string json)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        WaveFileDto? file = JsonSerializer.Deserialize<WaveFileDto>(options: options, json: json);

        if (file == null || file.Waves.Count == 0)
        {
            throw new InvalidDataException("Fichier de vagues vide ou invalide.");
        }

        var waves = new List<Wave>();

        foreach (WaveDto dto in file.Waves)
        {
            if (dto.Interval <= 0)
            {
                throw new InvalidDataException("L'intervalle d'une vague doit être positif.");
            }

            var enemies = new List<string>();
            foreach (EnemyGroupDto group in dto.Enemies)
            {
                if (!factory.IsRegistered(group.Type))
                {
                    throw new InvalidDataException("Type d'ennemi inconnu : " + group.Type);
                }
                for (int i = 0; i < group.Count; i++)
                {
                    enemies.Add(group.Type);
                }
            }
            waves.Add(new Wave(enemies, dto.Interval));
        }
        return waves;
    }
}

public class WaveFileDto { public List<WaveDto> Waves { get; set; } = new(); }

public class WaveDto
{
    public double Interval { get; set; }
    public List<EnemyGroupDto> Enemies { get; set; } = new();
}

public class EnemyGroupDto
{
    public string Type { get; set; } = "";
    public int Count { get; set; }
}