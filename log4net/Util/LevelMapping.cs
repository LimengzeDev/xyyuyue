using System;
using System.Collections;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000FA RID: 250
	public sealed class LevelMapping : IOptionHandler
	{
		// Token: 0x06000725 RID: 1829 RVA: 0x0001CE14 File Offset: 0x0001B014
		public void Add(LevelMappingEntry entry)
		{
			if (this.m_entriesMap.ContainsKey(entry.Level))
			{
				this.m_entriesMap.Remove(entry.Level);
			}
			this.m_entriesMap.Add(entry.Level, entry);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0001CE64 File Offset: 0x0001B064
		public LevelMappingEntry Lookup(Level level)
		{
			if (this.m_entries != null)
			{
				foreach (LevelMappingEntry levelMappingEntry in this.m_entries)
				{
					if (level >= levelMappingEntry.Level)
					{
						return levelMappingEntry;
					}
				}
			}
			return null;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0001CEC4 File Offset: 0x0001B0C4
		public void ActivateOptions()
		{
			Level[] array = new Level[this.m_entriesMap.Count];
			LevelMappingEntry[] array2 = new LevelMappingEntry[this.m_entriesMap.Count];
			this.m_entriesMap.Keys.CopyTo(array, 0);
			this.m_entriesMap.Values.CopyTo(array2, 0);
			Array.Sort<Level, LevelMappingEntry>(array, array2, 0, array.Length, null);
			Array.Reverse(array2, 0, array2.Length);
			foreach (LevelMappingEntry levelMappingEntry in array2)
			{
				levelMappingEntry.ActivateOptions();
			}
			this.m_entries = array2;
		}

		// Token: 0x040002AF RID: 687
		private Hashtable m_entriesMap = new Hashtable();

		// Token: 0x040002B0 RID: 688
		private LevelMappingEntry[] m_entries = null;
	}
}
