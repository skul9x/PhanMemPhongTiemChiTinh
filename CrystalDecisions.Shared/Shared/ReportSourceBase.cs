using System;
using System.Collections;
using System.Data;
using System.IO;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000F2 RID: 242
	public abstract class ReportSourceBase : IReportSource
	{
		// Token: 0x0600036D RID: 877
		public abstract void Dispose();

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600036E RID: 878
		// (set) Token: 0x0600036F RID: 879
		public abstract object DataSource { get; set; }

		// Token: 0x06000370 RID: 880
		public abstract Stream GetPage(PageRequestContext pageContext);

		// Token: 0x06000371 RID: 881
		public abstract Stream GetTotaller(TotallerRequestContext totallerReqContext);

		// Token: 0x06000372 RID: 882
		public abstract int GetLastPageNumber(ReportPageRequestContext reqContext);

		// Token: 0x06000373 RID: 883
		public abstract int FindText(FindTextRequestContext reqContext);

		// Token: 0x06000374 RID: 884
		public abstract int FindGroup(FindGroupContext reqContext);

		// Token: 0x06000375 RID: 885
		public abstract TotallerNodeID DrillGraph(DrillDownRequestContext reqContext);

		// Token: 0x06000376 RID: 886
		public abstract Stream ExportToStream(ExportRequestContext reqContext);

		// Token: 0x06000377 RID: 887
		public abstract void Refresh(RequestContext reqContext);

		// Token: 0x06000378 RID: 888
		public abstract ReportInfo GetReportInfo(RequestContext reqContext);

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000379 RID: 889
		// (set) Token: 0x0600037A RID: 890
		public abstract string ProjectDirectory { get; set; }

		// Token: 0x0600037B RID: 891
		public abstract DataSet GetGroupLevelData(GroupLevelDataRequest request);

		// Token: 0x0600037C RID: 892
		public abstract Stream GetReportParts(ReportPartRequestContext context);

		// Token: 0x0600037D RID: 893
		public abstract TotallerNodeID DrillPartGraph(DrillReportPartRequestContext reqContext);

		// Token: 0x0600037E RID: 894 RVA: 0x0000FE04 File Offset: 0x0000EE04
		public virtual ReportPartIDs GetInitialReportParts(RequestContext request)
		{
			return null;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000FE18 File Offset: 0x0000EE18
		public virtual ReportPartNavigationResult NavigateToReportPart(ReportPartNavigationRequest request)
		{
			return null;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000FE2B File Offset: 0x0000EE2B
		public virtual void SaveToViewState(Hashtable viewStateTable)
		{
			this.SaveToViewStateInternal(viewStateTable);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000FE36 File Offset: 0x0000EE36
		public virtual void SaveToViewStateForPrinting(Hashtable viewStateTable)
		{
			this.SaveToViewStateInternal(viewStateTable);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000FE44 File Offset: 0x0000EE44
		private void SaveToViewStateInternal(Hashtable viewStateTable)
		{
			if (!viewStateTable.Contains(ReportSourceBase.VIEWSTATEKEY_RPTSOURCE))
			{
				viewStateTable[ReportSourceBase.VIEWSTATEKEY_RPTSOURCE] = base.GetType().FullName;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0000FE78 File Offset: 0x0000EE78
		// (set) Token: 0x06000384 RID: 900 RVA: 0x0000FE90 File Offset: 0x0000EE90
		public virtual bool CreatedFromReportUri
		{
			get
			{
				return this.m_bCreatedFromReportUri;
			}
			set
			{
				this.m_bCreatedFromReportUri = value;
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000FE9C File Offset: 0x0000EE9C
		public virtual string GetReportUri()
		{
			return null;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0000FEB0 File Offset: 0x0000EEB0
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0000FEC8 File Offset: 0x0000EEC8
		public virtual ReportServiceVersionHeader ClientVersionHeader
		{
			get
			{
				return this.m_ClientVersionHeader;
			}
			set
			{
				this.m_ClientVersionHeader = value;
			}
		}

		// Token: 0x04000C15 RID: 3093
		public static readonly string VIEWSTATEKEY_RPTSOURCE = "RptSource";

		// Token: 0x04000C16 RID: 3094
		public static readonly string VIEWSTATEKEY_REPORTAPPSERVER = "ReportAppServer";

		// Token: 0x04000C17 RID: 3095
		public static readonly string VIEWSTATEKEY_REPORTURI = "ReportURI";

		// Token: 0x04000C18 RID: 3096
		public static readonly string VIEWSTATEKEY_ENTLOGONINFO = "EntLogonInfo";

		// Token: 0x04000C19 RID: 3097
		public static readonly string VIEWSTATEKEY_RPTCLIENTDOC_CLASS = "RptClientDocClass";

		// Token: 0x04000C1A RID: 3098
		public static readonly string VIEWSTATEKEY_RPTCLIENTDOC = "RptClientDoc";

		// Token: 0x04000C1B RID: 3099
		public static readonly string VIEWSTATEKEY_COMRPTSRC = "ComRptSrc";

		// Token: 0x04000C1C RID: 3100
		public static readonly string VIEWSTATEKEY_DESIGNMODE = "DesignMode";

		// Token: 0x04000C1D RID: 3101
		public static readonly string VIEWSTATEKEY_NAVTARGETREPORTURI = "NavTargetReportUri";

		// Token: 0x04000C1E RID: 3102
		public static readonly string VIEWSTATEKEY_SOAPPROXYURI = "SoapProxyUri";

		// Token: 0x04000C1F RID: 3103
		public static readonly string VIEWSTATEKEY_SOAPPROXYTIMEOUT = "SoapProxyTimeout";

		// Token: 0x04000C20 RID: 3104
		public static readonly string VIEWSTATEKEY_SOAPPROXYDOMAIN = "SoapProxyDomain";

		// Token: 0x04000C21 RID: 3105
		public static readonly string VIEWSTATEKEY_SOAPPROXYUSER = "SoapProxyUser";

		// Token: 0x04000C22 RID: 3106
		public static readonly string VIEWSTATEKEY_SOAPPROXYPASSWORD = "SoapProxyPwd";

		// Token: 0x04000C23 RID: 3107
		protected bool m_bCreatedFromReportUri = false;

		// Token: 0x04000C24 RID: 3108
		protected ReportServiceVersionHeader m_ClientVersionHeader = new ReportServiceVersionHeader();
	}
}
