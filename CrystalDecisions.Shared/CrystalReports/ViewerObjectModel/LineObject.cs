using System;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200018D RID: 397
	internal class LineObject : ReportObject
	{
		// Token: 0x06000787 RID: 1927 RVA: 0x0001C482 File Offset: 0x0001B482
		internal LineObject()
		{
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0001C490 File Offset: 0x0001B490
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x0001C4A8 File Offset: 0x0001B4A8
		internal bool IsHoriz
		{
			get
			{
				return this.m_IsHoriz;
			}
			set
			{
				this.m_IsHoriz = value;
			}
		}

		// Token: 0x04000FD5 RID: 4053
		private bool m_IsHoriz;
	}
}
