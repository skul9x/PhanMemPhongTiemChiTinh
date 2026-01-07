using System;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000F9 RID: 249
	internal sealed class LoggerKey
	{
		// Token: 0x0600071F RID: 1823 RVA: 0x00015965 File Offset: 0x00014965
		internal LoggerKey(string name)
		{
			this.m_name = string.Intern(name);
			this.m_hashCache = name.GetHashCode();
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x00015985 File Offset: 0x00014985
		public override int GetHashCode()
		{
			return this.m_hashCache;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00015990 File Offset: 0x00014990
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			LoggerKey loggerKey = obj as LoggerKey;
			return loggerKey != null && this.m_name == loggerKey.m_name;
		}

		// Token: 0x04000288 RID: 648
		private readonly string m_name;

		// Token: 0x04000289 RID: 649
		private readonly int m_hashCache;
	}
}
