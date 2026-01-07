using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Web.Services;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200017D RID: 381
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[WebServiceBinding(Name = "RemoteReportProxySoap", Namespace = "http://crystaldecisions.com/reportwebservice/9.1/")]
	[XmlInclude(typeof(ParameterValue))]
	[CLSCompliant(true)]
	public class RemoteReportProxy : RemoteReportProxyBase
	{
		// Token: 0x060006B1 RID: 1713 RVA: 0x00019F0C File Offset: 0x00018F0C
		protected override WebRequest GetWebRequest(Uri uri)
		{
			WebRequest webRequest = base.GetWebRequest(uri);
			int contentLocale = SharedUtils.GetContentLocale();
			CultureInfo cultureInfo = new CultureInfo(contentLocale);
			string name = cultureInfo.Name;
			webRequest.Headers["Accept-Language"] = name;
			return webRequest;
		}
	}
}
