using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000009 RID: 9
	public class ReportSourceFactory : ReportSourceFactoryBase
	{
		// Token: 0x06000059 RID: 89 RVA: 0x000036D0 File Offset: 0x000026D0
		[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.NoFlags)]
		public override IReportSource CreateReportSource(object objToBind, object objEnterpriseLogon, bool isDesignMode, bool needHTTPCache)
		{
			if (objToBind == null)
			{
				throw new CrystalReportsException(ReportSourceSys.GetString("IDS_EXCEPTION_INVALID_REPORTSOURCE"));
			}
			try
			{
				Type type = Type.GetType(ReportSourceFactory.ReportSourceTypeNames[0], true);
				if (type.IsInstanceOfType(objToBind))
				{
					object value = type.GetProperty("ReportDocument").GetValue(objToBind, null);
					string text = value.GetType().GetProperty("FileName").GetValue(value, null) as string;
					if (text == null || text.Length <= 0)
					{
						return null;
					}
					objToBind = value;
				}
				if (objToBind is IReportSource)
				{
					return (IReportSource)objToBind;
				}
				if (objToBind is ICachedReport)
				{
					ICachedReport cachedReport = (ICachedReport)objToBind;
					IReportSource reportSource;
					if (cachedReport.IsCacheable && !isDesignMode)
					{
						reportSource = new CachedObjectReportSource(cachedReport, isDesignMode);
					}
					else
					{
						reportSource = new NonHTTPCachedReportSource(cachedReport.CreateReport(), isDesignMode);
					}
					return reportSource;
				}
				if (objToBind is ReportDocument)
				{
					return new NonHTTPCachedReportSource((ReportDocument)objToBind, isDesignMode);
				}
				if (objToBind is SoapHttpClientProtocol)
				{
					SoapHttpClientProtocol userProxy = (SoapHttpClientProtocol)objToBind;
					return new ProxyReportSource(userProxy, isDesignMode, null, objEnterpriseLogon, this);
				}
				if (objToBind is IReportComponent)
				{
					IReportComponent reportComponent = (IReportComponent)objToBind;
					IReportSource reportSource = new RemoteReportSource(reportComponent, isDesignMode);
					reportComponent.ReportSource = reportSource;
					return reportSource;
				}
				if (objToBind is string)
				{
					string text2 = (string)objToBind;
					text2 = text2.ToLower(CultureInfo.InvariantCulture);
					IReportSource reportSource = EromReportSource.CreateEromReportSource(text2, objEnterpriseLogon, null, false, isDesignMode);
					if (reportSource != null)
					{
						return reportSource;
					}
					if (text2.EndsWith(ReportSourceFactory.EXTENSION_ASMX))
					{
						return new ProxyReportSource((string)objToBind, isDesignMode, null, objEnterpriseLogon, this);
					}
					if (text2.EndsWith(ReportSourceFactory.EXTENSION_RPT))
					{
						if (needHTTPCache && !isDesignMode)
						{
							return new CachedFilenameReportSource((string)objToBind, isDesignMode);
						}
						return new NonHTTPCachedReportSource((string)objToBind, isDesignMode);
					}
				}
				else
				{
					if (objToBind is ReportClientDocument)
					{
						ReportClientDocument rptClientDoc = (ReportClientDocument)objToBind;
						return new EromReportSource(rptClientDoc, objEnterpriseLogon, isDesignMode);
					}
					if (objToBind is ISCRReportSource)
					{
						ISCRReportSource comReportSource = (ISCRReportSource)objToBind;
						return new ComReportSource(comReportSource, objEnterpriseLogon);
					}
					Type type2 = Type.GetType("CrystalDecisions.Enterprise.InfoObject," + EnterpriseClient.ASSEMBLYNAME_INFOSTORE);
					if (type2 != null && type2.IsInstanceOfType(objToBind))
					{
						return EromReportSource.CreateEromReportSource(objToBind, objEnterpriseLogon, null, false, isDesignMode);
					}
				}
			}
			catch
			{
				throw;
			}
			throw new CrystalReportsException(ReportSourceSys.GetString("IDS_EXCEPTION_INVALID_REPORTSOURCE"));
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003A14 File Offset: 0x00002A14
		public IReportSource CreateComReportSourceForReportPartsNavigation(ISCRReportSource comRptSrc, string sNavigateTargetToBind)
		{
			try
			{
				if (comRptSrc != null)
				{
					return new ComReportSource(comRptSrc.NewReportSource(sNavigateTargetToBind), null);
				}
			}
			catch
			{
				throw;
			}
			throw new CrystalReportsException(ReportSourceSys.GetString("IDS_EXCEPTION_INVALID_REPORTSOURCE"));
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003A68 File Offset: 0x00002A68
		[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.NoFlags)]
		public override IReportSource CreateReportSourceForNavigateTarget(object objToBind, object objEnterpriseLogon, bool isDesignMode, bool needHTTPCache, object objNavigateTargetToBind)
		{
			if (objToBind == null)
			{
				throw new CrystalReportsException(ReportSourceSys.GetString("IDS_EXCEPTION_INVALID_REPORTSOURCE"));
			}
			if (objNavigateTargetToBind != null)
			{
				try
				{
					Type type = Type.GetType(ReportSourceFactory.ReportSourceTypeNames[0], true);
					if (type.IsInstanceOfType(objToBind))
					{
						object value = type.GetProperty("CachedReport").GetValue(objToBind, null);
						objToBind = value;
					}
					if (objToBind is IReportSource)
					{
						if (objToBind is EromReportSource)
						{
							return EromReportSource.CreateEromReportSource(objNavigateTargetToBind, objEnterpriseLogon, null, true, isDesignMode);
						}
						if (objToBind is ComReportSource)
						{
							return this.CreateComReportSourceForReportPartsNavigation(((ComReportSource)objToBind).ReportSourceInterface, (string)objNavigateTargetToBind);
						}
						if (objToBind is NonHTTPCachedReportSource)
						{
							if (SharedUtils.IsEnterpriseUri((string)objNavigateTargetToBind))
							{
								ReportDocument reportDocument = ((NonHTTPCachedReportSource)objToBind).ReportDocument;
								if (reportDocument != null)
								{
									return this.CreateComReportSourceForReportPartsNavigation(reportDocument.ReportSource, (string)objNavigateTargetToBind);
								}
							}
						}
						else
						{
							if (objToBind is RemoteReportSource)
							{
								return null;
							}
							if (objToBind is ProxyReportSource)
							{
								ProxyReportSource proxyReportSource = (ProxyReportSource)objToBind;
								proxyReportSource.NavigateTargetReportUri = (string)objNavigateTargetToBind;
								return proxyReportSource;
							}
						}
						return this.CreateReportSource(objNavigateTargetToBind, objEnterpriseLogon, isDesignMode, needHTTPCache);
					}
					else if (objToBind is ReportDocument)
					{
						if (SharedUtils.IsEnterpriseUri((string)objNavigateTargetToBind))
						{
							return this.CreateComReportSourceForReportPartsNavigation(((ReportDocument)objToBind).ReportSource, (string)objNavigateTargetToBind);
						}
						return this.CreateReportSource(objNavigateTargetToBind, objEnterpriseLogon, isDesignMode, needHTTPCache);
					}
					else
					{
						if (objToBind is ICachedReport)
						{
							return this.CreateReportSource(objNavigateTargetToBind, objEnterpriseLogon, isDesignMode, needHTTPCache);
						}
						if (objToBind is SoapHttpClientProtocol)
						{
							SoapHttpClientProtocol userProxy = (SoapHttpClientProtocol)objToBind;
							return new ProxyReportSource(userProxy, isDesignMode, objNavigateTargetToBind, objEnterpriseLogon, this);
						}
						if (objToBind is IReportComponent)
						{
							return null;
						}
						if (objToBind is string)
						{
							string text = (string)objToBind;
							text = text.ToLower(CultureInfo.InvariantCulture);
							IReportSource reportSource = EromReportSource.CreateEromReportSource(text, objEnterpriseLogon, null, false, isDesignMode);
							if (reportSource != null)
							{
								return reportSource;
							}
							if (text.EndsWith(ReportSourceFactory.EXTENSION_ASMX))
							{
								return new ProxyReportSource((string)objToBind, isDesignMode, objNavigateTargetToBind, objEnterpriseLogon, this);
							}
							if (text.EndsWith(ReportSourceFactory.EXTENSION_RPT))
							{
								return this.CreateReportSource(objNavigateTargetToBind, objEnterpriseLogon, isDesignMode, needHTTPCache);
							}
						}
						else if (objToBind is ReportClientDocument)
						{
							if (SharedUtils.IsEnterpriseUri((string)objNavigateTargetToBind))
							{
								return this.CreateComReportSourceForReportPartsNavigation(((ReportClientDocument)objToBind).ReportSource, (string)objNavigateTargetToBind);
							}
							return EromReportSource.CreateEromReportSource(objNavigateTargetToBind, objEnterpriseLogon, null, true, isDesignMode);
						}
						else if (objToBind is ISCRReportSource)
						{
							if (SharedUtils.IsEnterpriseUri((string)objNavigateTargetToBind))
							{
								return this.CreateComReportSourceForReportPartsNavigation((ISCRReportSource)objToBind, (string)objNavigateTargetToBind);
							}
							IReportSource reportSource = EromReportSource.CreateEromReportSource(objNavigateTargetToBind, objEnterpriseLogon, null, true, isDesignMode);
						}
						else
						{
							Type type2 = Type.GetType("CrystalDecisions.Enterprise.InfoObject," + EnterpriseClient.ASSEMBLYNAME_INFOSTORE);
							if (type2 != null && type2.IsInstanceOfType(objToBind))
							{
								return this.CreateReportSource(objNavigateTargetToBind, objEnterpriseLogon, isDesignMode, needHTTPCache);
							}
						}
					}
				}
				catch
				{
					throw;
				}
				throw new CrystalReportsException(ReportSourceSys.GetString("IDS_EXCEPTION_INVALID_REPORTSOURCE"));
			}
			return null;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003EB0 File Offset: 0x00002EB0
		public override IReportSource CreateReportSourceFromViewState(object objEnterpriseLogon, Hashtable viewStateTable)
		{
			IReportSource reportSource = null;
			string text = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_RPTSOURCE];
			IReportSource result;
			if (text == null)
			{
				result = null;
			}
			else
			{
				if (text.Equals(typeof(EromReportSource).FullName))
				{
					reportSource = EromReportSource.CreateFromViewState(objEnterpriseLogon, viewStateTable);
				}
				else if (text.Equals(typeof(CachedFilenameReportSource).FullName))
				{
					reportSource = CachedFilenameReportSource.CreateFromViewState(viewStateTable);
				}
				else if (text.Equals(typeof(NonHTTPCachedReportSource).FullName))
				{
					reportSource = NonHTTPCachedReportSource.CreateFromViewState(viewStateTable);
				}
				else if (text.Equals(typeof(ProxyReportSource).FullName))
				{
					reportSource = ProxyReportSource.CreateFromViewState(objEnterpriseLogon, this, viewStateTable);
				}
				else if (text.Equals(typeof(ComReportSource).FullName))
				{
					reportSource = ComReportSource.CreateFromViewState(viewStateTable);
				}
				result = reportSource;
			}
			return result;
		}

		// Token: 0x0400000E RID: 14
		public static readonly string DEFAULT_REPORTSOURCEFACTORYCLASSNAME = SharedUtils.GetFullTypeName(typeof(ReportSourceFactory));

		// Token: 0x0400000F RID: 15
		public static readonly string EXTENSION_ASMX = ".asmx";

		// Token: 0x04000010 RID: 16
		public static readonly string EXTENSION_RPT = ".rpt";

		// Token: 0x04000011 RID: 17
		private static readonly string[] ReportSourceTypeNames = new string[]
		{
			"CrystalDecisions.Web.CrystalReportSource, CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
		};
	}
}
