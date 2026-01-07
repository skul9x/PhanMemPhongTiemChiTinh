using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200014C RID: 332
	[XmlRoot]
	[CLSCompliant(true)]
	public class ReportInfo : ICloneable
	{
		// Token: 0x06000531 RID: 1329 RVA: 0x000150BC File Offset: 0x000140BC
		public ReportInfo()
		{
			this.m_PageContentSize.Width = 0;
			this.m_PageContentSize.Height = 0;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00015144 File Offset: 0x00014144
		public ReportInfo(ReportInfo reportInfo)
		{
			this.ReportTitle = reportInfo.ReportTitle;
			this.ReportFileName = reportInfo.ReportFileName;
			this.PrinterName = reportInfo.PrinterName;
			if (reportInfo.ParameterFieldInfo != null)
			{
				this.ParameterFieldInfo = (ParameterFields)reportInfo.ParameterFieldInfo.Clone();
			}
			if (reportInfo.LogOnInfo != null)
			{
				this.LogOnInfo = (TableLogOnInfos)reportInfo.LogOnInfo.Clone();
			}
			this.m_PageContentSize.Width = reportInfo.PageContentSize.Width;
			this.m_PageContentSize.Height = reportInfo.PageContentSize.Height;
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00015250 File Offset: 0x00014250
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00015268 File Offset: 0x00014268
		[XmlAttribute]
		public string ReportTitle
		{
			get
			{
				return this.m_ReportTitle;
			}
			set
			{
				this.m_ReportTitle = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00015274 File Offset: 0x00014274
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0001528C File Offset: 0x0001428C
		[XmlAttribute]
		public string ReportFileName
		{
			get
			{
				return this.m_ReportFileName;
			}
			set
			{
				this.m_ReportFileName = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00015298 File Offset: 0x00014298
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x000152B0 File Offset: 0x000142B0
		[XmlAttribute]
		public string PrinterName
		{
			get
			{
				return this.m_PrinterName;
			}
			set
			{
				this.m_PrinterName = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x000152BC File Offset: 0x000142BC
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x000152D4 File Offset: 0x000142D4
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

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x000152E0 File Offset: 0x000142E0
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x000152F8 File Offset: 0x000142F8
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

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00015304 File Offset: 0x00014304
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x0001531C File Offset: 0x0001431C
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

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00015328 File Offset: 0x00014328
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x00015340 File Offset: 0x00014340
		[XmlElement("PageContentSizeItem", typeof(TwipSize))]
		public TwipSize PageContentSize
		{
			get
			{
				return this.m_PageContentSize;
			}
			set
			{
				this.m_PageContentSize = value;
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001534C File Offset: 0x0001434C
		public virtual object Clone()
		{
			return new ReportInfo(this);
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x00015364 File Offset: 0x00014364
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x0001537C File Offset: 0x0001437C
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

		// Token: 0x04000E62 RID: 3682
		private string m_ReportTitle = string.Empty;

		// Token: 0x04000E63 RID: 3683
		private string m_ReportFileName = string.Empty;

		// Token: 0x04000E64 RID: 3684
		private string m_PrinterName = string.Empty;

		// Token: 0x04000E65 RID: 3685
		private ParameterFields m_ParameterFieldInfo = new ParameterFields();

		// Token: 0x04000E66 RID: 3686
		private TableLogOnInfos m_LogOnInfo = new TableLogOnInfos();

		// Token: 0x04000E67 RID: 3687
		private TwipSize m_PageContentSize = default(TwipSize);

		// Token: 0x04000E68 RID: 3688
		private string m_RecordSelectionFormula = string.Empty;

		// Token: 0x04000E69 RID: 3689
		private string m_ViewTimeSelectionFormula = string.Empty;
	}
}
