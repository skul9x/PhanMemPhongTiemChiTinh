using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200017C RID: 380
	[XmlInclude(typeof(ExportFormatOptions))]
	[DesignerCategory("code")]
	[WebServiceBinding(Name = "RemoteReportProxyBaseSoap", Namespace = "http://crystaldecisions.com/reportwebservice/9.1/")]
	[XmlInclude(typeof(ExportDestinationOptions))]
	[DebuggerStepThrough]
	[XmlInclude(typeof(ParameterValue))]
	[CLSCompliant(true)]
	public class RemoteReportProxyBase : SoapHttpClientProtocol
	{
		// Token: 0x06000680 RID: 1664 RVA: 0x00019714 File Offset: 0x00018714
		public RemoteReportProxyBase()
		{
			base.Url = "http://localhost/websamples/Chart_src_genproxy.asmx";
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0001972C File Offset: 0x0001872C
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x00019744 File Offset: 0x00018744
		public ReportServiceVersionHeader ReportServiceVersionHeaderValue
		{
			get
			{
				return this.reportServiceVersionHeaderValueField;
			}
			set
			{
				this.reportServiceVersionHeaderValueField = value;
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00019750 File Offset: 0x00018750
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/GetPage", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext GetPage([XmlElement(IsNullable = true)] PageRequestContext reqContext)
		{
			object[] array = base.Invoke("GetPage", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00019784 File Offset: 0x00018784
		public IAsyncResult BeginGetPage(PageRequestContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetPage", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x000197B0 File Offset: 0x000187B0
		public ResponseContext EndGetPage(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x000197D4 File Offset: 0x000187D4
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/GetTotaller", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext GetTotaller([XmlElement(IsNullable = true)] TotallerRequestContext reqContext)
		{
			object[] array = base.Invoke("GetTotaller", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00019808 File Offset: 0x00018808
		public IAsyncResult BeginGetTotaller(TotallerRequestContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetTotaller", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00019834 File Offset: 0x00018834
		public ResponseContext EndGetTotaller(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00019858 File Offset: 0x00018858
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/GetLastPageNumber", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext GetLastPageNumber([XmlElement(IsNullable = true)] ReportPageRequestContext reqContext)
		{
			object[] array = base.Invoke("GetLastPageNumber", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001988C File Offset: 0x0001888C
		public IAsyncResult BeginGetLastPageNumber(ReportPageRequestContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetLastPageNumber", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x000198B8 File Offset: 0x000188B8
		public ResponseContext EndGetLastPageNumber(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x000198DC File Offset: 0x000188DC
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/FindText", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext FindText([XmlElement(IsNullable = true)] FindTextRequestContext reqContext)
		{
			object[] array = base.Invoke("FindText", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00019910 File Offset: 0x00018910
		public IAsyncResult BeginFindText(FindTextRequestContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("FindText", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001993C File Offset: 0x0001893C
		public ResponseContext EndFindText(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00019960 File Offset: 0x00018960
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/FindGroup", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext FindGroup([XmlElement(IsNullable = true)] FindGroupContext reqContext)
		{
			object[] array = base.Invoke("FindGroup", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00019994 File Offset: 0x00018994
		public IAsyncResult BeginFindGroup(FindGroupContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("FindGroup", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000199C0 File Offset: 0x000189C0
		public ResponseContext EndFindGroup(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000199E4 File Offset: 0x000189E4
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/DrillGraph", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext DrillGraph([XmlElement(IsNullable = true)] DrillDownRequestContext reqContext)
		{
			object[] array = base.Invoke("DrillGraph", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00019A18 File Offset: 0x00018A18
		public IAsyncResult BeginDrillGraph(DrillDownRequestContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("DrillGraph", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00019A44 File Offset: 0x00018A44
		public ResponseContext EndDrillGraph(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00019A68 File Offset: 0x00018A68
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/Refresh", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext Refresh([XmlElement(IsNullable = true)] RequestContext reqContext)
		{
			object[] array = base.Invoke("Refresh", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00019A9C File Offset: 0x00018A9C
		public IAsyncResult BeginRefresh(RequestContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("Refresh", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00019AC8 File Offset: 0x00018AC8
		public ResponseContext EndRefresh(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00019AEC File Offset: 0x00018AEC
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/Export", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext Export([XmlElement(IsNullable = true)] ExportRequestContext reqContext)
		{
			object[] array = base.Invoke("Export", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00019B20 File Offset: 0x00018B20
		public IAsyncResult BeginExport(ExportRequestContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("Export", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00019B4C File Offset: 0x00018B4C
		public ResponseContext EndExport(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00019B70 File Offset: 0x00018B70
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/GetReportInfo", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext GetReportInfo([XmlElement(IsNullable = true)] RequestContext reqContext)
		{
			object[] array = base.Invoke("GetReportInfo", new object[]
			{
				reqContext
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00019BA4 File Offset: 0x00018BA4
		public IAsyncResult BeginGetReportInfo(RequestContext reqContext, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetReportInfo", new object[]
			{
				reqContext
			}, callback, asyncState);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00019BD0 File Offset: 0x00018BD0
		public ResponseContext EndGetReportInfo(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00019BF4 File Offset: 0x00018BF4
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/GetGroupLevelData", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext GetGroupLevelData([XmlElement(IsNullable = true)] GroupLevelDataRequest request)
		{
			object[] array = base.Invoke("GetGroupLevelData", new object[]
			{
				request
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00019C28 File Offset: 0x00018C28
		public IAsyncResult BeginGetGroupLevelData(GroupLevelDataRequest request, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetGroupLevelData", new object[]
			{
				request
			}, callback, asyncState);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00019C54 File Offset: 0x00018C54
		public ResponseContext EndGetGroupLevelData(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00019C78 File Offset: 0x00018C78
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/GetReportParts", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext GetReportParts([XmlElement(IsNullable = true)] ReportPartRequestContext request)
		{
			object[] array = base.Invoke("GetReportParts", new object[]
			{
				request
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00019CAC File Offset: 0x00018CAC
		public IAsyncResult BeginGetReportParts(ReportPartRequestContext request, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetReportParts", new object[]
			{
				request
			}, callback, asyncState);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00019CD8 File Offset: 0x00018CD8
		public ResponseContext EndGetReportParts(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00019CFC File Offset: 0x00018CFC
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/DrillPartGraph", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext DrillPartGraph([XmlElement(IsNullable = true)] DrillReportPartRequestContext request)
		{
			object[] array = base.Invoke("DrillPartGraph", new object[]
			{
				request
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00019D30 File Offset: 0x00018D30
		public IAsyncResult BeginDrillPartGraph(DrillReportPartRequestContext request, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("DrillPartGraph", new object[]
			{
				request
			}, callback, asyncState);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00019D5C File Offset: 0x00018D5C
		public ResponseContext EndDrillPartGraph(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00019D80 File Offset: 0x00018D80
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/GetInitialReportParts", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext GetInitialReportParts([XmlElement(IsNullable = true)] RequestContext request)
		{
			object[] array = base.Invoke("GetInitialReportParts", new object[]
			{
				request
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00019DB4 File Offset: 0x00018DB4
		public IAsyncResult BeginGetInitialReportParts(RequestContext request, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetInitialReportParts", new object[]
			{
				request
			}, callback, asyncState);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00019DE0 File Offset: 0x00018DE0
		public ResponseContext EndGetInitialReportParts(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00019E04 File Offset: 0x00018E04
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/NavigateToReportPart", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext NavigateToReportPart([XmlElement(IsNullable = true)] ReportPartNavigationRequest request)
		{
			object[] array = base.Invoke("NavigateToReportPart", new object[]
			{
				request
			});
			return (ResponseContext)array[0];
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00019E38 File Offset: 0x00018E38
		public IAsyncResult BeginNavigateToReportPart(ReportPartNavigationRequest request, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("NavigateToReportPart", new object[]
			{
				request
			}, callback, asyncState);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00019E64 File Offset: 0x00018E64
		public ResponseContext EndNavigateToReportPart(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00019E88 File Offset: 0x00018E88
		[SoapHeader("ReportServiceVersionHeaderValue")]
		[SoapDocumentMethod("http://crystaldecisions.com/reportwebservice/9.1/TestReport", RequestNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", ResponseNamespace = "http://crystaldecisions.com/reportwebservice/9.1/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		[return: XmlElement(IsNullable = true)]
		public ResponseContext TestReport()
		{
			object[] array = base.Invoke("TestReport", new object[0]);
			return (ResponseContext)array[0];
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00019EB4 File Offset: 0x00018EB4
		public IAsyncResult BeginTestReport(AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("TestReport", new object[0], callback, asyncState);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00019EDC File Offset: 0x00018EDC
		public ResponseContext EndTestReport(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (ResponseContext)array[0];
		}

		// Token: 0x04000F8D RID: 3981
		private ReportServiceVersionHeader reportServiceVersionHeaderValueField;
	}
}
