using System;
using System.Collections;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000E9 RID: 233
	[CLSCompliant(true)]
	public class ReportComponentFactory
	{
		// Token: 0x0600032D RID: 813 RVA: 0x0000F938 File Offset: 0x0000E938
		public static IReportComponent FromUri(string sReportUri)
		{
			Uri uri = new Uri(sReportUri);
			IReportComponent result;
			if (uri.Scheme.Equals(ReportComponentFactory.SCHEME_ENTERPRISEREPORT) || uri.Scheme.Equals(ReportComponentFactory.SCHEME_ENTERPRISE_CUID) || uri.Scheme.Equals(ReportComponentFactory.SCHEME_ENTERPRISE_RUID))
			{
				result = EnterpriseReport.FromUri(sReportUri);
			}
			else
			{
				if (!uri.Scheme.Equals(ReportComponentFactory.SCHEME_SERVERFILEREPORT))
				{
					string message = string.Format(SharedSys.GetString("IDS_RPTCOMP_INVALID_SCHEME"), uri.Scheme, sReportUri);
					throw new CrystalReportsException(message);
				}
				result = ServerFileReport.FromUri(sReportUri);
			}
			return result;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000F9D8 File Offset: 0x0000E9D8
		public static ArrayList ParseQueryString(string sQuery)
		{
			ArrayList arrayList = new ArrayList();
			if (sQuery != null && sQuery.Length > 0 && sQuery[0] == ReportComponentFactory.URI_QUESTION)
			{
				sQuery = sQuery.Substring(1);
			}
			ArrayList result;
			if (sQuery == null || sQuery.Length == 0)
			{
				result = arrayList;
			}
			else
			{
				foreach (string text in sQuery.Split(new char[]
				{
					ReportComponentFactory.URI_AND
				}))
				{
					string[] array2 = text.Split(new char[]
					{
						ReportComponentFactory.URI_EQUALS
					});
					DictionaryEntry dictionaryEntry = default(DictionaryEntry);
					dictionaryEntry.Key = array2[0];
					if (array2.Length > 1)
					{
						dictionaryEntry.Value = array2[1];
					}
					arrayList.Add(dictionaryEntry);
				}
				result = arrayList;
			}
			return result;
		}

		// Token: 0x04000BFE RID: 3070
		public static string SCHEME_ENTERPRISEREPORT = "ceis";

		// Token: 0x04000BFF RID: 3071
		public static string SCHEME_ENTERPRISE_CUID = "cecuid";

		// Token: 0x04000C00 RID: 3072
		public static string SCHEME_ENTERPRISE_RUID = "ceruid";

		// Token: 0x04000C01 RID: 3073
		public static string SCHEME_SERVERFILEREPORT = "crnet-sfr";

		// Token: 0x04000C02 RID: 3074
		public static char URI_PATHDELIMITER = '/';

		// Token: 0x04000C03 RID: 3075
		public static char URI_QUESTION = '?';

		// Token: 0x04000C04 RID: 3076
		public static char URI_EQUALS = '=';

		// Token: 0x04000C05 RID: 3077
		public static char URI_AND = '&';
	}
}
