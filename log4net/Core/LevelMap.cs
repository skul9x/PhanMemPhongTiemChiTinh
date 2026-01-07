using System;
using System.Collections;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000093 RID: 147
	public sealed class LevelMap
	{
		// Token: 0x060003C9 RID: 969 RVA: 0x0000C7A1 File Offset: 0x0000B7A1
		public void Clear()
		{
			this.m_mapName2Level.Clear();
		}

		// Token: 0x170000DD RID: 221
		public Level this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				Level result;
				lock (this)
				{
					result = (Level)this.m_mapName2Level[name];
				}
				return result;
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000C800 File Offset: 0x0000B800
		public void Add(string name, int value)
		{
			this.Add(name, value, null);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000C80C File Offset: 0x0000B80C
		public void Add(string name, int value, string displayName)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("name", name, "Parameter: name, Value: [" + name + "] out of range. Level name must not be empty");
			}
			if (displayName == null || displayName.Length == 0)
			{
				displayName = name;
			}
			this.Add(new Level(value, name, displayName));
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000C868 File Offset: 0x0000B868
		public void Add(Level level)
		{
			if (level == null)
			{
				throw new ArgumentNullException("level");
			}
			lock (this)
			{
				this.m_mapName2Level[level.Name] = level;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0000C8BC File Offset: 0x0000B8BC
		public LevelCollection AllLevels
		{
			get
			{
				LevelCollection result;
				lock (this)
				{
					result = new LevelCollection(this.m_mapName2Level.Values);
				}
				return result;
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000C8FC File Offset: 0x0000B8FC
		public Level LookupWithDefault(Level defaultLevel)
		{
			if (defaultLevel == null)
			{
				throw new ArgumentNullException("defaultLevel");
			}
			Level result;
			lock (this)
			{
				Level level = (Level)this.m_mapName2Level[defaultLevel.Name];
				if (level == null)
				{
					this.m_mapName2Level[defaultLevel.Name] = defaultLevel;
					result = defaultLevel;
				}
				else
				{
					result = level;
				}
			}
			return result;
		}

		// Token: 0x04000170 RID: 368
		private Hashtable m_mapName2Level = SystemInfo.CreateCaseInsensitiveHashtable();
	}
}
