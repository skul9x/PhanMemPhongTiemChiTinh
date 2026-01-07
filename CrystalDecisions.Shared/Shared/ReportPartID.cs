using System;
using System.Collections;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200015D RID: 349
	[CLSCompliant(true)]
	[XmlRoot]
	public class ReportPartID : ICloneable
	{
		// Token: 0x060005F6 RID: 1526 RVA: 0x00017D06 File Offset: 0x00016D06
		public ReportPartID()
		{
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00017D34 File Offset: 0x00016D34
		public ReportPartID(ReportPartID part)
		{
			this.ObjectName = part.ObjectName;
			this.DataContext = part.DataContext;
			this.ReportUri = part.ReportUri;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00017D94 File Offset: 0x00016D94
		public virtual object Clone()
		{
			return new ReportPartID(this);
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00017DAC File Offset: 0x00016DAC
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x00017DC4 File Offset: 0x00016DC4
		[XmlAttribute]
		public string ObjectName
		{
			get
			{
				return this.m_ObjectName;
			}
			set
			{
				this.m_ObjectName = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00017DD0 File Offset: 0x00016DD0
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00017DE8 File Offset: 0x00016DE8
		[XmlAttribute]
		public string DataContext
		{
			get
			{
				return this.m_DataContext;
			}
			set
			{
				this.m_DataContext = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00017DF4 File Offset: 0x00016DF4
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00017E0C File Offset: 0x00016E0C
		[XmlAttribute]
		public string ReportUri
		{
			get
			{
				return this.m_sReportUri;
			}
			set
			{
				this.m_sReportUri = value;
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00017E18 File Offset: 0x00016E18
		public static ReportPartID LoadFromHashtable(Hashtable stateTable)
		{
			ReportPartID reportPartID = new ReportPartID();
			if (stateTable.ContainsKey(ReportPartID.KEY_NAME))
			{
				reportPartID.ObjectName = (string)SharedUtils.Decode(stateTable[ReportPartID.KEY_NAME]);
			}
			if (stateTable.ContainsKey(ReportPartID.KEY_DATACONTEXT))
			{
				reportPartID.DataContext = (string)SharedUtils.Decode(stateTable[ReportPartID.KEY_DATACONTEXT]);
			}
			if (stateTable.ContainsKey(ReportPartID.KEY_REPORTURI))
			{
				reportPartID.ReportUri = (string)SharedUtils.Decode(stateTable[ReportPartID.KEY_REPORTURI]);
			}
			return reportPartID;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00017EBC File Offset: 0x00016EBC
		public Hashtable SaveToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			string objectName = this.ObjectName;
			if (objectName != null && !objectName.Equals(string.Empty))
			{
				hashtable[ReportPartID.KEY_NAME] = SharedUtils.Encode(objectName);
			}
			string dataContext = this.DataContext;
			if (dataContext != null && !dataContext.Equals(string.Empty))
			{
				hashtable[ReportPartID.KEY_DATACONTEXT] = SharedUtils.Encode(dataContext);
			}
			string reportUri = this.ReportUri;
			if (reportUri != null && !reportUri.Equals(string.Empty))
			{
				hashtable[ReportPartID.KEY_REPORTURI] = SharedUtils.Encode(reportUri);
			}
			return hashtable;
		}

		// Token: 0x04000ED0 RID: 3792
		public static readonly string KEY_NAME = "Name";

		// Token: 0x04000ED1 RID: 3793
		public static readonly string KEY_DATACONTEXT = "DataContext";

		// Token: 0x04000ED2 RID: 3794
		public static readonly string KEY_REPORTURI = "ReportUri";

		// Token: 0x04000ED3 RID: 3795
		private string m_ObjectName = string.Empty;

		// Token: 0x04000ED4 RID: 3796
		private string m_DataContext = string.Empty;

		// Token: 0x04000ED5 RID: 3797
		private string m_sReportUri = string.Empty;
	}
}
