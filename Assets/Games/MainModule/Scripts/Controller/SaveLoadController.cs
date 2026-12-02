using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using XFABManager;
using XFGameFramework;
using XFGameFramework.SkillSystem;

public class SaveLoadController : Controller
{
    // Keep the current XF slot format; store it outside the installation on Player builds.
    internal static string ArchivePath
    {
        get
        {
#if UNITY_EDITOR
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library", "ArchiveDirectory", "ArchiveModel0.sav"));
#else
            return Path.Combine(Application.persistentDataPath, "ArchiveDirectory", "ArchiveModel0.sav");
#endif
        }
    }

    public MagicArchive LoadCurrentArchive() => LoadCurrentArchive(out _);

    internal MagicArchive LoadCurrentArchive(out string error)
    {
        return LoadCurrentArchive(AssetBundleManager.LoadAsset<SkillsConfig>(Module.ProjectName, "SkillsConfig"), out error);
    }

    internal MagicArchive LoadCurrentArchive(SkillsConfig config, out string error)
    {
        error = null;
        if (!File.Exists(ArchivePath))
            return null;

        try
        {
            // JsonUtility fills absent integers with zero, which is also a valid rank/XP.
            var entries = JObject.Parse(File.ReadAllText(ArchivePath))[nameof(MagicArchive.items)] as JArray;
            var items = entries != null && entries.All(HasProgressFields) ? entries.ToObject<List<MagicItem>>() : null;
            var ids = new HashSet<int>();
            if (config != null && items is { Count: > 0 } &&
                items.All(item => ids.Add(item.magicID) &&
                    config.skills.Any(skill => skill is MagicSkillData && skill.id == item.magicID) &&
                    item.proficiency is >= 0 and <= ConfigConst.MaxMagicProficiency &&
                    item.currentExp >= 0 && item.currentExp <=
                        ConfigConst.MagicProficiencyExp[Math.Min(item.proficiency, ConfigConst.MaxMagicProficiency - 1)]) &&
                ids.IsSupersetOf(ConfigConst.StartingMagicIds))
                return new MagicArchive { items = items };

            error = "存档内容与当前法术配置不匹配。";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or OverflowException)
        {
            Debug.LogWarning($"存档读取失败：{exception.Message}");
            error = "存档无法读取。";
        }
        return null;
    }

    private static bool HasProgressFields(JToken entry)
    {
        return entry is JObject && entry[nameof(MagicItem.magicID)]?.Type == JTokenType.Integer &&
               entry[nameof(MagicItem.proficiency)]?.Type == JTokenType.Integer &&
               entry[nameof(MagicItem.currentExp)]?.Type == JTokenType.Integer;
    }

    internal bool TrySaveMagicArchive()
    {
        var items = Module.LoadController<MagicController>().GetCurMagicItems();
        var path = ArchivePath;
        var temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(new MagicArchive { items = items }, true));
            if (File.Exists(path))
                File.Replace(temporaryPath, path, null);
            else
                File.Move(temporaryPath, path);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            Debug.LogWarning($"存档写入失败：{exception.Message}");
            return false;
        }
        finally
        {
            try
            {
                File.Delete(temporaryPath);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"临时存档清理失败：{exception.Message}");
            }
        }
    }
}
