using System;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x0200007E RID: 126
	public class RootLogger : Logger
	{
		// Token: 0x06000366 RID: 870 RVA: 0x0000B108 File Offset: 0x0000A108
		public RootLogger(Level level) : base("root")
		{
			this.Level = level;
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000B11C File Offset: 0x0000A11C
		public override Level EffectiveLevel
		{
			get
			{
				return base.Level;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000B124 File Offset: 0x0000A124
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000B12C File Offset: 0x0000A12C
		public override Level Level
		{
			get
			{
				return base.Level;
			}
			set
			{
				if (value == null)
				{
					LogLog.Error("RootLogger: You have tried to set a null level to root.", new LogException());
					return;
				}
				base.Level = value;
			}
		}
	}
}
