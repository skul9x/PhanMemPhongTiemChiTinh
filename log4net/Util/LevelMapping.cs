using System;
using System.Collections;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000072 RID: 114
	public sealed class LevelMapping : IOptionHandler
	{
		// Token: 0x06000316 RID: 790 RVA: 0x000090DF File Offset: 0x000080DF
		public void Add(LevelMappingEntry entry)
		{
			if (this.m_entriesMap.ContainsKey(entry.Level))
			{
				this.m_entriesMap.Remove(entry.Level);
			}
			this.m_entriesMap.Add(entry.Level, entry);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00009118 File Offset: 0x00008118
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

		// Token: 0x06000318 RID: 792 RVA: 0x0000915C File Offset: 0x0000815C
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

		// Token: 0x040000EE RID: 238
		private Hashtable m_entriesMap = new Hashtable();

		// Token: 0x040000EF RID: 239
		private LevelMappingEntry[] m_entries;
	}
}
