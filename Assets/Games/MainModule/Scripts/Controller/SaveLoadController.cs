using System.Linq;
using XFGameFramework;
using XFGameFramework.ArchiveSystem;

public class SaveLoadController : Controller
{
    private const int ArchiveId = 0;

    public void DeleteArchive()
    {
        ArchiveManager.Delete(ArchiveId);
    }

    public MagicArchive LoadCurrentArchive()
    {
        var archive = ArchiveManager.Get<MagicArchive>(ArchiveId);
        if (archive?.items is not { Count: > 0 } || archive.items.Any(item => item == null))
            return null;

        return new MagicArchive { Id = archive.Id, items = archive.items.ConvertAll(CopyItem) };
    }

    public void SaveMagicArchive()
    {
        var items = Module.LoadController<MagicController>().GetCurMagicItems()
            .Where(item => item != null).Select(CopyItem).ToList();
        var archive = ArchiveManager.Get<MagicArchive>(ArchiveId) ?? ArchiveManager.Create<MagicArchive>(ArchiveId);
        var previousItems = archive.items;
        archive.items = items;
        try
        {
            ArchiveManager.Save(ArchiveId);
        }
        catch
        {
            archive.items = previousItems;
            throw;
        }
    }

    private static MagicItem CopyItem(MagicItem item)
    {
        return new MagicItem
        {
            magicID = item.magicID,
            proficiency = item.proficiency,
            currentExp = item.currentExp
        };
    }
}
