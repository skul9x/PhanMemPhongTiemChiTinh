using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001BA RID: 442
	public class SubreportObjectInstance : ReportObjectInstance
	{
		// Token: 0x06000929 RID: 2345 RVA: 0x0002002B File Offset: 0x0001F02B
		public SubreportObjectInstance()
		{
			this.m_Kind = ReportObjectInstanceKind.SubreportObjectInstance;
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00020068 File Offset: 0x0001F068
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x00020080 File Offset: 0x0001F080
		public FontColor FontColor
		{
			get
			{
				return this.m_FontColor;
			}
			set
			{
				this.m_FontColor = value;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x0002008C File Offset: 0x0001F08C
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x000200A4 File Offset: 0x0001F0A4
		public PageObject SubreportPage
		{
			get
			{
				return this.m_SubreportPage;
			}
			set
			{
				this.m_SubreportPage = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x000200B0 File Offset: 0x0001F0B0
		// (set) Token: 0x0600092F RID: 2351 RVA: 0x000200C8 File Offset: 0x0001F0C8
		public string TabText
		{
			get
			{
				return this.m_TabText;
			}
			set
			{
				this.m_TabText = value;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x000200D4 File Offset: 0x0001F0D4
		public string SubreportName
		{
			get
			{
				string result;
				if (this.m_ReportObject != null)
				{
					result = ((SubReportObject)this.m_ReportObject).ReportName;
				}
				else
				{
					result = this.m_SubreportName;
				}
				return result;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00020110 File Offset: 0x0001F110
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x00020128 File Offset: 0x0001F128
		public bool IsOnDemandSubreport
		{
			get
			{
				return this.m_OnDemandSubreport;
			}
			set
			{
				this.m_OnDemandSubreport = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00020134 File Offset: 0x0001F134
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x0002014C File Offset: 0x0001F14C
		public string DisplayString
		{
			get
			{
				return this.m_DisplayString;
			}
			set
			{
				this.m_DisplayString = value;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00020158 File Offset: 0x0001F158
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x00020170 File Offset: 0x0001F170
		public int OnDemandSubreportIndex
		{
			get
			{
				return this.m_OnDemandSubreportIndex;
			}
			set
			{
				this.m_OnDemandSubreportIndex = value;
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0002017C File Offset: 0x0001F17C
		public override bool findString(string searchString, ref int nInstancesToIgnore)
		{
			return this.m_SubreportPage != null && this.m_SubreportPage.findString(searchString, ref nInstancesToIgnore);
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x000201AC File Offset: 0x0001F1AC
		public override string getObjectText()
		{
			return this.SubreportName;
		}

		// Token: 0x04001080 RID: 4224
		private FontColor m_FontColor = null;

		// Token: 0x04001081 RID: 4225
		private PageObject m_SubreportPage = null;

		// Token: 0x04001082 RID: 4226
		private string m_TabText = null;

		// Token: 0x04001083 RID: 4227
		private string m_SubreportName = null;

		// Token: 0x04001084 RID: 4228
		private bool m_OnDemandSubreport = false;

		// Token: 0x04001085 RID: 4229
		private string m_DisplayString = null;

		// Token: 0x04001086 RID: 4230
		private int m_OnDemandSubreportIndex;
	}
}
