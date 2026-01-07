using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000156 RID: 342
	[CLSCompliant(true)]
	[XmlRoot]
	public class ReportStateInfo : ICloneable
	{
		// Token: 0x060005B5 RID: 1461 RVA: 0x000174C2 File Offset: 0x000164C2
		public ReportStateInfo()
		{
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00017500 File Offset: 0x00016500
		public ReportStateInfo(ReportStateInfo reportStateInfo)
		{
			if (reportStateInfo.ParameterFieldInfo != null)
			{
				this.ParameterFieldInfo = (ParameterFields)reportStateInfo.ParameterFieldInfo.Clone();
			}
			if (reportStateInfo.LogOnInfo != null)
			{
				this.LogOnInfo = (TableLogOnInfos)reportStateInfo.LogOnInfo.Clone();
			}
			this.RecordSelectionFormula = reportStateInfo.RecordSelectionFormula;
			this.ViewTimeSelectionFormula = reportStateInfo.ViewTimeSelectionFormula;
			if (reportStateInfo.DataSource != null)
			{
				this.DataSource = reportStateInfo.DataSource;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x000175C8 File Offset: 0x000165C8
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x000175E0 File Offset: 0x000165E0
		[XmlAttribute]
		public string RecordSelectionFormula
		{
			get
			{
				return this.m_RecordSelectionFormula;
			}
			set
			{
				this.m_RecordSelectionFormula = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x000175EC File Offset: 0x000165EC
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00017604 File Offset: 0x00016604
		[XmlElement("ParameterFieldInfoItem", typeof(ParameterField))]
		public ParameterFields ParameterFieldInfo
		{
			get
			{
				return this.m_ParameterFieldInfo;
			}
			set
			{
				this.m_ParameterFieldInfo = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00017610 File Offset: 0x00016610
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00017628 File Offset: 0x00016628
		[XmlElement("TableLogOnInfoItem", typeof(TableLogOnInfo))]
		public TableLogOnInfos LogOnInfo
		{
			get
			{
				return this.m_LogOnInfo;
			}
			set
			{
				this.m_LogOnInfo = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00017634 File Offset: 0x00016634
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0001764C File Offset: 0x0001664C
		[XmlIgnore]
		public object DataSource
		{
			get
			{
				return this.m_DataSource;
			}
			set
			{
				this.m_DataSource = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00017658 File Offset: 0x00016658
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x00017670 File Offset: 0x00016670
		[XmlAttribute]
		public string ViewTimeSelectionFormula
		{
			get
			{
				return this.m_ViewTimeSelectionFormula;
			}
			set
			{
				this.m_ViewTimeSelectionFormula = value;
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001767C File Offset: 0x0001667C
		public virtual object Clone()
		{
			return new ReportStateInfo(this);
		}

		// Token: 0x04000EB2 RID: 3762
		private ParameterFields m_ParameterFieldInfo = new ParameterFields();

		// Token: 0x04000EB3 RID: 3763
		private TableLogOnInfos m_LogOnInfo = new TableLogOnInfos();

		// Token: 0x04000EB4 RID: 3764
		private string m_RecordSelectionFormula = string.Empty;

		// Token: 0x04000EB5 RID: 3765
		private string m_ViewTimeSelectionFormula = string.Empty;

		// Token: 0x04000EB6 RID: 3766
		private object m_DataSource = null;
	}
}
