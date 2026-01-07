using System;

namespace log4net.Core
{
	// Token: 0x020000C6 RID: 198
	[Serializable]
	public sealed class Level : IComparable
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x00011685 File Offset: 0x00010685
		public Level(int level, string levelName, string displayName)
		{
			if (levelName == null)
			{
				throw new ArgumentNullException("levelName");
			}
			if (displayName == null)
			{
				throw new ArgumentNullException("displayName");
			}
			this.m_levelValue = level;
			this.m_levelName = string.Intern(levelName);
			this.m_levelDisplayName = displayName;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000116C3 File Offset: 0x000106C3
		public Level(int level, string levelName) : this(level, levelName, levelName)
		{
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x000116CE File Offset: 0x000106CE
		public string Name
		{
			get
			{
				return this.m_levelName;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x000116D6 File Offset: 0x000106D6
		public int Value
		{
			get
			{
				return this.m_levelValue;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x000116DE File Offset: 0x000106DE
		public string DisplayName
		{
			get
			{
				return this.m_levelDisplayName;
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000116E6 File Offset: 0x000106E6
		public override string ToString()
		{
			return this.m_levelName;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000116F0 File Offset: 0x000106F0
		public override bool Equals(object o)
		{
			Level level = o as Level;
			if (level != null)
			{
				return this.m_levelValue == level.m_levelValue;
			}
			return base.Equals(o);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00011723 File Offset: 0x00010723
		public override int GetHashCode()
		{
			return this.m_levelValue;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001172C File Offset: 0x0001072C
		public int CompareTo(object r)
		{
			Level level = r as Level;
			if (level != null)
			{
				return Level.Compare(this, level);
			}
			throw new ArgumentException("Parameter: r, Value: [" + r + "] is not an instance of Level");
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00011766 File Offset: 0x00010766
		public static bool operator >(Level l, Level r)
		{
			return l.m_levelValue > r.m_levelValue;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00011776 File Offset: 0x00010776
		public static bool operator <(Level l, Level r)
		{
			return l.m_levelValue < r.m_levelValue;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00011786 File Offset: 0x00010786
		public static bool operator >=(Level l, Level r)
		{
			return l.m_levelValue >= r.m_levelValue;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00011799 File Offset: 0x00010799
		public static bool operator <=(Level l, Level r)
		{
			return l.m_levelValue <= r.m_levelValue;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x000117AC File Offset: 0x000107AC
		public static bool operator ==(Level l, Level r)
		{
			if (l != null && r != null)
			{
				return l.m_levelValue == r.m_levelValue;
			}
			return l == r;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x000117C7 File Offset: 0x000107C7
		public static bool operator !=(Level l, Level r)
		{
			return !(l == r);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000117D3 File Offset: 0x000107D3
		public static int Compare(Level l, Level r)
		{
			if (l == r)
			{
				return 0;
			}
			if (l == null && r == null)
			{
				return 0;
			}
			if (l == null)
			{
				return -1;
			}
			if (r == null)
			{
				return 1;
			}
			return l.m_levelValue - r.m_levelValue;
		}

		// Token: 0x040001FB RID: 507
		public static readonly Level Off = new Level(int.MaxValue, "OFF");

		// Token: 0x040001FC RID: 508
		public static readonly Level Emergency = new Level(120000, "EMERGENCY");

		// Token: 0x040001FD RID: 509
		public static readonly Level Fatal = new Level(110000, "FATAL");

		// Token: 0x040001FE RID: 510
		public static readonly Level Alert = new Level(100000, "ALERT");

		// Token: 0x040001FF RID: 511
		public static readonly Level Critical = new Level(90000, "CRITICAL");

		// Token: 0x04000200 RID: 512
		public static readonly Level Severe = new Level(80000, "SEVERE");

		// Token: 0x04000201 RID: 513
		public static readonly Level Error = new Level(70000, "ERROR");

		// Token: 0x04000202 RID: 514
		public static readonly Level Warn = new Level(60000, "WARN");

		// Token: 0x04000203 RID: 515
		public static readonly Level Notice = new Level(50000, "NOTICE");

		// Token: 0x04000204 RID: 516
		public static readonly Level Info = new Level(40000, "INFO");

		// Token: 0x04000205 RID: 517
		public static readonly Level Debug = new Level(30000, "DEBUG");

		// Token: 0x04000206 RID: 518
		public static readonly Level Fine = new Level(30000, "FINE");

		// Token: 0x04000207 RID: 519
		public static readonly Level Trace = new Level(20000, "TRACE");

		// Token: 0x04000208 RID: 520
		public static readonly Level Finer = new Level(20000, "FINER");

		// Token: 0x04000209 RID: 521
		public static readonly Level Verbose = new Level(10000, "VERBOSE");

		// Token: 0x0400020A RID: 522
		public static readonly Level Finest = new Level(10000, "FINEST");

		// Token: 0x0400020B RID: 523
		public static readonly Level All = new Level(int.MinValue, "ALL");

		// Token: 0x0400020C RID: 524
		private readonly int m_levelValue;

		// Token: 0x0400020D RID: 525
		private readonly string m_levelName;

		// Token: 0x0400020E RID: 526
		private readonly string m_levelDisplayName;
	}
}
