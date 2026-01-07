using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200017F RID: 383
	[XmlInclude(typeof(ResponseContext))]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[WebServiceBinding(Name = "EnterpriseReportManagerSoap", Namespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/")]
	[XmlInclude(typeof(ParameterValue))]
	[CLSCompliant(true)]
	public class EnterpriseReportManagerProxy : SoapHttpClientProtocol
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x0001A06E File Offset: 0x0001906E
		public EnterpriseReportManagerProxy()
		{
			base.Url = "http://localhost/websamples/EnterpriseReportManagerProxy.asmx";
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0001A088 File Offset: 0x00019088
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

		// Token: 0x060006BB RID: 1723 RVA: 0x0001A0BC File Offset: 0x000190BC
		public IAsyncResult BeginListChildObjects(ReportManagerRequest request, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("ListChildObjects", new object[]
			{
				request
			}, callback, asyncState);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0001A0E8 File Offset: 0x000190E8
		public ReportManagerResponse EndListChildObjects(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ReportManagerResponse)array[0];
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0001A10C File Offset: 0x0001910C
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservicemanager/9.1/ListChildObjectsEx", RequestNamespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ReportManagerResponse ListChildObjectsEx([XmlElement(IsNullable = true)] ReportManagerRequest request)
		{
			object[] array = base.Invoke("ListChildObjectsEx", new object[]
			{
				request
			});
			return (ReportManagerResponse)array[0];
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0001A140 File Offset: 0x00019140
		public IAsyncResult BeginListChildObjectsEx(ReportManagerRequest request, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("ListChildObjectsEx", new object[]
			{
				request
			}, callback, asyncState);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0001A16C File Offset: 0x0001916C
		public ReportManagerResponse EndListChildObjectsEx(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ReportManagerResponse)array[0];
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0001A190 File Offset: 0x00019190
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservicemanager/9.1/TestListChildObjectsEnterprise", RequestNamespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservicemanager/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ReportManagerResponse TestListChildObjectsEnterprise(string server, string parentID)
		{
			object[] array = base.Invoke("TestListChildObjectsEnterprise", new object[]
			{
				server,
				parentID
			});
			return (ReportManagerResponse)array[0];
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0001A1C8 File Offset: 0x000191C8
		public IAsyncResult BeginTestListChildObjectsEnterprise(string server, string parentID, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("TestListChildObjectsEnterprise", new object[]
			{
				server,
				parentID
			}, callback, asyncState);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0001A1F8 File Offset: 0x000191F8
		public ReportManagerResponse EndTestListChildObjectsEnterprise(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ReportManagerResponse)array[0];
		}
	}
}
