using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000025 RID: 37
	public abstract class LevelMappingEntry : IOptionHandler
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00003CA0 File Offset: 0x00002CA0
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00003CA8 File Offset: 0x00002CA8
		public Level Level
		{
			get
			{
				return this.m_level;
			}
			set
			{
				this.m_level = value;
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003CB1 File Offset: 0x00002CB1
		public virtual void ActivateOptions()
		{
		}

		// Token: 0x0400004C RID: 76
		private Level m_level;
	}
}
