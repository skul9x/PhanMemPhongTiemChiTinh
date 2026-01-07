using System;
using System.Collections;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.XmlSerialize;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000014 RID: 20
	internal class ComReportSource : EromReportSourceBase
	{
		// Token: 0x060000AE RID: 174 RVA: 0x000055D0 File Offset: 0x000045D0
		internal ComReportSource(ISCRReportSource comReportSource, object objEnterpriseLogon)
		{
			this.m_comReportSource = comReportSource;
			if (objEnterpriseLogon == null)
			{
			}
			ISCRReportSourceInternal iscrreportSourceInternal = this.m_comReportSource as ISCRReportSourceInternal;
			if (iscrreportSourceInternal != null)
			{
				int contentLocale = SharedUtils.GetContentLocale();
				iscrreportSourceInternal.LocaleID = contentLocale;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005628 File Offset: 0x00004628
		~ComReportSource()
		{
			try
			{
				this.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005670 File Offset: 0x00004670
		public override void Dispose()
		{
			this.m_comReportSource = null;
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005684 File Offset: 0x00004684
		public override ISCRReportSource ReportSourceInterface
		{
			get
			{
				return this.m_comReportSource;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x0000569C File Offset: 0x0000469C
		protected override string ReportPath
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000056B4 File Offset: 0x000046B4
		protected override string ReportTitle
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000056CC File Offset: 0x000046CC
		public override void SaveToViewStateForPrinting(Hashtable viewStateTable)
		{
			base.SaveToViewStateForPrinting(viewStateTable);
			ISPersistXml ispersistXml = null;
			if (this.m_comReportSource != null)
			{
				ispersistXml = (this.m_comReportSource as ISPersistXml);
			}
			if (ispersistXml != null)
			{
				base.saveToViewStateInternal(viewStateTable, ReportSourceBase.VIEWSTATEKEY_COMRPTSRC, ispersistXml);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005714 File Offset: 0x00004714
		public static IReportSource CreateFromViewState(Hashtable viewStateTable)
		{
			IReportSource reportSource = null;
			ISPersistXml serializable = EromReportSourceBase.getSerializable(viewStateTable, ReportSourceBase.VIEWSTATEKEY_COMRPTSRC);
			IReportSource result;
			if (serializable == null)
			{
				result = reportSource;
			}
			else
			{
				ISCRReportSource iscrreportSource = serializable as ISCRReportSource;
				if (iscrreportSource == null)
				{
					ReportClientDocument reportClientDocument = serializable as ReportClientDocument;
					if (reportClientDocument != null)
					{
						iscrreportSource = reportClientDocument.ReportSource;
					}
				}
				if (iscrreportSource != null)
				{
					reportSource = new ComReportSource(iscrreportSource, null);
				}
				result = reportSource;
			}
			return result;
		}

		// Token: 0x0400003E RID: 62
		private ISCRReportSource m_comReportSource = null;
	}
}
