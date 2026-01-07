using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000090 RID: 144
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	public class RASUtils
	{
		// Token: 0x060006BC RID: 1724 RVA: 0x000207E4 File Offset: 0x0001F7E4
		public static string GetURI(object docID)
		{
			string result = null;
			if (docID is ISCRPropertyBag)
			{
				ISCRPropertyBag iscrpropertyBag = (ISCRPropertyBag)docID;
				result = (string)iscrpropertyBag[EromPropertyBagConstants.DOCUMENT_PATH];
			}
			else if (docID is string)
			{
				result = (string)docID;
			}
			return result;
		}
	}
}
