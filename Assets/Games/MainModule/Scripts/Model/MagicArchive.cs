using System;
using System.Collections.Generic;
using XFGameFramework.ArchiveSystem;

[Serializable]
public class MagicArchive : IArchiveModel
{
    public int Id { get; set; }
    public List<MagicItem> items = new();
}
