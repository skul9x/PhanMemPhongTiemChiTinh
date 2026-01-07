using System;
using System.ComponentModel;

namespace CrystalDecisions.Web
{
	// Token: 0x02000050 RID: 80
	public class DataSourceRef
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001D7D0 File Offset: 0x0001C7D0
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x0001D7E8 File Offset: 0x0001C7E8
		[DefaultValue("")]
		public virtual string DataSourceID
		{
			get
			{
				return this.m_DataSourceID;
			}
			set
			{
				this.m_DataSourceID = value;
				this.OnDataSourceRefChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001D800 File Offset: 0x0001C800
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001D818 File Offset: 0x0001C818
		[DefaultValue("")]
		public virtual string TableName
		{
			get
			{
				return this.m_TableName;
			}
			set
			{
				this.m_TableName = value;
				this.OnDataSourceRefChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0001D830 File Offset: 0x0001C830
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0001D848 File Offset: 0x0001C848
		[DefaultValue("")]
		public virtual string ReportName
		{
			get
			{
				return this.m_ReportName;
			}
			set
			{
				this.m_ReportName = value;
				this.OnDataSourceRefChanged(EventArgs.Empty);
			}
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600051D RID: 1309 RVA: 0x0001D85E File Offset: 0x0001C85E
		// (remove) Token: 0x0600051E RID: 1310 RVA: 0x0001D877 File Offset: 0x0001C877
		public virtual event EventHandler DataSourceRefChanged;

		// Token: 0x0600051F RID: 1311 RVA: 0x0001D890 File Offset: 0x0001C890
		protected virtual void OnDataSourceRefChanged(EventArgs e)
		{
			if (this.DataSourceRefChanged != null)
			{
				this.DataSourceRefChanged(this, e);
			}
		}

		// Token: 0x040002AA RID: 682
		private string m_DataSourceID = string.Empty;

		// Token: 0x040002AB RID: 683
		private string m_TableName = string.Empty;

		// Token: 0x040002AC RID: 684
		private string m_ReportName = string.Empty;
	}
}
