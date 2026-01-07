using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000035 RID: 53
	internal class LogOnDlgInfos : TableLogOnInfos
	{
		// Token: 0x170000A2 RID: 162
		public LogOnDlgInfo this[int index]
		{
			get
			{
				object obj = base[index];
				return (LogOnDlgInfo)obj;
			}
		}
	}
}
