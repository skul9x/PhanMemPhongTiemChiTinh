using System;
using System.IO;
using System.Security.Permissions;
using System.Web.Services;
using System.Web.Services.Protocols;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x02000046 RID: 70
	[WebService(Namespace = "http://crystaldecisions.com/reportwebservice/9.1/")]
	public class ReportServiceBase : WebService, IReportService
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0001BA34 File Offset: 0x0001AA34
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x0001BA4C File Offset: 0x0001AA4C
		protected object ReportSource
		{
			get
			{
				return this.m_RawReportSource;
			}
			set
			{
				this.m_RawReportSource = value;
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001BA58 File Offset: 0x0001AA58
		[DummyPermission(SecurityAction.Demand)]
		protected virtual IReportSource SetupReportSource(RequestContext req)
		{
			IReportSource result;
			if (this.m_RawReportSource == null)
			{
				result = null;
			}
			else
			{
				bool isDesignMode = false;
				string text = ReportSourceFactory.DEFAULT_REPORTSOURCEFACTORYCLASSNAME;
				if (req != null)
				{
					isDesignMode = req.IsForDesignMode;
					this.SetupRequest(req);
					text = req.ReportSourceFactoryClassName;
					if (SharedUtils.StringIsEmpty(text))
					{
						text = this.m_sReportSourceFactoryClassName;
						if (SharedUtils.StringIsEmpty(text))
						{
							text = ReportSourceFactory.DEFAULT_REPORTSOURCEFACTORYCLASSNAME;
						}
					}
				}
				IReportSourceFactory reportSourceFactory = ReportSourceFactoryBase.CreateFactory(text);
				object objEnterpriseLogon = null;
				if (req != null)
				{
					objEnterpriseLogon = reportSourceFactory.StringToObject(req.EnterpriseLogonToken);
				}
				IReportSource reportSource;
				if (req != null && req.NavigateTargetReportUri != null && req.NavigateTargetReportUri.Length > 0)
				{
					reportSource = reportSourceFactory.CreateReportSourceForNavigateTarget(this.m_RawReportSource, objEnterpriseLogon, isDesignMode, true, req.NavigateTargetReportUri);
				}
				else
				{
					reportSource = reportSourceFactory.CreateReportSource(this.m_RawReportSource, objEnterpriseLogon, isDesignMode, true);
				}
				reportSource.ClientVersionHeader = this.m_ClientVersionHeader;
				if (req != null)
				{
					reportSource.DataSource = req.ReportState.DataSource;
				}
				result = reportSource;
			}
			return result;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001BB88 File Offset: 0x0001AB88
		protected void SetupRequest(RequestContext req)
		{
			if (req != null)
			{
				req.ReportState.RecordSelectionFormula = SharedUtils.DecodeWebServiceText(req.ReportState.RecordSelectionFormula);
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001BBBC File Offset: 0x0001ABBC
		protected virtual void FinishRequest(RequestContext request, ResponseContext response)
		{
			if (response.ReturnedObject is ReportInfo)
			{
				ReportInfo reportInfo = response.ReturnedObject as ReportInfo;
				reportInfo.RecordSelectionFormula = SharedUtils.EncodeWebServiceText(reportInfo.RecordSelectionFormula);
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001BC00 File Offset: 0x0001AC00
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext GetPage(PageRequestContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					Stream page = reportSource.GetPage(reqContext);
					this.StreamToBase64Response(page, ref responseContext);
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001BCAC File Offset: 0x0001ACAC
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext GetTotaller(TotallerRequestContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					Stream totaller = reportSource.GetTotaller(reqContext);
					this.StreamToBase64Response(totaller, ref responseContext);
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001BD58 File Offset: 0x0001AD58
		[WebMethod]
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		public virtual ResponseContext GetLastPageNumber(ReportPageRequestContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					int lastPageNumber = reportSource.GetLastPageNumber(reqContext);
					responseContext.ReturnedObject = lastPageNumber;
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001BE08 File Offset: 0x0001AE08
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext FindText(FindTextRequestContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					int num = reportSource.FindText(reqContext);
					responseContext.ReturnedObject = num;
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001BEB8 File Offset: 0x0001AEB8
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext FindGroup(FindGroupContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					int num = reportSource.FindGroup(reqContext);
					responseContext.ReturnedObject = num;
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0001BF68 File Offset: 0x0001AF68
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext DrillGraph(DrillDownRequestContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					TotallerNodeID returnedObject = reportSource.DrillGraph(reqContext);
					responseContext.ReturnedObject = returnedObject;
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001C010 File Offset: 0x0001B010
		[WebMethod]
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		public virtual ResponseContext Refresh(RequestContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					reportSource.Refresh(reqContext);
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001C0B0 File Offset: 0x0001B0B0
		[WebMethod]
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		public virtual ResponseContext Export(ExportRequestContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					Stream inputStream = reportSource.ExportToStream(reqContext);
					this.StreamToBase64Response(inputStream, ref responseContext);
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001C15C File Offset: 0x0001B15C
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext GetReportInfo(RequestContext reqContext)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(reqContext);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					responseContext.ReturnedObject = reportSource.GetReportInfo(reqContext);
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(reqContext, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001C200 File Offset: 0x0001B200
		protected void setupErrorInfo(Exception e, ref ResponseContext response)
		{
			if (e.Message == null || e.Message == string.Empty)
			{
				response.SetErrorInfo(e.ToString());
			}
			else
			{
				response.SetErrorInfo(e.Message);
			}
			response.ExceptionTypeName = e.GetType().FullName;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001C264 File Offset: 0x0001B264
		[WebMethod]
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		public virtual ResponseContext GetGroupLevelData(GroupLevelDataRequest request)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(request);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					responseContext.ReturnedObject = reportSource.GetGroupLevelData(request);
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(null, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001C308 File Offset: 0x0001B308
		[WebMethod]
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		public virtual ResponseContext GetReportParts(ReportPartRequestContext request)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(request);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					Stream reportParts = reportSource.GetReportParts(request);
					this.StreamToBase64Response(reportParts, ref responseContext);
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(request, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001C3B4 File Offset: 0x0001B3B4
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext DrillPartGraph(DrillReportPartRequestContext request)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(request);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					TotallerNodeID returnedObject = reportSource.DrillPartGraph(request);
					responseContext.ReturnedObject = returnedObject;
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(request, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001C45C File Offset: 0x0001B45C
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext GetInitialReportParts(RequestContext request)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(request);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					ReportPartIDs initialReportParts = reportSource.GetInitialReportParts(request);
					ReportPartIDsHolder reportPartIDsHolder = new ReportPartIDsHolder();
					reportPartIDsHolder.ReportPartIDs = initialReportParts;
					responseContext.ReturnedObject = reportPartIDsHolder;
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(request, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0001C514 File Offset: 0x0001B514
		[WebMethod]
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		public virtual ResponseContext NavigateToReportPart(ReportPartNavigationRequest request)
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(request);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					ReportPartNavigationResult returnedObject = reportSource.NavigateToReportPart(request);
					responseContext.ReturnedObject = returnedObject;
				}
				catch (Exception e)
				{
					this.setupErrorInfo(e, ref responseContext);
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(request, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0001C5BC File Offset: 0x0001B5BC
		[SoapHeader("m_ClientVersionHeader", Direction = SoapHeaderDirection.In)]
		[WebMethod]
		public virtual ResponseContext TestReport()
		{
			ResponseContext responseContext = new ResponseContext();
			IReportSource reportSource = this.SetupReportSource(null);
			ResponseContext result;
			if (reportSource == null)
			{
				responseContext.SetErrorInfo(WebServicesSys.GetString("IDS_ERR_CANNOT_CREATE_REPORTSOURCE"));
				result = responseContext;
			}
			else
			{
				try
				{
					PageRequestContext reqContext = new PageRequestContext();
					responseContext.ReturnedObject = reportSource.GetReportInfo(reqContext);
				}
				catch (Exception ex)
				{
					responseContext.SetErrorInfo(ex.ToString());
				}
				catch
				{
					this.setupErrorInfo(new CrystalReportsException("Non-CLS Exception"), ref responseContext);
				}
				this.FinishRequest(null, responseContext);
				result = responseContext;
			}
			return result;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0001C66C File Offset: 0x0001B66C
		protected void StreamToBase64Response(Stream inputStream, ref ResponseContext response)
		{
			inputStream.Seek(0L, SeekOrigin.Begin);
			long length = inputStream.Length;
			int num = (int)length;
			byte[] array = new byte[num];
			inputStream.Read(array, 0, num);
			response.ReturnedObjectType = ResponseContext.EnumReturnType.BYTEARRAYINSTRING;
			response.ReturnedObject = Convert.ToBase64String(array);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001C6B8 File Offset: 0x0001B6B8
		protected override void Dispose(bool bDisposeManaged)
		{
			try
			{
				base.Dispose(bDisposeManaged);
			}
			finally
			{
				SharedUtils.RequestLcid = 0;
			}
		}

		// Token: 0x04000293 RID: 659
		protected object m_RawReportSource = null;

		// Token: 0x04000294 RID: 660
		protected string m_sReportSourceFactoryClassName = ReportSourceFactory.DEFAULT_REPORTSOURCEFACTORYCLASSNAME;

		// Token: 0x04000295 RID: 661
		public ReportServiceVersionHeader m_ClientVersionHeader = null;
	}
}
