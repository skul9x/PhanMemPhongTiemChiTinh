using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200017E RID: 382
	[WebServiceBinding(Name = "ServerFileReportManagerSoap", Namespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/")]
	[XmlInclude(typeof(ResponseContext))]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlInclude(typeof(ParameterValue))]
	public class ServerFileReportManagerProxy : SoapHttpClientProtocol
	{
		// Token: 0x060006B2 RID: 1714 RVA: 0x00019F4F File Offset: 0x00018F4F
		public ServerFileReportManagerProxy()
		{
			base.Url = "http://localhost/websamples/ServerFileReportManagerProxy.asmx";
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00019F68 File Offset: 0x00018F68
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservicemanager/9.1/ListChildObjects", RequestNamespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ReportManagerResponse ListChildObjects([XmlElement(IsNullable = true)] ReportManagerRequest request)
		{
			object[] array = base.Invoke("ListChildObjects", new object[]
			{
				request
			});
			return (ReportManagerResponse)array[0];
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00019F9C File Offset: 0x00018F9C
		public IAsyncResult BeginListChildObjects(ReportManagerRequest request, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("ListChildObjects", new object[]
			{
				request
			}, callback, asyncState);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00019FC8 File Offset: 0x00018FC8
		public ReportManagerResponse EndListChildObjects(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ReportManagerResponse)array[0];
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00019FEC File Offset: 0x00018FEC
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservicemanager/9.1/TestListChildObjects", RequestNamespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ReportManagerResponse TestListChildObjects(string sReportPath)
		{
			object[] array = base.Invoke("TestListChildObjects", new object[]
			{
				sReportPath
			});
			return (ReportManagerResponse)array[0];
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0001A020 File Offset: 0x00019020
		public IAsyncResult BeginTestListChildObjects(string sReportPath, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("TestListChildObjects", new object[]
			{
				sReportPath
			}, callback, asyncState);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001A04C File Offset: 0x0001904C
		public ReportManagerResponse EndTestListChildObjects(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ReportManagerResponse)array[0];
		}
	}
}
