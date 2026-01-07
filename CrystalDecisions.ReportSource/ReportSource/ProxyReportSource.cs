using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000006 RID: 6
	public class ProxyReportSource : ReportSourceBase
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002A5C File Offset: 0x00001A5C
		[DummyPermission(SecurityAction.Demand)]
		public ProxyReportSource(bool isDesignMode, object objNavigateTarget, object objEnterpriseLogon, IReportSourceFactory rptSourceFactory)
		{
			this.m_proxy.Timeout = ProxyReportSource.ClientTimeout;
			this.m_bIsDesignMode = isDesignMode;
			this.m_proxy.ReportServiceVersionHeaderValue = this.ClientVersionHeader;
			this.m_sNavigateTargetReportUri = (string)objNavigateTarget;
			if (objEnterpriseLogon != null)
			{
				this.m_sEnterpriseLogonToken = rptSourceFactory.ObjectToString(null, objEnterpriseLogon);
			}
			this.m_sReportSourceFactoryClassName = SharedUtils.GetFullTypeName(rptSourceFactory.GetType());
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002B05 File Offset: 0x00001B05
		public ProxyReportSource(string sWebServicePath, bool isDesignMode, object objNavigateTarget, object objEnterpriseLogon, IReportSourceFactory rptSourceFactory) : this(isDesignMode, objNavigateTarget, objEnterpriseLogon, rptSourceFactory)
		{
			this.m_proxy.Url = sWebServicePath;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002B24 File Offset: 0x00001B24
		public ProxyReportSource(SoapHttpClientProtocol userProxy, bool isDesignMode, object objNavigateTarget, object objEnterpriseLogon, IReportSourceFactory rptSourceFactory) : this(isDesignMode, objNavigateTarget, objEnterpriseLogon, rptSourceFactory)
		{
			if (userProxy is RemoteReportProxy)
			{
				this.m_proxy = (RemoteReportProxy)userProxy;
			}
			else
			{
				ProxyReportSource.CopyPropsIntoOurProxy(this.m_proxy, userProxy);
			}
			if (this.m_proxy.Timeout == -1)
			{
				this.m_proxy.Timeout = ProxyReportSource.ClientTimeout;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002B98 File Offset: 0x00001B98
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002BB5 File Offset: 0x00001BB5
		public string WebServiceUrl
		{
			get
			{
				return this.m_proxy.Url;
			}
			set
			{
				this.m_proxy.Url = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002BC8 File Offset: 0x00001BC8
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002BE0 File Offset: 0x00001BE0
		public string NavigateTargetReportUri
		{
			get
			{
				return this.m_sNavigateTargetReportUri;
			}
			set
			{
				this.m_sNavigateTargetReportUri = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002BEC File Offset: 0x00001BEC
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002C03 File Offset: 0x00001C03
		public static int ClientTimeout
		{
			get
			{
				return ProxyReportSource.sm_ClientTimeout;
			}
			set
			{
				ProxyReportSource.sm_ClientTimeout = value;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002C0C File Offset: 0x00001C0C
		protected virtual void PrepareRequestObj(RequestContext reqObj)
		{
			reqObj.IsForDesignMode = this.m_bIsDesignMode;
			reqObj.ReportState.RecordSelectionFormula = SharedUtils.EncodeWebServiceText(reqObj.ReportState.RecordSelectionFormula);
			reqObj.NavigateTargetReportUri = this.m_sNavigateTargetReportUri;
			reqObj.EnterpriseLogonToken = this.m_sEnterpriseLogonToken;
			reqObj.ReportSourceFactoryClassName = this.m_sReportSourceFactoryClassName;
			reqObj.ReportState.DataSource = this.m_DataSource;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002C7C File Offset: 0x00001C7C
		protected virtual void FinishRequest(ResponseContext response)
		{
			if (response.ReturnedObject is ReportInfo)
			{
				ReportInfo reportInfo = response.ReturnedObject as ReportInfo;
				reportInfo.RecordSelectionFormula = SharedUtils.DecodeWebServiceText(reportInfo.RecordSelectionFormula);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002CC0 File Offset: 0x00001CC0
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002CD8 File Offset: 0x00001CD8
		public override object DataSource
		{
			get
			{
				return this.m_DataSource;
			}
			set
			{
				this.m_DataSource = (DataSet)value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002CE8 File Offset: 0x00001CE8
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002CFF File Offset: 0x00001CFF
		public override string ProjectDirectory
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002D04 File Offset: 0x00001D04
		protected static void CopyPropsIntoOurProxy(RemoteReportProxy proxy, SoapHttpClientProtocol userProxy)
		{
			try
			{
				Type type = userProxy.GetType();
				Type type2;
				for (type2 = type; type2 != typeof(SoapHttpClientProtocol); type2 = type2.BaseType)
				{
					if (type2 == typeof(object))
					{
						break;
					}
				}
				PropertyInfo[] properties = type2.GetProperties();
				object[] array = new object[1];
				object[] array2 = array;
				for (int i = 0; i < properties.Length; i++)
				{
					MethodInfo getMethod = properties[i].GetGetMethod();
					MethodInfo setMethod = properties[i].GetSetMethod();
					if (getMethod != null && setMethod != null)
					{
						object obj = getMethod.Invoke(userProxy, null);
						object objA = getMethod.Invoke(proxy, null);
						if (!object.Equals(objA, obj))
						{
							array2[0] = obj;
							setMethod.Invoke(proxy, array2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (ex == null)
				{
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002E24 File Offset: 0x00001E24
		public override void Dispose()
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002E2C File Offset: 0x00001E2C
		public override Stream GetPage(PageRequestContext pageReqContext)
		{
			this.PrepareRequestObj(pageReqContext);
			ResponseContext page = this.m_proxy.GetPage(pageReqContext);
			this.ThrowExceptionIfError(page);
			this.FinishRequest(page);
			string s = (string)page.ReturnedObject;
			byte[] buffer = Convert.FromBase64String(s);
			return new MemoryStream(buffer);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002E80 File Offset: 0x00001E80
		public override Stream GetTotaller(TotallerRequestContext totallerReqContext)
		{
			this.PrepareRequestObj(totallerReqContext);
			ResponseContext totaller = this.m_proxy.GetTotaller(totallerReqContext);
			this.ThrowExceptionIfError(totaller);
			this.FinishRequest(totaller);
			string s = (string)totaller.ReturnedObject;
			byte[] buffer = Convert.FromBase64String(s);
			return new MemoryStream(buffer);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002ED4 File Offset: 0x00001ED4
		public override int GetLastPageNumber(ReportPageRequestContext reqContext)
		{
			this.PrepareRequestObj(reqContext);
			ResponseContext lastPageNumber = this.m_proxy.GetLastPageNumber(reqContext);
			this.ThrowExceptionIfError(lastPageNumber);
			this.FinishRequest(lastPageNumber);
			return (int)lastPageNumber.ReturnedObject;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002F1C File Offset: 0x00001F1C
		public override int FindText(FindTextRequestContext reqContext)
		{
			this.PrepareRequestObj(reqContext);
			ResponseContext responseContext = this.m_proxy.FindText(reqContext);
			this.ThrowExceptionIfError(responseContext);
			this.FinishRequest(responseContext);
			return (int)responseContext.ReturnedObject;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002F64 File Offset: 0x00001F64
		public override int FindGroup(FindGroupContext reqContext)
		{
			this.PrepareRequestObj(reqContext);
			ResponseContext responseContext = this.m_proxy.FindGroup(reqContext);
			this.ThrowExceptionIfError(responseContext);
			this.FinishRequest(responseContext);
			return (int)responseContext.ReturnedObject;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002FAC File Offset: 0x00001FAC
		public override TotallerNodeID DrillGraph(DrillDownRequestContext reqContext)
		{
			this.PrepareRequestObj(reqContext);
			ResponseContext responseContext = this.m_proxy.DrillGraph(reqContext);
			this.ThrowExceptionIfError(responseContext);
			this.FinishRequest(responseContext);
			return (TotallerNodeID)responseContext.ReturnedObject;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002FF4 File Offset: 0x00001FF4
		public override void Refresh(RequestContext reqContext)
		{
			this.PrepareRequestObj(reqContext);
			ResponseContext response = this.m_proxy.Refresh(reqContext);
			this.ThrowExceptionIfError(response);
			this.FinishRequest(response);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003028 File Offset: 0x00002028
		public override Stream ExportToStream(ExportRequestContext reqContext)
		{
			this.PrepareRequestObj(reqContext);
			ResponseContext responseContext = this.m_proxy.Export(reqContext);
			this.ThrowExceptionIfError(responseContext);
			this.FinishRequest(responseContext);
			string s = (string)responseContext.ReturnedObject;
			byte[] buffer = Convert.FromBase64String(s);
			return new MemoryStream(buffer);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000307C File Offset: 0x0000207C
		public override ReportInfo GetReportInfo(RequestContext reqContext)
		{
			this.PrepareRequestObj(reqContext);
			ResponseContext reportInfo = this.m_proxy.GetReportInfo(reqContext);
			reqContext.IsForDesignMode = this.m_bIsDesignMode;
			this.ThrowExceptionIfError(reportInfo);
			this.FinishRequest(reportInfo);
			return (ReportInfo)reportInfo.ReturnedObject;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000030D0 File Offset: 0x000020D0
		public override DataSet GetGroupLevelData(GroupLevelDataRequest req)
		{
			this.PrepareRequestObj(req);
			ResponseContext groupLevelData = this.m_proxy.GetGroupLevelData(req);
			this.ThrowExceptionIfError(groupLevelData);
			this.FinishRequest(groupLevelData);
			return groupLevelData.ReturnedObject as DataSet;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003114 File Offset: 0x00002114
		public override Stream GetReportParts(ReportPartRequestContext context)
		{
			this.PrepareRequestObj(context);
			ResponseContext reportParts = this.m_proxy.GetReportParts(context);
			this.ThrowExceptionIfError(reportParts);
			string s = (string)reportParts.ReturnedObject;
			byte[] buffer = Convert.FromBase64String(s);
			return new MemoryStream(buffer);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003160 File Offset: 0x00002160
		public override TotallerNodeID DrillPartGraph(DrillReportPartRequestContext reqContext)
		{
			this.PrepareRequestObj(reqContext);
			ResponseContext responseContext = this.m_proxy.DrillPartGraph(reqContext);
			this.ThrowExceptionIfError(responseContext);
			return (TotallerNodeID)responseContext.ReturnedObject;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000031A0 File Offset: 0x000021A0
		public override ReportPartIDs GetInitialReportParts(RequestContext request)
		{
			this.PrepareRequestObj(request);
			ResponseContext initialReportParts = this.m_proxy.GetInitialReportParts(request);
			this.ThrowExceptionIfError(initialReportParts);
			ReportPartIDsHolder reportPartIDsHolder = (ReportPartIDsHolder)initialReportParts.ReturnedObject;
			return reportPartIDsHolder.ReportPartIDs;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000031E8 File Offset: 0x000021E8
		public override ReportPartNavigationResult NavigateToReportPart(ReportPartNavigationRequest request)
		{
			this.PrepareRequestObj(request);
			ResponseContext responseContext = this.m_proxy.NavigateToReportPart(request);
			this.ThrowExceptionIfError(responseContext);
			return (ReportPartNavigationResult)responseContext.ReturnedObject;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003228 File Offset: 0x00002228
		public override void SaveToViewState(Hashtable viewStateTable)
		{
			base.SaveToViewState(viewStateTable);
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_DESIGNMODE] = this.m_bIsDesignMode;
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_NAVTARGETREPORTURI] = this.m_sNavigateTargetReportUri;
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYURI] = this.m_proxy.Url;
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYTIMEOUT] = this.m_proxy.Timeout;
			NetworkCredential networkCredential = this.m_proxy.Credentials as NetworkCredential;
			if (networkCredential != null)
			{
				viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYDOMAIN] = networkCredential.Domain;
				viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYUSER] = networkCredential.UserName;
				viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYPASSWORD] = EncryptionManager2.EncryptDataToBase64String(networkCredential.Password);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000032F0 File Offset: 0x000022F0
		public static IReportSource CreateFromViewState(object objEnterpriseLogon, IReportSourceFactory rptSourceFactory, Hashtable viewStateTable)
		{
			bool isDesignMode = (bool)viewStateTable[ReportSourceBase.VIEWSTATEKEY_DESIGNMODE];
			string objNavigateTarget = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_NAVTARGETREPORTURI];
			string sWebServicePath = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYURI];
			int timeout = (int)viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYTIMEOUT];
			string text = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYDOMAIN];
			string text2 = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYUSER];
			string text3 = EncryptionManager2.DecryptDataFromBase64String((string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_SOAPPROXYPASSWORD]);
			ProxyReportSource proxyReportSource = new ProxyReportSource(sWebServicePath, isDesignMode, objNavigateTarget, objEnterpriseLogon, rptSourceFactory);
			proxyReportSource.m_proxy.Timeout = timeout;
			if (!SharedUtils.StringIsEmpty(text) || !SharedUtils.StringIsEmpty(text2) || !SharedUtils.StringIsEmpty(text3))
			{
				NetworkCredential networkCredential = new NetworkCredential();
				networkCredential.Domain = text;
				networkCredential.UserName = text2;
				networkCredential.Password = text3;
				proxyReportSource.m_proxy.Credentials = networkCredential;
			}
			return proxyReportSource;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000033F8 File Offset: 0x000023F8
		public override string GetReportUri()
		{
			return this.m_sNavigateTargetReportUri;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003410 File Offset: 0x00002410
		[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.NoFlags)]
		protected void ThrowExceptionIfError(ResponseContext response)
		{
			if (response.ErrorInfo == null)
			{
				return;
			}
			if (response.ExceptionTypeName != null)
			{
				string text = response.ExceptionTypeName;
				text += ",CrystalDecisions.Shared, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304";
				Type type = Type.GetType(text);
				if (type != null)
				{
					object obj = Activator.CreateInstance(type, new object[]
					{
						response.ErrorInfo.ErrorMsg,
						EngineExceptionErrorID.LoadingReportFailed
					});
					throw (Exception)obj;
				}
				type = Type.GetType(response.ExceptionTypeName);
				if (type != null)
				{
					object obj = Activator.CreateInstance(type, new object[]
					{
						response.ErrorInfo.ErrorMsg
					});
					throw (Exception)obj;
				}
			}
			throw new CrystalReportsException(response.ErrorInfo.ErrorMsg);
		}

		// Token: 0x04000005 RID: 5
		protected static int sm_ClientTimeout = 90000;

		// Token: 0x04000006 RID: 6
		protected RemoteReportProxy m_proxy = new RemoteReportProxy();

		// Token: 0x04000007 RID: 7
		protected bool m_bIsDesignMode = false;

		// Token: 0x04000008 RID: 8
		protected string m_sNavigateTargetReportUri = string.Empty;

		// Token: 0x04000009 RID: 9
		protected string m_sEnterpriseLogonToken = null;

		// Token: 0x0400000A RID: 10
		protected string m_sReportSourceFactoryClassName = null;

		// Token: 0x0400000B RID: 11
		protected DataSet m_DataSource = null;
	}
}
