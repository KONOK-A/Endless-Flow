using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
            var archive = JsonUtility.FromJson<MagicArchive>(File.ReadAllText(ArchivePath));
            var ids = new HashSet<int>();
            if (config != null && archive?.items is { Count: > 0 } &&
                archive.items.All(item => item != null && ids.Add(item.magicID) &&
                    config.skills.Any(skill => skill is MagicSkillData && skill.id == item.magicID) &&
                    item.proficiency is >= 0 and <= ConfigConst.MaxMagicProficiency &&
                    item.currentExp >= 0 && item.currentExp <=
                        ConfigConst.MagicProficiencyExp[Math.Min(item.proficiency, ConfigConst.MaxMagicProficiency - 1)]) &&
                ids.Contains(1000))
                return archive;

            error = "存档内容与当前法术配置不匹配。";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Debug.LogWarning($"存档读取失败：{exception.Message}");
            error = "存档无法读取。";
        }
        return null;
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
