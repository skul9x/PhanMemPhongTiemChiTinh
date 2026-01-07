using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.DataSetConversion;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.ReportAppServer.XmlSerialize;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200007E RID: 126
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public abstract class EromReportSourceBase : ReportSourceBase
	{
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060004F1 RID: 1265
		public abstract ISCRReportSource ReportSourceInterface { get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060004F2 RID: 1266
		protected abstract string ReportPath { get; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060004F3 RID: 1267
		protected abstract string ReportTitle { get; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x000191A8 File Offset: 0x000181A8
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x000191C0 File Offset: 0x000181C0
		protected string Uri
		{
			get
			{
				return this.m_sUri;
			}
			set
			{
				this.m_sUri = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x000191CC File Offset: 0x000181CC
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x000191DF File Offset: 0x000181DF
		protected virtual bool ReleaseISCRReportSource
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000191E4 File Offset: 0x000181E4
		protected void ApplyLogon(TableLogOnInfos logons)
		{
			if (logons != null)
			{
				ISCRReportSource iscrreportSource = this.ReportSourceInterface;
				ISCRAdvancedReportSource iscradvancedReportSource = null;
				ReportClientDocument reportClientDocument = null;
				try
				{
					this.m_unmanagedCodePerm.Assert();
					iscradvancedReportSource = (iscrreportSource as ISCRAdvancedReportSource);
					if (iscradvancedReportSource != null)
					{
						try
						{
							reportClientDocument = (ReportClientDocument)iscradvancedReportSource.GetDocument();
						}
						catch (NotImplementedException)
						{
							return;
						}
						if (reportClientDocument != null)
						{
							foreach (object obj in logons)
							{
								TableLogOnInfo tableLogOnInfo = (TableLogOnInfo)obj;
								if (tableLogOnInfo.ReportName == null || tableLogOnInfo.ReportName.Length == 0)
								{
									ISCRTable iscrtable = reportClientDocument.DataDefController.Database.Tables.FindTableByAlias(tableLogOnInfo.TableName);
									if (iscrtable != null)
									{
										TableLogOnInfo tableLogOnInfo2 = ReportSourceConverter.EromLogOnToDotNetDatabaseLogOn(iscrtable.ConnectionInfo);
										if (string.Compare(tableLogOnInfo.ConnectionInfo.ServerName, tableLogOnInfo2.ConnectionInfo.ServerName, true) != 0 || string.Compare(tableLogOnInfo.ConnectionInfo.DatabaseName, tableLogOnInfo2.ConnectionInfo.DatabaseName, true) != 0)
										{
											reportClientDocument.DatabaseController.SetTableLocationByServerDatabaseName(tableLogOnInfo.TableName, tableLogOnInfo.ConnectionInfo.ServerName, tableLogOnInfo.ConnectionInfo.DatabaseName, tableLogOnInfo.ConnectionInfo.UserID, tableLogOnInfo.ConnectionInfo.Password);
										}
									}
								}
								else
								{
									ISCRSubreport iscrsubreport = null;
									try
									{
										iscrsubreport = reportClientDocument.get_Subreport(tableLogOnInfo.ReportName);
										ISCRTable iscrtable = iscrsubreport.DataDefController.Database.Tables.FindTableByAlias(tableLogOnInfo.TableName);
										if (iscrtable != null)
										{
											TableLogOnInfo tableLogOnInfo2 = ReportSourceConverter.EromLogOnToDotNetDatabaseLogOn(iscrtable.ConnectionInfo);
											if (string.Compare(tableLogOnInfo.ConnectionInfo.ServerName, tableLogOnInfo2.ConnectionInfo.ServerName, true) != 0 || string.Compare(tableLogOnInfo.ConnectionInfo.DatabaseName, tableLogOnInfo2.ConnectionInfo.DatabaseName, true) != 0)
											{
												iscrsubreport.DatabaseController.SetTableLocationByServerDatabaseName(tableLogOnInfo.TableName, tableLogOnInfo.ConnectionInfo.ServerName, tableLogOnInfo.ConnectionInfo.DatabaseName, tableLogOnInfo.ConnectionInfo.UserID, tableLogOnInfo.ConnectionInfo.Password);
											}
										}
									}
									finally
									{
										SharedUtils.ReleaseComObject(iscrsubreport);
										iscrsubreport = null;
									}
								}
							}
						}
					}
				}
				finally
				{
					try
					{
						CodeAccessPermission.RevertAssert();
					}
					catch
					{
					}
					if (this.ReleaseISCRReportSource)
					{
						SharedUtils.ReleaseComObject(reportClientDocument);
						reportClientDocument = null;
						SharedUtils.ReleaseComObject(iscrreportSource);
						iscrreportSource = null;
						SharedUtils.ReleaseComObject(iscradvancedReportSource);
						iscradvancedReportSource = null;
					}
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001954C File Offset: 0x0001854C
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x00019564 File Offset: 0x00018564
		protected bool CloseOnDispose
		{
			get
			{
				return this.m_bCloseOnDispose;
			}
			set
			{
				this.m_bCloseOnDispose = value;
			}
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00019570 File Offset: 0x00018570
		public override string GetReportUri()
		{
			string result;
			if (this.m_sUri != null)
			{
				result = this.m_sUri;
			}
			else
			{
				string text = this.ReportPath;
				if (SharedUtils.IsEnterpriseUri(text))
				{
					text = SharedUtils.StripOffQueryString(text);
				}
				result = text;
			}
			return result;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000195B8 File Offset: 0x000185B8
		protected void SetDummyDataMode(bool bDummyDataMode)
		{
			ISCRReportSource iscrreportSource = this.ReportSourceInterface;
			ISCRAdvancedReportSource iscradvancedReportSource = iscrreportSource as ISCRAdvancedReportSource;
			try
			{
				if (iscradvancedReportSource != null && bDummyDataMode)
				{
					iscradvancedReportSource.SetProperty("dummydata", bDummyDataMode);
				}
			}
			finally
			{
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
					SharedUtils.ReleaseComObject(iscradvancedReportSource);
					iscradvancedReportSource = null;
				}
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00019634 File Offset: 0x00018634
		public override Stream GetPage(PageRequestContext pageReqContext)
		{
			MemoryStream result = null;
			ISCRReportSource iscrreportSource = null;
			PageRequestContext pageRequestContext = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(pageReqContext.IsForDesignMode);
				pageRequestContext = ReportSourceConverter.DotNetPageRequestToEromPageRequest(pageReqContext);
				this.SetupClientCapability(pageRequestContext);
				iscrreportSource = this.ReportSourceInterface;
				if (pageReqContext != null && pageReqContext.ReportState != null)
				{
					if (pageReqContext.ReportState.DataSource != null)
					{
						this.DataSource = pageReqContext.ReportState.DataSource;
					}
					this.ApplyLogon(pageReqContext.ReportState.LogOnInfo);
				}
				object page = iscrreportSource.GetPage(pageRequestContext);
				byte[] buffer = (byte[])page;
				result = new MemoryStream(buffer);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (pageRequestContext != null)
				{
					SharedUtils.ReleaseComObject(pageRequestContext);
					pageRequestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0001977C File Offset: 0x0001877C
		private void SetupClientCapability(PageRequestContext eromPageRequest)
		{
			if (this.m_ClientVersionHeader == null || (this.m_ClientVersionHeader.OSVersion != null && this.m_ClientVersionHeader.OSVersion.Platform == PlatformID.Win32Windows))
			{
				PropertyBag propertyBag = new PropertyBagClass();
				propertyBag.Add("ImageFormat", 1);
				eromPageRequest.RequestContext.ClientCapability = propertyBag;
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000197E8 File Offset: 0x000187E8
		public override Stream GetTotaller(TotallerRequestContext totallerReqContext)
		{
			MemoryStream result = null;
			ISCRReportSource iscrreportSource = null;
			RequestContext requestContext = null;
			TotallerRequestContext totallerRequestContext = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(totallerReqContext.IsForDesignMode);
				requestContext = ReportSourceConverter.DotNetReportPageRequestToEromRequest(totallerReqContext);
				totallerRequestContext = new TotallerRequestContextClass();
				totallerRequestContext.MaxNodeCounts = totallerReqContext.MaxNodeCounts;
				totallerRequestContext.NumberLevelsPastRoot = (int)totallerReqContext.NumLevelsPastRoot;
				totallerRequestContext.StartingChildNumber = totallerReqContext.StartingChildNumber;
				totallerRequestContext.RootGroupPath = ReportSourceConverter.DotNetGroupPathToEromGroupPath(totallerReqContext.RootGroupPath);
				totallerRequestContext.RequestContext = requestContext;
				iscrreportSource = this.ReportSourceInterface;
				if (totallerReqContext != null && totallerReqContext.ReportState != null)
				{
					if (totallerReqContext.ReportState.DataSource != null)
					{
						this.DataSource = totallerReqContext.ReportState.DataSource;
					}
					this.ApplyLogon(totallerReqContext.ReportState.LogOnInfo);
				}
				object totaller = iscrreportSource.GetTotaller(totallerRequestContext);
				byte[] buffer = (byte[])totaller;
				result = new MemoryStream(buffer);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (totallerRequestContext != null)
				{
					SharedUtils.ReleaseComObject(totallerRequestContext);
					totallerRequestContext = null;
				}
				if (requestContext != null)
				{
					SharedUtils.ReleaseComObject(requestContext);
					requestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00019988 File Offset: 0x00018988
		public override int GetLastPageNumber(ReportPageRequestContext reqContext)
		{
			int result = 0;
			ISCRReportSource iscrreportSource = null;
			RequestContext requestContext = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(reqContext.IsForDesignMode);
				requestContext = ReportSourceConverter.DotNetReportPageRequestToEromRequest(reqContext);
				iscrreportSource = this.ReportSourceInterface;
				if (reqContext != null && reqContext.ReportState != null)
				{
					if (reqContext.ReportState.DataSource != null)
					{
						this.DataSource = reqContext.ReportState.DataSource;
					}
					this.ApplyLogon(reqContext.ReportState.LogOnInfo);
				}
				result = iscrreportSource.GetLastPageNumber(requestContext);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (requestContext != null)
				{
					SharedUtils.ReleaseComObject(requestContext);
					requestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00019AB8 File Offset: 0x00018AB8
		public override int FindText(FindTextRequestContext reqContext)
		{
			int result = 0;
			ISCRReportSource iscrreportSource = null;
			PageRequestContext pageRequestContext = null;
			FindTextRequestContext findTextRequestContext = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(reqContext.IsForDesignMode);
				pageRequestContext = ReportSourceConverter.DotNetPageRequestToEromPageRequest(reqContext);
				findTextRequestContext = new FindTextRequestContextClass();
				findTextRequestContext.PageRequestContext = pageRequestContext;
				findTextRequestContext.Text = reqContext.Text;
				findTextRequestContext.SearchDirection = ReportSourceConverter.DotNetSearchDirToEromSearchDir(reqContext.Direction);
				iscrreportSource = this.ReportSourceInterface;
				if (reqContext != null && reqContext.ReportState != null)
				{
					if (reqContext.ReportState.DataSource != null)
					{
						this.DataSource = reqContext.ReportState.DataSource;
					}
					this.ApplyLogon(reqContext.ReportState.LogOnInfo);
				}
				result = iscrreportSource.FindText(findTextRequestContext);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (findTextRequestContext != null)
				{
					SharedUtils.ReleaseComObject(findTextRequestContext);
					findTextRequestContext = null;
				}
				if (pageRequestContext != null)
				{
					SharedUtils.ReleaseComObject(pageRequestContext);
					pageRequestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00019C2C File Offset: 0x00018C2C
		public override int FindGroup(FindGroupContext reqContext)
		{
			int result = 0;
			ISCRReportSource iscrreportSource = null;
			RequestContext requestContext = null;
			FindGroupRequestContext findGroupRequestContext = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(reqContext.IsForDesignMode);
				requestContext = ReportSourceConverter.DotNetReportPageRequestToEromRequest(reqContext);
				findGroupRequestContext = new FindGroupRequestContextClass();
				findGroupRequestContext.GroupPath = ReportSourceConverter.DotNetGroupPathToEromGroupPath(reqContext.GroupPath);
				findGroupRequestContext.RequestContext = requestContext;
				iscrreportSource = this.ReportSourceInterface;
				if (reqContext != null && reqContext.ReportState != null)
				{
					if (reqContext.ReportState.DataSource != null)
					{
						this.DataSource = reqContext.ReportState.DataSource;
					}
					this.ApplyLogon(reqContext.ReportState.LogOnInfo);
				}
				result = iscrreportSource.FindGroup(findGroupRequestContext);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (findGroupRequestContext != null)
				{
					SharedUtils.ReleaseComObject(findGroupRequestContext);
					findGroupRequestContext = null;
				}
				if (requestContext != null)
				{
					SharedUtils.ReleaseComObject(requestContext);
					requestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00019D94 File Offset: 0x00018D94
		public override TotallerNodeID DrillGraph(DrillDownRequestContext reqContext)
		{
			TotallerNodeID result = null;
			ISCRReportSource iscrreportSource = null;
			PageRequestContext pageRequestContext = null;
			DrillDownRequestContext drillDownRequestContext = null;
			TotallerNodeID totallerNodeID = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(reqContext.IsForDesignMode);
				pageRequestContext = ReportSourceConverter.DotNetPageRequestToEromPageRequest(reqContext);
				drillDownRequestContext = new DrillDownRequestContextClass();
				drillDownRequestContext.PageRequestContext = pageRequestContext;
				drillDownRequestContext.XPosition = reqContext.XOffset;
				drillDownRequestContext.YPosition = reqContext.YOffset;
				iscrreportSource = this.ReportSourceInterface;
				if (reqContext != null && reqContext.ReportState != null)
				{
					if (reqContext.ReportState.DataSource != null)
					{
						this.DataSource = reqContext.ReportState.DataSource;
					}
					this.ApplyLogon(reqContext.ReportState.LogOnInfo);
				}
				totallerNodeID = iscrreportSource.DrillGraph(drillDownRequestContext);
				result = ReportSourceConverter.EromTotallerNodeToDotNetTotallerNode(totallerNodeID);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (totallerNodeID != null)
				{
					SharedUtils.ReleaseComObject(totallerNodeID);
					totallerNodeID = null;
				}
				if (drillDownRequestContext != null)
				{
					SharedUtils.ReleaseComObject(drillDownRequestContext);
					drillDownRequestContext = null;
				}
				if (pageRequestContext != null)
				{
					SharedUtils.ReleaseComObject(pageRequestContext);
					pageRequestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00019F28 File Offset: 0x00018F28
		public override void Refresh(RequestContext reqContext)
		{
			ISCRReportSource iscrreportSource = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				if (reqContext != null)
				{
					this.SetDummyDataMode(reqContext.IsForDesignMode);
				}
				iscrreportSource = this.ReportSourceInterface;
				if (reqContext != null && reqContext.ReportState != null)
				{
					if (reqContext.ReportState.DataSource != null)
					{
						this.DataSource = reqContext.ReportState.DataSource;
					}
					this.ApplyLogon(reqContext.ReportState.LogOnInfo);
				}
				iscrreportSource.Refresh();
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001A030 File Offset: 0x00019030
		public override Stream ExportToStream(ExportRequestContext reqContext)
		{
			Stream result = null;
			ISCRReportSource iscrreportSource = null;
			RequestContext requestContext = null;
			ExportOptions exportOptions = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(reqContext.IsForDesignMode);
				requestContext = ReportSourceConverter.DotNetReportPageRequestToEromRequest(reqContext);
				exportOptions = ReportSourceConverter.DotNetExportOptionsToEromExportOptions(reqContext.ExportInfo);
				iscrreportSource = this.ReportSourceInterface;
				if (reqContext != null)
				{
					if (reqContext.ReportState.DataSource != null)
					{
						this.DataSource = reqContext.ReportState.DataSource;
					}
					this.ApplyLogon(reqContext.ReportState.LogOnInfo);
				}
				object obj = iscrreportSource.Export(exportOptions, requestContext);
				byte[] buffer = (byte[])obj;
				result = new MemoryStream(buffer);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					if (ex is COMException)
					{
						COMException ex2 = (COMException)ex;
						uint errorCode = (uint)ex2.ErrorCode;
						if (errorCode == 2147484340U)
						{
							throw new ExportException(CREngineRes.GetString("IDS_ERROR_INVALID_EXPORT_FORMAT"), EngineExceptionErrorID.ExportFormatFailed);
						}
						if (errorCode == 2147484645U)
						{
							throw new ExportException(CREngineRes.GetString("IDS_ERROR_INVALIDEXPORTOPTIONS"), EngineExceptionErrorID.ExportFormatFailed);
						}
					}
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (requestContext != null)
				{
					SharedUtils.ReleaseComObject(requestContext);
					requestContext = null;
				}
				if (exportOptions != null)
				{
					SharedUtils.ReleaseComObject(exportOptions);
					exportOptions = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001A224 File Offset: 0x00019224
		public override ReportInfo GetReportInfo(RequestContext reqContext)
		{
			ReportInfo reportInfo = null;
			ISCRReportSource iscrreportSource = null;
			RequestContext requestContext = null;
			ReportInfo reportInfo2 = null;
			PromptingRequestInfo promptingRequestInfo = null;
			Fields fields = null;
			ConnectionInfos connectionInfos = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				if (reqContext.PromptingRequestInfo != null && !reqContext.PromptingRequestInfo.All)
				{
					promptingRequestInfo = ReportSourceConverter.DotNetPromptingRequestInfoToEromPromptingRequestInfo(reqContext.PromptingRequestInfo);
					promptingRequestInfo.ReportStateInfo = ReportSourceConverter.DotNetReportStateToEromReportState(reqContext.ReportState);
					iscrreportSource = this.ReportSourceInterface;
					if (reqContext != null && reqContext.ReportState != null)
					{
						if (reqContext.ReportState.DataSource != null)
						{
							this.DataSource = reqContext.ReportState.DataSource;
						}
						this.ApplyLogon(reqContext.ReportState.LogOnInfo);
					}
					reportInfo = new ReportInfo();
					if ((PromptingRequestInfo.EnumFetchFlags)0 != (reqContext.PromptingRequestInfo.FetchFlags & PromptingRequestInfo.EnumFetchFlags.DatabaseLogons))
					{
						connectionInfos = iscrreportSource.GetPromptDatabaseLogOnInfos(promptingRequestInfo);
						reportInfo.LogOnInfo = ReportSourceConverter.EromLogOnsToDotNetDatabaseLogOns(connectionInfos);
					}
					if ((PromptingRequestInfo.EnumFetchFlags)0 != (reqContext.PromptingRequestInfo.FetchFlags & PromptingRequestInfo.EnumFetchFlags.ParameterFields))
					{
						fields = iscrreportSource.GetPromptParameterFields(promptingRequestInfo);
						reportInfo.ParameterFieldInfo = ReportSourceConverter.EromParameterFieldsToDotNetParameterFields(fields);
					}
				}
				else
				{
					requestContext = new RequestContextClass();
					ReportSourceConverter.DotNetRequestToEromRequest(reqContext, requestContext);
					iscrreportSource = this.ReportSourceInterface;
					if (reqContext != null && reqContext.ReportState != null)
					{
						if (reqContext.ReportState.DataSource != null)
						{
							this.DataSource = reqContext.ReportState.DataSource;
						}
						this.ApplyLogon(reqContext.ReportState.LogOnInfo);
					}
					reportInfo2 = iscrreportSource.GetReportInfo(requestContext);
					reportInfo = new ReportInfo();
					reportInfo.LogOnInfo = ReportSourceConverter.EromLogOnsToDotNetDatabaseLogOns(reportInfo2.ReportStateInfo.DatabaseLogOnInfos);
					reportInfo.PageContentSize = new TwipSize(reportInfo2.PageWidth, reportInfo2.PageHeight);
					reportInfo.ParameterFieldInfo = ReportSourceConverter.EromParameterFieldsToDotNetParameterFields(reportInfo2.ReportStateInfo.ParameterFields);
					reportInfo.RecordSelectionFormula = reportInfo2.ReportStateInfo.SelectionFormula;
					reportInfo.ViewTimeSelectionFormula = reportInfo2.ReportStateInfo.ViewTimeSelectionFormula;
					reportInfo.ReportFileName = this.ReportPath;
					reportInfo.ReportTitle = this.ReportTitle;
				}
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				SharedUtils.ReleaseComObject(reportInfo2);
				reportInfo2 = null;
				SharedUtils.ReleaseComObject(requestContext);
				requestContext = null;
				SharedUtils.ReleaseComObject(promptingRequestInfo);
				promptingRequestInfo = null;
				SharedUtils.ReleaseComObject(connectionInfos);
				connectionInfos = null;
				SharedUtils.ReleaseComObject(fields);
				fields = null;
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return reportInfo;
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001A538 File Offset: 0x00019538
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001A550 File Offset: 0x00019550
		public override object DataSource
		{
			get
			{
				return this.m_DataSource;
			}
			set
			{
				if (this.m_DataSource == null || !this.m_DataSource.Equals(value))
				{
					this.m_DataSource = value;
					try
					{
						this.m_unmanagedCodePerm.Assert();
						ISCRReportSource reportSourceInterface = this.ReportSourceInterface;
						ISCRAdvancedReportSource iscradvancedReportSource = reportSourceInterface as ISCRAdvancedReportSource;
						DataSetConverter.CrdbAdoPlusDelegate crdbAdoPlusDelegate = null;
						ISCRAdoNetDataSet iscradoNetDataSet = DataSetConverter.Wrap(this.m_DataSource, ref crdbAdoPlusDelegate);
						ISCDReportClientDocument iscdreportClientDocument = iscradvancedReportSource.GetDocument() as ISCDReportClientDocument;
						if (iscdreportClientDocument != null)
						{
							iscdreportClientDocument.DatabaseController.SetDataSource(iscradoNetDataSet, null, null);
						}
					}
					catch
					{
					}
					finally
					{
						try
						{
							CodeAccessPermission.RevertAssert();
						}
						catch
						{
						}
					}
					GC.KeepAlive(this.m_DataSource);
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0001A634 File Offset: 0x00019634
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0001A64B File Offset: 0x0001964B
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

		// Token: 0x0600050B RID: 1291 RVA: 0x0001A650 File Offset: 0x00019650
		public override DataSet GetGroupLevelData(GroupLevelDataRequest request)
		{
			DataSet result = null;
			try
			{
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001A69C File Offset: 0x0001969C
		public override Stream GetReportParts(ReportPartRequestContext request)
		{
			MemoryStream result = null;
			ISCRReportSource iscrreportSource = null;
			ReportPartRequestContext reportPartRequestContext = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(request.IsForDesignMode);
				reportPartRequestContext = ReportSourceConverter.DotNetReportPartRequestToEromReportPartRequest(request);
				iscrreportSource = this.ReportSourceInterface;
				if (request != null && request.ReportState != null)
				{
					if (request.ReportState.DataSource != null)
					{
						this.DataSource = request.ReportState.DataSource;
					}
					this.ApplyLogon(request.ReportState.LogOnInfo);
				}
				object reportParts = iscrreportSource.GetReportParts(reportPartRequestContext);
				byte[] buffer = (byte[])reportParts;
				result = new MemoryStream(buffer);
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -2147482903)
				{
					throw new NoReportPartsException(CREngineRes.GetString("IDS_ERROR_INVALID_REPORT_PART"), ex);
				}
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (reportPartRequestContext != null)
				{
					SharedUtils.ReleaseComObject(reportPartRequestContext);
					reportPartRequestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001A7F8 File Offset: 0x000197F8
		public override TotallerNodeID DrillPartGraph(DrillReportPartRequestContext reqContext)
		{
			TotallerNodeID result = null;
			ISCRReportSource iscrreportSource = null;
			DrillReportPartRequestContext drillReportPartRequestContext = null;
			TotallerNodeID totallerNodeID = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(reqContext.IsForDesignMode);
				drillReportPartRequestContext = ReportSourceConverter.DotNetDrillReportPartRequestToEromDrillReportPartRequest(reqContext);
				iscrreportSource = this.ReportSourceInterface;
				if (reqContext != null && reqContext.ReportState != null)
				{
					if (reqContext.ReportState.DataSource != null)
					{
						this.DataSource = reqContext.ReportState.DataSource;
					}
					this.ApplyLogon(reqContext.ReportState.LogOnInfo);
				}
				totallerNodeID = iscrreportSource.DrillReportPart(drillReportPartRequestContext);
				result = ReportSourceConverter.EromTotallerNodeToDotNetTotallerNode(totallerNodeID);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (totallerNodeID != null)
				{
					SharedUtils.ReleaseComObject(totallerNodeID);
					totallerNodeID = null;
				}
				if (drillReportPartRequestContext != null)
				{
					SharedUtils.ReleaseComObject(drillReportPartRequestContext);
					drillReportPartRequestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001A948 File Offset: 0x00019948
		public override ReportPartIDs GetInitialReportParts(RequestContext request)
		{
			ReportPartIDs result = null;
			ISCRReportSource iscrreportSource = null;
			ReportPartIDs reportPartIDs = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(request.IsForDesignMode);
				ReportPartRequestContext reportPartRequestContext = new ReportPartRequestContextClass();
				reportPartRequestContext.ReportStateInfo = ReportSourceConverter.DotNetReportStateToEromReportState(request.ReportState);
				iscrreportSource = this.ReportSourceInterface;
				if (request != null && request.ReportState != null)
				{
					if (request.ReportState.DataSource != null)
					{
						this.DataSource = request.ReportState.DataSource;
					}
					this.ApplyLogon(request.ReportState.LogOnInfo);
				}
				reportPartIDs = iscrreportSource.GetInitialReportPartEx(reportPartRequestContext);
				result = ReportSourceConverter.EromReportPartIDsToDotNetReportPartIDs(reportPartIDs);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (reportPartIDs != null)
				{
					SharedUtils.ReleaseComObject(reportPartIDs);
					reportPartIDs = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001AA90 File Offset: 0x00019A90
		public override ReportPartNavigationResult NavigateToReportPart(ReportPartNavigationRequest request)
		{
			ReportPartNavigationResult result = null;
			ISCRReportSource iscrreportSource = null;
			ReportPartNavigationRequestContext reportPartNavigationRequestContext = null;
			ReportPartNavigationResult reportPartNavigationResult = null;
			try
			{
				this.m_unmanagedCodePerm.Assert();
				this.SetDummyDataMode(request.IsForDesignMode);
				iscrreportSource = this.ReportSourceInterface;
				if (request != null && request.ReportState != null)
				{
					if (request.ReportState.DataSource != null)
					{
						this.DataSource = request.ReportState.DataSource;
					}
					this.ApplyLogon(request.ReportState.LogOnInfo);
				}
				reportPartNavigationRequestContext = ReportSourceConverter.DotNetRptPartNavRequestToEromRptPartNavRequest(request);
				reportPartNavigationResult = iscrreportSource.NavigateToReportPart(reportPartNavigationRequestContext);
				result = ReportSourceConverter.EromRptPartNavResultToDotNetRptPartNavResult(reportPartNavigationResult);
			}
			catch (Exception ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			catch
			{
				throw;
			}
			finally
			{
				try
				{
					CodeAccessPermission.RevertAssert();
				}
				catch
				{
				}
				if (reportPartNavigationResult != null)
				{
					SharedUtils.ReleaseComObject(reportPartNavigationResult);
					reportPartNavigationResult = null;
				}
				if (reportPartNavigationRequestContext != null)
				{
					SharedUtils.ReleaseComObject(reportPartNavigationRequestContext);
					reportPartNavigationRequestContext = null;
				}
				if (this.ReleaseISCRReportSource)
				{
					SharedUtils.ReleaseComObject(iscrreportSource);
					iscrreportSource = null;
				}
			}
			return result;
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001ABE0 File Offset: 0x00019BE0
		protected void saveToViewStateInternal(Hashtable viewStateTable, string sKey, ISPersistXml serializable)
		{
			ISAXmlSerializer isaxmlSerializer = null;
			try
			{
				isaxmlSerializer = new XmlSerializerClass();
				if (serializable != null)
				{
					string value = isaxmlSerializer.SaveObjectToString(serializable);
					viewStateTable[sKey] = value;
				}
			}
			catch
			{
			}
			finally
			{
				if (isaxmlSerializer != null)
				{
					Marshal.ReleaseComObject(isaxmlSerializer);
					isaxmlSerializer = null;
				}
			}
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001AC50 File Offset: 0x00019C50
		protected static ISPersistXml getSerializable(Hashtable viewStateTable, string sKey)
		{
			ISPersistXml ispersistXml = null;
			string text = (string)viewStateTable[sKey];
			ISPersistXml result;
			if (text == null || text.Length == 0)
			{
				result = ispersistXml;
			}
			else
			{
				ISAXmlSerializer isaxmlSerializer = null;
				try
				{
					isaxmlSerializer = new XmlSerializerClass();
					if (isaxmlSerializer != null)
					{
						ispersistXml = isaxmlSerializer.CreateObjectFromString(text);
					}
				}
				catch
				{
				}
				finally
				{
					if (isaxmlSerializer != null)
					{
						Marshal.ReleaseComObject(isaxmlSerializer);
						isaxmlSerializer = null;
					}
				}
				result = ispersistXml;
			}
			return result;
		}

		// Token: 0x04000400 RID: 1024
		private string m_sUri = null;

		// Token: 0x04000401 RID: 1025
		protected bool m_bCloseOnDispose = false;

		// Token: 0x04000402 RID: 1026
		private object m_DataSource = null;

		// Token: 0x04000403 RID: 1027
		private PermissionSet m_unmanagedCodePerm = new PermissionSet(PermissionState.Unrestricted);
	}
}
