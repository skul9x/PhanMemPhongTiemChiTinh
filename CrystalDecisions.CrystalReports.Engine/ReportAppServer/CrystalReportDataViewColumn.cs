using System;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x0200008F RID: 143
	public class CrystalReportDataViewColumn : ICloneable
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00020710 File Offset: 0x0001F710
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00020728 File Offset: 0x0001F728
		public virtual bool Visible
		{
			get
			{
				return this.m_bVisible;
			}
			set
			{
				this.m_bVisible = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00020734 File Offset: 0x0001F734
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0002074C File Offset: 0x0001F74C
		public virtual string Name
		{
			get
			{
				return this.m_sName;
			}
			set
			{
				this.m_sName = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00020758 File Offset: 0x0001F758
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00020770 File Offset: 0x0001F770
		public virtual string DisplayName
		{
			get
			{
				return this.m_sDispName;
			}
			set
			{
				this.m_sDispName = value;
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0002077C File Offset: 0x0001F77C
		public virtual object Clone()
		{
			return new CrystalReportDataViewColumn
			{
				Visible = this.Visible,
				Name = this.Name,
				DisplayName = this.DisplayName
			};
		}

		// Token: 0x04000469 RID: 1129
		private string m_sName = string.Empty;

		// Token: 0x0400046A RID: 1130
		private string m_sDispName = string.Empty;

		// Token: 0x0400046B RID: 1131
		private bool m_bVisible = false;
	}
}
