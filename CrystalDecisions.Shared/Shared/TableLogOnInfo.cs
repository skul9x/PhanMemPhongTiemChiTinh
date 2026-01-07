using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200013A RID: 314
	[CLSCompliant(true)]
	[XmlRoot]
	public class TableLogOnInfo : ICloneable
	{
		// Token: 0x060003FC RID: 1020 RVA: 0x00010C8C File Offset: 0x0000FC8C
		public TableLogOnInfo()
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00010CB8 File Offset: 0x0000FCB8
		public TableLogOnInfo(TableLogOnInfo logOnInfo)
		{
			if (logOnInfo != null)
			{
				this.TableName = logOnInfo.TableName;
				this.ReportName = logOnInfo.ReportName;
				if (logOnInfo.ConnectionInfo != null)
				{
					this.m_ConnectionInfo = new ConnectionInfo(logOnInfo.ConnectionInfo);
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00010D34 File Offset: 0x0000FD34
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00010D4C File Offset: 0x0000FD4C
		[XmlAttribute]
		public string TableName
		{
			get
			{
				return this.m_TableName;
			}
			set
			{
				this.m_TableName = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00010D58 File Offset: 0x0000FD58
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00010D70 File Offset: 0x0000FD70
		[XmlAttribute]
		public string ReportName
		{
			get
			{
				return this.m_ReportName;
			}
			set
			{
				this.m_ReportName = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00010D7C File Offset: 0x0000FD7C
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00010D94 File Offset: 0x0000FD94
		[XmlElement("ConnectionInfoItem", typeof(ConnectionInfo), IsNullable = true)]
		public ConnectionInfo ConnectionInfo
		{
			get
			{
				return this.m_ConnectionInfo;
			}
			set
			{
				this.m_ConnectionInfo = value;
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00010DA0 File Offset: 0x0000FDA0
		public virtual object Clone()
		{
			return new TableLogOnInfo(this);
		}

		// Token: 0x04000E1C RID: 3612
		private string m_TableName = string.Empty;

		// Token: 0x04000E1D RID: 3613
		private string m_ReportName = string.Empty;

		// Token: 0x04000E1E RID: 3614
		private ConnectionInfo m_ConnectionInfo = new ConnectionInfo();
	}
}
