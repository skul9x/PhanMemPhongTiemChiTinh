using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml.Serialization;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.Web
{
	// Token: 0x02000029 RID: 41
	public class ReportAgentBase
	{
		// Token: 0x06000287 RID: 647 RVA: 0x0001038C File Offset: 0x0000F38C
		internal ReportAgentBase(ReportAgentBase agent)
		{
			this.m_bIsUpLevel = agent.m_bIsUpLevel;
			this.m_sDesignTimeImagePhysicalPath = agent.m_sDesignTimeImagePhysicalPath;
			this.m_sWebFormPhysicalPath = agent.m_sWebFormPhysicalPath;
			this.m_sImagePhysicalPath = agent.m_sImagePhysicalPath;
			this.m_RendererEventAgent = agent.m_RendererEventAgent;
			this.m_EnterpriseLogonToken = agent.m_EnterpriseLogonToken;
			this.m_sReportSourceClassFactoryName = agent.m_sReportSourceClassFactoryName;
			this.m_bNeedToGetReportInfo = agent.m_bNeedToGetReportInfo;
			this.m_sHyperlinkTarget = agent.m_sHyperlinkTarget;
			this.m_ReuseParameterValuesOnRefresh = agent.m_ReuseParameterValuesOnRefresh;
			this.m_RequiresRefresh = agent.m_RequiresRefresh;
			this.m_bEnableToolTips = agent.m_bEnableToolTips;
			if (agent.m_IReportSource != null)
			{
				this.m_IReportSource = agent.m_IReportSource;
			}
			if (agent.m_HtmlContent != null)
			{
				this.m_HtmlContent = agent.m_HtmlContent;
			}
			if (agent.m_highlightContent != null)
			{
				this.m_highlightContent = agent.m_highlightContent;
			}
			if (agent.m_EnterpriseLogon != null)
			{
				this.m_EnterpriseLogon = agent.m_EnterpriseLogon;
			}
			if (agent.m_ReportSourceClassFactory != null)
			{
				this.m_ReportSourceClassFactory = agent.m_ReportSourceClassFactory;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00010580 File Offset: 0x0000F580
		// (set) Token: 0x06000289 RID: 649 RVA: 0x00010598 File Offset: 0x0000F598
		protected bool RequiresRefresh
		{
			get
			{
				return this.m_RequiresRefresh;
			}
			set
			{
				this.m_RequiresRefresh = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000105A4 File Offset: 0x0000F5A4
		// (set) Token: 0x0600028B RID: 651 RVA: 0x000105BC File Offset: 0x0000F5BC
		internal bool ReuseParameterValuesOnRefresh
		{
			get
			{
				return this.m_ReuseParameterValuesOnRefresh;
			}
			set
			{
				this.m_ReuseParameterValuesOnRefresh = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000105C8 File Offset: 0x0000F5C8
		// (set) Token: 0x0600028D RID: 653 RVA: 0x000105E0 File Offset: 0x0000F5E0
		public virtual object ReportSource
		{
			get
			{
				return this.m_IReportSource;
			}
			set
			{
				this.m_ReportBookmarkUri = "";
				if (this.m_IReportSource != null)
				{
					this.RequestContext = this.CreateRequestContext();
					this.m_LogOnInfo = null;
					this.m_ParameterFieldInfo = null;
					this.m_SelectionFormula = null;
					this.m_IReportSource.Dispose();
					this.m_IReportSource = null;
				}
				if (value != null && (!(value is string) || !((string)value).Equals(string.Empty)))
				{
					if (value is IReportSource)
					{
						this.m_IReportSource = (IReportSource)value;
					}
					else
					{
						this.m_IReportSource = this.ReportSourceClassFactory.CreateReportSource(value, this.EnterpriseLogon, this.DesignMode, false);
					}
					if (this.m_IReportSource != null)
					{
						this.m_IReportSource.ProjectDirectory = this.WebFormPhysicalPath;
						this.m_bNeedToGetReportInfo = true;
						if (this.m_DataSource != null)
						{
							this.m_IReportSource.DataSource = this.m_DataSource;
						}
						this.m_CrystalReportSource = (value as CrystalReportSource);
					}
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600028E RID: 654 RVA: 0x000106FC File Offset: 0x0000F6FC
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00010737 File Offset: 0x0000F737
		protected virtual IReportSourceFactory ReportSourceClassFactory
		{
			get
			{
				if (this.m_ReportSourceClassFactory == null)
				{
					this.m_ReportSourceClassFactory = ReportSourceFactoryBase.CreateFactory(this.m_sReportSourceClassFactoryName);
				}
				return this.m_ReportSourceClassFactory;
			}
			set
			{
				this.m_ReportSourceClassFactory = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00010744 File Offset: 0x0000F744
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0001075C File Offset: 0x0000F75C
		public virtual string ReportSourceClassFactoryName
		{
			get
			{
				return this.m_sReportSourceClassFactoryName;
			}
			set
			{
				this.m_sReportSourceClassFactoryName = value;
				this.m_ReportSourceClassFactory = null;
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00010770 File Offset: 0x0000F770
		internal void GetReportInfo()
		{
			if (this.m_bNeedToGetReportInfo)
			{
				if (this.m_IReportSource != null)
				{
					try
					{
						this.m_bNeedToGetReportInfo = false;
						if (this.RequiresRefresh)
						{
							this.m_IReportSource.Refresh(this.RequestContext);
						}
						ReportInfo reportInfo = this.m_IReportSource.GetReportInfo(this.RequestContext);
						this.RequiresRefresh = false;
						if (this.RequestContext.ReportState.LogOnInfo == null || this.RequestContext.ReportState.LogOnInfo.Count == 0)
						{
							this.RequestContext.ReportState.LogOnInfo = ((reportInfo.LogOnInfo == null) ? new TableLogOnInfos() : reportInfo.LogOnInfo);
						}
						if (this.RequestContext.ReportState.ParameterFieldInfo == null || this.RequestContext.ReportState.ParameterFieldInfo.Count == 0)
						{
							this.RequestContext.ReportState.ParameterFieldInfo = ((reportInfo.ParameterFieldInfo == null) ? new ParameterFields() : reportInfo.ParameterFieldInfo);
						}
						if (this.RequestContext.ReportState.RecordSelectionFormula == string.Empty || this.RequestContext.ReportState.RecordSelectionFormula == null)
						{
							this.RequestContext.ReportState.RecordSelectionFormula = ((reportInfo.RecordSelectionFormula == null) ? string.Empty : reportInfo.RecordSelectionFormula);
						}
						if (this.RequestContext.ReportState.ViewTimeSelectionFormula == string.Empty || this.RequestContext.ReportState.ViewTimeSelectionFormula == null)
						{
							this.RequestContext.ReportState.ViewTimeSelectionFormula = ((reportInfo.ViewTimeSelectionFormula == null) ? string.Empty : reportInfo.ViewTimeSelectionFormula);
						}
						if (this.RequestContext.ReportState.DataSource == null)
						{
							this.RequestContext.ReportState.DataSource = (DataSet)this.m_IReportSource.DataSource;
						}
					}
					catch
					{
						this.m_bNeedToGetReportInfo = true;
						throw;
					}
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000293 RID: 659 RVA: 0x000109CC File Offset: 0x0000F9CC
		internal bool IsParameterFieldInfoModified
		{
			get
			{
				return this.m_ParameterFieldInfo != null;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000294 RID: 660 RVA: 0x000109EC File Offset: 0x0000F9EC
		// (set) Token: 0x06000295 RID: 661 RVA: 0x00010A34 File Offset: 0x0000FA34
		public virtual ParameterFields ParameterFieldInfo
		{
			get
			{
				if (this.m_ParameterFieldInfo == null)
				{
					this.GetReportInfo();
					this.m_ParameterFieldInfo = this.RequestContext.ReportState.ParameterFieldInfo;
				}
				return this.m_ParameterFieldInfo;
			}
			set
			{
				this.m_ParameterFieldInfo = value;
				if (this.RequestContext == null || this.RequestContext.ReportState == null || this.RequestContext.ReportState.ParameterFieldInfo == null || this.RequestContext.ReportState.ParameterFieldInfo != value)
				{
					RequestContext requestContext = this.CreateRequestContext();
					requestContext.ReportState.ParameterFieldInfo = value;
					requestContext.ReportState.LogOnInfo = this.RequestContext.ReportState.LogOnInfo;
					requestContext.ReportState.RecordSelectionFormula = this.RequestContext.ReportState.RecordSelectionFormula;
					requestContext.ReportState.ViewTimeSelectionFormula = this.RequestContext.ReportState.ViewTimeSelectionFormula;
					requestContext.ReportState.DataSource = this.RequestContext.ReportState.DataSource;
					this.RequestContext = requestContext;
				}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00010B1F File Offset: 0x0000FB1F
		protected void ClearParameterFieldInfo()
		{
			this.RequestContext.ReportState.ParameterFieldInfo = null;
			this.m_ParameterFieldInfo = null;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00010B3C File Offset: 0x0000FB3C
		internal bool IsLogOnInfoUsingIntegratedSecurity
		{
			get
			{
				TableLogOnInfos logOnInfo;
				if (this.m_LogOnInfo != null)
				{
					logOnInfo = this.m_LogOnInfo;
				}
				else
				{
					this.GetReportInfo();
					logOnInfo = this.RequestContext.ReportState.LogOnInfo;
				}
				if (logOnInfo != null)
				{
					foreach (object obj in logOnInfo)
					{
						TableLogOnInfo tableLogOnInfo = (TableLogOnInfo)obj;
						if (tableLogOnInfo.ConnectionInfo != null && tableLogOnInfo.ConnectionInfo.IntegratedSecurity)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00010C04 File Offset: 0x0000FC04
		internal bool IsLogOnInfoModified
		{
			get
			{
				return this.m_LogOnInfo != null;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00010C24 File Offset: 0x0000FC24
		// (set) Token: 0x0600029A RID: 666 RVA: 0x00010C6C File Offset: 0x0000FC6C
		public virtual TableLogOnInfos LogOnInfo
		{
			get
			{
				if (this.m_LogOnInfo == null)
				{
					this.GetReportInfo();
					this.m_LogOnInfo = this.RequestContext.ReportState.LogOnInfo;
				}
				return this.m_LogOnInfo;
			}
			set
			{
				this.m_LogOnInfo = value;
				if (this.RequestContext == null || this.RequestContext.ReportState == null || this.RequestContext.ReportState.LogOnInfo == null || this.RequestContext.ReportState.LogOnInfo != value)
				{
					RequestContext requestContext = this.CreateRequestContext();
					requestContext.ReportState.LogOnInfo = value;
					requestContext.ReportState.ParameterFieldInfo = this.RequestContext.ReportState.ParameterFieldInfo;
					requestContext.ReportState.RecordSelectionFormula = this.RequestContext.ReportState.RecordSelectionFormula;
					requestContext.ReportState.ViewTimeSelectionFormula = this.RequestContext.ReportState.ViewTimeSelectionFormula;
					requestContext.ReportState.DataSource = this.RequestContext.ReportState.DataSource;
					this.RequestContext = requestContext;
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00010D58 File Offset: 0x0000FD58
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00010D84 File Offset: 0x0000FD84
		public virtual string ViewTimeSelectionFormula
		{
			get
			{
				this.GetReportInfo();
				return this.RequestContext.ReportState.ViewTimeSelectionFormula;
			}
			set
			{
				if (this.RequestContext == null || this.RequestContext.ReportState == null || this.RequestContext.ReportState.ViewTimeSelectionFormula == null || !(this.RequestContext.ReportState.ViewTimeSelectionFormula == value))
				{
					RequestContext requestContext = this.CreateRequestContext();
					requestContext.ReportState.ViewTimeSelectionFormula = value;
					requestContext.ReportState.ParameterFieldInfo = this.RequestContext.ReportState.ParameterFieldInfo;
					requestContext.ReportState.LogOnInfo = this.RequestContext.ReportState.LogOnInfo;
					requestContext.ReportState.RecordSelectionFormula = this.RequestContext.ReportState.RecordSelectionFormula;
					requestContext.ReportState.DataSource = this.RequestContext.ReportState.DataSource;
					this.RequestContext = requestContext;
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00010E6C File Offset: 0x0000FE6C
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00010EB4 File Offset: 0x0000FEB4
		public virtual object DataSource
		{
			get
			{
				if (this.m_DataSource == null)
				{
					this.GetReportInfo();
					this.m_DataSource = this.RequestContext.ReportState.DataSource;
				}
				return this.m_DataSource;
			}
			set
			{
				this.m_DataSource = value;
				if (this.RequestContext == null || this.RequestContext.ReportState == null || this.RequestContext.ReportState.DataSource == null || this.RequestContext.ReportState.DataSource != value)
				{
					RequestContext requestContext = this.CreateRequestContext();
					requestContext.ReportState.DataSource = value;
					requestContext.ReportState.ParameterFieldInfo = this.RequestContext.ReportState.ParameterFieldInfo;
					requestContext.ReportState.LogOnInfo = this.RequestContext.ReportState.LogOnInfo;
					requestContext.ReportState.RecordSelectionFormula = this.RequestContext.ReportState.RecordSelectionFormula;
					requestContext.ReportState.ViewTimeSelectionFormula = this.RequestContext.ReportState.ViewTimeSelectionFormula;
					this.RequestContext = requestContext;
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00010FA0 File Offset: 0x0000FFA0
		internal bool IsSelectionFormulaModified
		{
			get
			{
				return this.m_SelectionFormula != null;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00010FC0 File Offset: 0x0000FFC0
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x00011000 File Offset: 0x00010000
		public virtual string SelectionFormula
		{
			get
			{
				if (this.m_SelectionFormula == null)
				{
					this.m_SelectionFormula = this.RequestContext.ReportState.RecordSelectionFormula;
				}
				return this.m_SelectionFormula;
			}
			set
			{
				this.m_SelectionFormula = value;
				if (this.RequestContext == null || this.RequestContext.ReportState == null || this.RequestContext.ReportState.RecordSelectionFormula == null || !(this.RequestContext.ReportState.RecordSelectionFormula == value))
				{
					RequestContext requestContext = this.CreateRequestContext();
					requestContext.ReportState.RecordSelectionFormula = value;
					requestContext.ReportState.ParameterFieldInfo = this.RequestContext.ReportState.ParameterFieldInfo;
					requestContext.ReportState.LogOnInfo = this.RequestContext.ReportState.LogOnInfo;
					requestContext.ReportState.ViewTimeSelectionFormula = this.RequestContext.ReportState.ViewTimeSelectionFormula;
					requestContext.ReportState.DataSource = this.RequestContext.ReportState.DataSource;
					this.RequestContext = requestContext;
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x000110F0 File Offset: 0x000100F0
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x00011108 File Offset: 0x00010108
		public virtual object EnterpriseLogon
		{
			get
			{
				return this.m_EnterpriseLogon;
			}
			set
			{
				this.m_EnterpriseLogon = value;
				this.m_EnterpriseLogonToken = "";
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00011120 File Offset: 0x00010120
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x000111F0 File Offset: 0x000101F0
		protected virtual string EnterpriseLogonToken
		{
			[DummyPermission(SecurityAction.Demand)]
			get
			{
				object enterpriseLogon = this.EnterpriseLogon;
				string enterpriseLogonToken;
				if (enterpriseLogon == null || (enterpriseLogon is string && ((string)enterpriseLogon).Length == 0))
				{
					enterpriseLogonToken = this.m_EnterpriseLogonToken;
				}
				else
				{
					if (this.m_EnterpriseLogonToken == null || this.m_EnterpriseLogonToken.Length == 0)
					{
						object obj = null;
						try
						{
							obj = EnterpriseClient.LoginToEnterprise(this.EnterpriseLogon);
							this.m_EnterpriseLogonToken = this.ReportSourceClassFactory.ObjectToString(null, obj);
						}
						finally
						{
							if (obj != null && obj is IDisposable)
							{
								((IDisposable)obj).Dispose();
								obj = null;
							}
						}
					}
					enterpriseLogonToken = this.m_EnterpriseLogonToken;
				}
				return enterpriseLogonToken;
			}
			[DummyPermission(SecurityAction.Demand)]
			set
			{
				this.m_EnterpriseLogonToken = value;
				this.m_EnterpriseLogon = this.ReportSourceClassFactory.StringToObject(this.m_EnterpriseLogonToken);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x00011214 File Offset: 0x00010214
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x00011227 File Offset: 0x00010227
		public virtual RequestContext RequestContext
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0001122C File Offset: 0x0001022C
		protected virtual RequestContext CreateRequestContext()
		{
			return null;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00011240 File Offset: 0x00010240
		internal void FillReportState(RequestContext request)
		{
			if (this.m_CrystalReportSource != null)
			{
				this.m_CrystalReportSource.EnsureParameters(false);
			}
			request.ReportState.LogOnInfo = ((this.IsLogOnInfoModified || this.IsLogOnInfoUsingIntegratedSecurity) ? this.LogOnInfo : null);
			request.ReportState.ParameterFieldInfo = ((this.IsParameterFieldInfoModified || (this.ReuseParameterValuesOnRefresh && this.RequiresRefresh)) ? this.ParameterFieldInfo : null);
			request.ReportState.RecordSelectionFormula = (this.IsSelectionFormulaModified ? this.SelectionFormula : null);
			request.ReportState.DataSource = this.m_DataSource;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002AA RID: 682 RVA: 0x000112EC File Offset: 0x000102EC
		internal CrystalReportSource CrystalReportSource
		{
			get
			{
				return this.m_CrystalReportSource;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00011304 File Offset: 0x00010304
		internal virtual bool DesignMode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00011318 File Offset: 0x00010318
		public virtual void Dispose()
		{
			if (this.m_IReportSource != null)
			{
				this.m_IReportSource.Dispose();
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00011340 File Offset: 0x00010340
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00011358 File Offset: 0x00010358
		internal bool IsUpLevel
		{
			get
			{
				return this.m_bIsUpLevel;
			}
			set
			{
				this.m_bIsUpLevel = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00011364 File Offset: 0x00010364
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0001137C File Offset: 0x0001037C
		public virtual string WebFormPhysicalPath
		{
			get
			{
				return this.m_sWebFormPhysicalPath;
			}
			set
			{
				this.m_sWebFormPhysicalPath = value;
				if (this.m_IReportSource != null)
				{
					this.m_IReportSource.ProjectDirectory = this.WebFormPhysicalPath;
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x000113B0 File Offset: 0x000103B0
		protected virtual string ImageOutputDirectory
		{
			[DummyPermission(SecurityAction.Demand)]
			get
			{
				if (this.m_sImagePhysicalPath.Equals(string.Empty))
				{
					this.m_sImagePhysicalPath = ViewerGlobal.GetImageDirectory();
				}
				return this.m_sImagePhysicalPath;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x000113EC File Offset: 0x000103EC
		internal string DesignTimeImageOutputDirectory
		{
			get
			{
				if (this.m_sDesignTimeImagePhysicalPath.Equals(string.Empty))
				{
					this.m_sDesignTimeImagePhysicalPath = Path.Combine(this.ImageOutputDirectory, "dynamic_images") + "\\";
					if (!Directory.Exists(this.m_sDesignTimeImagePhysicalPath))
					{
						Directory.CreateDirectory(this.m_sDesignTimeImagePhysicalPath);
					}
				}
				return this.m_sDesignTimeImagePhysicalPath;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0001145C File Offset: 0x0001045C
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x00011474 File Offset: 0x00010474
		internal bool EnableToolTips
		{
			get
			{
				return this.m_bEnableToolTips;
			}
			set
			{
				this.m_bEnableToolTips = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00011480 File Offset: 0x00010480
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x00011498 File Offset: 0x00010498
		internal string ReportBookmarkUri
		{
			get
			{
				return this.m_ReportBookmarkUri;
			}
			set
			{
				this.m_ReportBookmarkUri = value;
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x000114A4 File Offset: 0x000104A4
		internal ReportAgentBase()
		{
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0001158C File Offset: 0x0001058C
		public virtual void LoadViewState(object viewState, bool bRptSourceChangedByNavigation)
		{
			if (viewState != null)
			{
				try
				{
					Hashtable hashtable = (Hashtable)viewState;
					this.m_sReportSourceClassFactoryName = (string)hashtable[ReportAgentBase.FACTORY];
					if (this.m_IReportSource == null || bRptSourceChangedByNavigation)
					{
						IReportSource reportSource = this.ReportSourceClassFactory.CreateReportSourceFromViewState(this.EnterpriseLogon, hashtable);
						if (reportSource != null)
						{
							this.ReportSource = reportSource;
						}
					}
					string text = (string)hashtable[ReportAgentBase.REPORT_BOOKMARK_URI];
					if (text != null && text.Length > 0)
					{
						this.ReportSource = this.ReportSourceClassFactory.CreateReportSourceForNavigateTarget(this.ReportSource, this.EnterpriseLogon, this.DesignMode, false, text);
						this.m_ReportBookmarkUri = text;
					}
					Hashtable hashtable2 = (Hashtable)hashtable["PageRequestContext"];
					if (hashtable2.ContainsKey("SelectionFormula"))
					{
						this.SelectionFormula = (string)SharedUtils.Decode(hashtable2["SelectionFormula"]);
					}
					if (hashtable2.ContainsKey("ViewTimeSelectionFormula"))
					{
						this.RequestContext.ReportState.ViewTimeSelectionFormula = (string)SharedUtils.Decode(hashtable2["ViewTimeSelectionFormula"]);
					}
					if (hashtable2.Contains("LogOnInfo"))
					{
						ArrayList list = (ArrayList)hashtable2["LogOnInfo"];
						this.LoadLogonsFromList(list);
					}
					if (hashtable2.Contains("PromptingInfo"))
					{
						byte[] binary = (byte[])hashtable2["PromptingInfo"];
						this.LoadParametersFromByteArray(binary);
					}
					this.m_RequiresRefresh = (bool)hashtable["Refresh"];
				}
				finally
				{
				}
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00011774 File Offset: 0x00010774
		public virtual object SaveViewState()
		{
			return this.SaveViewStateInternal(false);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00011790 File Offset: 0x00010790
		protected virtual object SaveViewStateForPrinting()
		{
			return this.SaveViewStateInternal(true);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000117AC File Offset: 0x000107AC
		private object SaveViewStateInternal(bool bIsForPrinting)
		{
			Hashtable hashtable = new Hashtable();
			hashtable[ReportAgentBase.FACTORY] = this.m_sReportSourceClassFactoryName;
			if (this.m_IReportSource != null)
			{
				if (bIsForPrinting)
				{
					this.m_IReportSource.SaveToViewStateForPrinting(hashtable);
				}
				else
				{
					this.m_IReportSource.SaveToViewState(hashtable);
				}
			}
			if (this.m_ReportBookmarkUri != null && this.m_ReportBookmarkUri.Length > 0)
			{
				hashtable[ReportAgentBase.REPORT_BOOKMARK_URI] = this.m_ReportBookmarkUri;
			}
			if (this.RequestContext != null)
			{
				Hashtable hashtable2 = new Hashtable();
				if (this.IsParameterFieldInfoModified)
				{
					hashtable2["PromptingInfo"] = this.SaveParametersToByteArray();
				}
				if (this.IsLogOnInfoModified)
				{
					hashtable2["LogOnInfo"] = this.SaveLogonsToList();
				}
				if (this.IsSelectionFormulaModified)
				{
					hashtable2["SelectionFormula"] = SharedUtils.Encode(this.SelectionFormula);
				}
				string viewTimeSelectionFormula = this.RequestContext.ReportState.ViewTimeSelectionFormula;
				if (viewTimeSelectionFormula != null && !viewTimeSelectionFormula.Equals(string.Empty))
				{
					hashtable2["ViewTimeSelectionFormula"] = SharedUtils.Encode(viewTimeSelectionFormula);
				}
				hashtable["PageRequestContext"] = hashtable2;
			}
			hashtable["Refresh"] = this.m_RequiresRefresh;
			return hashtable;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00011926 File Offset: 0x00010926
		internal void OnRenderStyle(object source, OnRenderStyleEvent ev)
		{
			HtmlContent htmlContent = this.m_HtmlContent;
			htmlContent.Style += ev.Style;
			ev.Handled = true;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0001194E File Offset: 0x0001094E
		internal void OnRenderScript(object source, OnRenderScriptEvent ev)
		{
			HtmlContent htmlContent = this.m_HtmlContent;
			htmlContent.Script += ev.Script;
			ev.Handled = true;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00011976 File Offset: 0x00010976
		internal void OnBeforeRenderDrilldown(object source, BeforeRenderDrilldownEvent ev)
		{
			ev.Value = ViewerGlobal.EncodeEventArg(ev.Value);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0001198C File Offset: 0x0001098C
		internal void RemoveExpiredImageFiles()
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(this.DesignTimeImageOutputDirectory);
			FileInfo[] files = directoryInfo.GetFiles("*.png");
			for (int i = 0; i < files.Length; i++)
			{
				DateTime value = DateTime.MinValue;
				try
				{
					value = File.GetCreationTime(files[i].FullName);
					TimeSpan t = DateTime.Now.Subtract(value);
					if (t > ViewerGlobal.FILE_CLEANUPTIME)
					{
						files[i].Delete();
					}
				}
				catch
				{
					break;
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00011A28 File Offset: 0x00010A28
		internal RendererEventAgent RendererEventAgent
		{
			get
			{
				return this.m_RendererEventAgent;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00011A40 File Offset: 0x00010A40
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x00011A58 File Offset: 0x00010A58
		internal HighlightContent Highlight
		{
			get
			{
				return this.m_highlightContent;
			}
			set
			{
				this.m_highlightContent = value;
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00011A64 File Offset: 0x00010A64
		internal void highlightObject(PageObject page, HighlightContent highlight)
		{
			if (highlight != null && page != null)
			{
				string text = highlight.Value;
				if (text != null)
				{
					text = highlight.Value.ToLower();
				}
				string dataContext = highlight.DataContext;
				int sectionNumber = highlight.SectionNumber;
				SectionInstances sectionInstances = page.SectionInstances;
				int i = 0;
				int count = sectionInstances.Count;
				while (i < count)
				{
					if (sectionNumber < 0 || sectionNumber == i)
					{
						SectionInstance sectionInstance = sectionInstances[i];
						if (sectionNumber >= 0)
						{
							sectionInstance.Highlight = true;
						}
						if (dataContext != null && dataContext != string.Empty && sectionNumber < 0)
						{
							TotallerNodeID totallerNodeID = sectionInstance.TotallerNodeID;
							if (totallerNodeID == null || string.Compare(ViewerGlobal.ConvertGroupPathToString(totallerNodeID.GroupPath), dataContext) != 0)
							{
								goto IL_10A;
							}
						}
						bool flag = this.highlightReportObjects(sectionInstance.ReportObjectInstances, highlight);
						if (highlight.FirstOccurrenceOnly && flag)
						{
							break;
						}
					}
					IL_10A:
					i++;
				}
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00011B90 File Offset: 0x00010B90
		internal bool highlightReportObjects(ReportObjectInstances reportObjects, HighlightContent highlight)
		{
			bool result;
			if (reportObjects == null || highlight == null)
			{
				result = false;
			}
			else
			{
				string text = highlight.Value;
				if (text != null)
				{
					text = highlight.Value.ToLower();
				}
				int i = 0;
				int count = reportObjects.Count;
				while (i < count)
				{
					ReportObjectInstance reportObjectInstance = reportObjects[i];
					if (reportObjectInstance.Visible)
					{
						if (string.Compare(reportObjectInstance.ObjectName, highlight.Name, true) == 0)
						{
							reportObjectInstance.Highlight = true;
							if (highlight.FirstOccurrenceOnly)
							{
								return true;
							}
						}
						else if (reportObjectInstance is SubreportObjectInstance)
						{
							PageObject subreportPage = ((SubreportObjectInstance)reportObjectInstance).SubreportPage;
							this.highlightObject(subreportPage, highlight);
						}
						else if (reportObjectInstance is GridObjectInstance)
						{
							bool flag = this.highlightReportObjects(((GridObjectInstance)reportObjectInstance).ReportObjectInstances, highlight);
							if (highlight.FirstOccurrenceOnly && flag)
							{
								return true;
							}
						}
						else if (text != null && text.Length > 0)
						{
							string objectText = reportObjectInstance.getObjectText();
							if (objectText != null)
							{
								if (objectText.ToLower().IndexOf(text) >= 0)
								{
									reportObjectInstance.Highlight = true;
									if (highlight.FirstOccurrenceOnly)
									{
										return true;
									}
								}
							}
						}
					}
					i++;
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00011D38 File Offset: 0x00010D38
		public IReportSource NavigateToOtherReportSavingOldReportSource(string sUri)
		{
			IReportSource reportSource = (IReportSource)this.ReportSource;
			this.m_IReportSource = null;
			this.RequestContext = this.CreateRequestContext();
			this.m_LogOnInfo = null;
			this.m_ParameterFieldInfo = null;
			this.m_SelectionFormula = null;
			this.ReportSource = this.ReportSourceClassFactory.CreateReportSourceForNavigateTarget(reportSource, this.EnterpriseLogon, this.DesignMode, false, sUri);
			this.m_ReportBookmarkUri = sUri;
			return reportSource;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00011DA8 File Offset: 0x00010DA8
		public void NavigateToOtherReport(string sUri)
		{
			IReportSource reportSource = this.NavigateToOtherReportSavingOldReportSource(sUri);
			reportSource.Dispose();
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00011DC8 File Offset: 0x00010DC8
		internal ReportPartNavigationResult NavigateToReportPart(ReportPartNavigationRequest request)
		{
			ReportPartNavigationRequest reportPartNavigationRequest = (ReportPartNavigationRequest)request.Clone();
			this.FillReportState(reportPartNavigationRequest);
			if (this.RequiresRefresh)
			{
				this.m_IReportSource.Refresh(reportPartNavigationRequest);
			}
			ReportPartNavigationResult result = this.m_IReportSource.NavigateToReportPart(reportPartNavigationRequest);
			this.RequiresRefresh = false;
			return result;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00011E20 File Offset: 0x00010E20
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x00011E38 File Offset: 0x00010E38
		internal string HyperlinkTarget
		{
			get
			{
				return this.m_sHyperlinkTarget;
			}
			set
			{
				this.m_sHyperlinkTarget = value;
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00011E44 File Offset: 0x00010E44
		internal void SetDatabaseLogonInfosAfterPrompting(TableLogOnInfos promptLogons)
		{
			if (this.IsLogOnInfoModified)
			{
				this.LogOnInfo.MergeByConnection(promptLogons);
			}
			else
			{
				this.m_LogOnInfo = promptLogons;
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00011E78 File Offset: 0x00010E78
		internal TableLogOnInfos GetDatabaseLogonInfosForPrompting()
		{
			RequestContext requestContext = (RequestContext)this.RequestContext.Clone();
			this.FillReportState(requestContext);
			PromptingRequestInfo promptingRequestInfo = new PromptingRequestInfo();
			promptingRequestInfo.FetchFlags = PromptingRequestInfo.EnumFetchFlags.DatabaseLogons;
			string subreportName = this.GetSubreportName(requestContext);
			if (subreportName == null || subreportName.Length == 0)
			{
				promptingRequestInfo.All = false;
				promptingRequestInfo.IncludeOnDemandSubreport = false;
			}
			else
			{
				promptingRequestInfo.All = false;
				promptingRequestInfo.IncludeOnDemandSubreport = true;
				promptingRequestInfo.ReportName = subreportName;
			}
			requestContext.PromptingRequestInfo = promptingRequestInfo;
			ReportInfo reportInfo = this.m_IReportSource.GetReportInfo(requestContext);
			return reportInfo.LogOnInfo;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00011F1C File Offset: 0x00010F1C
		internal ParameterFields GetParameterFieldsForPrompting()
		{
			RequestContext requestContext = (RequestContext)this.RequestContext.Clone();
			this.FillReportState(requestContext);
			requestContext.PromptingRequestInfo = new PromptingRequestInfo
			{
				FetchFlags = PromptingRequestInfo.EnumFetchFlags.ParameterFields,
				All = false,
				IncludeOnDemandSubreport = true
			};
			ReportInfo reportInfo = this.m_IReportSource.GetReportInfo(requestContext);
			return reportInfo.ParameterFieldInfo;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00011F80 File Offset: 0x00010F80
		private string GetSubreportName(RequestContext reqContext)
		{
			string result = null;
			if (reqContext is ReportPageRequestContext)
			{
				ReportPageRequestContext reportPageRequestContext = (ReportPageRequestContext)reqContext;
				SubreportContext subreportContext = reportPageRequestContext.SubreportContext;
				if (subreportContext != null)
				{
					result = subreportContext.SubreportName;
				}
			}
			return result;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00011FCC File Offset: 0x00010FCC
		protected void ClearParameterCurrentValues()
		{
			if (this.ParameterFieldInfo != null)
			{
				int count = this.ParameterFieldInfo.Count;
				for (int i = 0; i < count; i++)
				{
					this.ParameterFieldInfo[i].CurrentValues.Clear();
				}
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00012020 File Offset: 0x00011020
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		private void LoadParametersFromByteArray(byte[] binary)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ParameterFields));
			MemoryStream memoryStream = new MemoryStream(binary);
			this.m_serializePerm.Assert();
			this.ParameterFieldInfo = (ParameterFields)xmlSerializer.Deserialize(memoryStream);
			CodeAccessPermission.RevertAssert();
			memoryStream.Close();
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00012074 File Offset: 0x00011074
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		private byte[] SaveParametersToByteArray()
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ParameterFields));
			MemoryStream memoryStream = new MemoryStream();
			this.m_serializePerm.Assert();
			xmlSerializer.Serialize(memoryStream, this.ParameterFieldInfo);
			CodeAccessPermission.RevertAssert();
			memoryStream.Close();
			return memoryStream.ToArray();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x000120CC File Offset: 0x000110CC
		private void LoadLogonsFromList(ArrayList list)
		{
			if (list != null)
			{
				int count = list.Count;
				TableLogOnInfos tableLogOnInfos = new TableLogOnInfos();
				tableLogOnInfos.Capacity = count;
				for (int i = 0; i < list.Count; i++)
				{
					Hashtable hashtable = (Hashtable)list[i];
					if (hashtable != null)
					{
						TableLogOnInfo tableLogOnInfo = new TableLogOnInfo();
						if (hashtable.ContainsKey("Table"))
						{
							tableLogOnInfo.TableName = (string)hashtable["Table"];
						}
						if (hashtable.ContainsKey("Report"))
						{
							tableLogOnInfo.ReportName = (string)hashtable["Report"];
						}
						if (hashtable.ContainsKey("Custom"))
						{
							tableLogOnInfo.ConnectionInfo.AllowCustomConnection = (bool)hashtable["Custom"];
						}
						if (hashtable.ContainsKey("Server"))
						{
							tableLogOnInfo.ConnectionInfo.ServerName = (string)hashtable["Server"];
						}
						if (hashtable.ContainsKey("Database"))
						{
							tableLogOnInfo.ConnectionInfo.DatabaseName = (string)hashtable["Database"];
						}
						if (hashtable.ContainsKey("User"))
						{
							tableLogOnInfo.ConnectionInfo.UserID = (string)hashtable["User"];
						}
						if (hashtable.ContainsKey("Password"))
						{
							tableLogOnInfo.ConnectionInfo.Password = (string)hashtable["Password"];
						}
						if (hashtable.ContainsKey("Type"))
						{
							tableLogOnInfo.ConnectionInfo.Type = (ConnectionInfoType)hashtable["Type"];
						}
						if (hashtable.ContainsKey("Attributes"))
						{
							Hashtable hashtable2 = (Hashtable)hashtable["Attributes"];
							tableLogOnInfo.ConnectionInfo.Attributes = SharedUtils.ConvertHashtableToDbConnectionAttributes(hashtable2);
						}
						if (hashtable.ContainsKey("IntegratedSecurity"))
						{
							tableLogOnInfo.ConnectionInfo.IntegratedSecurity = (bool)hashtable["IntegratedSecurity"];
						}
						tableLogOnInfos.Add(tableLogOnInfo);
					}
				}
				this.LogOnInfo = tableLogOnInfos;
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00012340 File Offset: 0x00011340
		private ArrayList SaveLogonsToList()
		{
			TableLogOnInfos logOnInfo = this.LogOnInfo;
			int count = logOnInfo.Count;
			ArrayList arrayList = new ArrayList(count);
			for (int i = 0; i < count; i++)
			{
				Hashtable hashtable = new Hashtable();
				TableLogOnInfo tableLogOnInfo = logOnInfo[i];
				string tableName = tableLogOnInfo.TableName;
				if (tableName != null && !tableName.Equals(string.Empty))
				{
					hashtable["Table"] = tableName;
				}
				string reportName = tableLogOnInfo.ReportName;
				if (reportName != null && !reportName.Equals(string.Empty))
				{
					hashtable["Report"] = reportName;
				}
				ConnectionInfo connectionInfo = tableLogOnInfo.ConnectionInfo;
				if (connectionInfo != null)
				{
					hashtable["Custom"] = connectionInfo.AllowCustomConnection;
					string serverName = connectionInfo.ServerName;
					if (serverName != null && !serverName.Equals(string.Empty))
					{
						hashtable["Server"] = serverName;
					}
					string databaseName = connectionInfo.DatabaseName;
					if (databaseName != null && !databaseName.Equals(string.Empty))
					{
						hashtable["Database"] = databaseName;
					}
					string userID = connectionInfo.UserID;
					if (userID != null && !userID.Equals(string.Empty))
					{
						hashtable["User"] = userID;
					}
					string password = connectionInfo.Password;
					if (password != null && !password.Equals(string.Empty))
					{
						hashtable["Password"] = password;
					}
					hashtable["IntegratedSecurity"] = connectionInfo.IntegratedSecurity;
					hashtable["Type"] = (int)connectionInfo.Type;
					hashtable["Attributes"] = SharedUtils.ConvertDbConnectionAttributesToHashtable(connectionInfo.Attributes);
				}
				arrayList.Add(hashtable);
			}
			return arrayList;
		}

		// Token: 0x040001EA RID: 490
		private const string VS_SUBMIT_VISIBLE = "SubmitVisible";

		// Token: 0x040001EB RID: 491
		private const string VS_SUBMIT_TEXT = "SubmitText";

		// Token: 0x040001EC RID: 492
		private const string VS_LOGONINFO = "PromptingInfo";

		// Token: 0x040001ED RID: 493
		private const string VS_LOGONINFO_TABLE = "Table";

		// Token: 0x040001EE RID: 494
		private const string VS_LOGONINFO_REPORT = "Report";

		// Token: 0x040001EF RID: 495
		private const string VS_LOGONINFO_TYPE = "Type";

		// Token: 0x040001F0 RID: 496
		private const string VS_LOGONINFO_CUSTOM_CONNECTION = "Custom";

		// Token: 0x040001F1 RID: 497
		private const string VS_LOGONINFO_SERVER = "Server";

		// Token: 0x040001F2 RID: 498
		private const string VS_LOGONINFO_DATABASE = "Database";

		// Token: 0x040001F3 RID: 499
		private const string VS_LOGONINFO_USER = "User";

		// Token: 0x040001F4 RID: 500
		private const string VS_LOGONINFO_PASSWORD = "Password";

		// Token: 0x040001F5 RID: 501
		private const string VS_LOGONINFO_ATTRIBUTES = "Attributes";

		// Token: 0x040001F6 RID: 502
		private const string VS_LOGONINFO_INTEGRATED_SECURITY = "IntegratedSecurity";

		// Token: 0x040001F7 RID: 503
		private const string VS_REQUIRES_REFRESH = "Refresh";

		// Token: 0x040001F8 RID: 504
		public static string FACTORY = "Factory";

		// Token: 0x040001F9 RID: 505
		public static string ENTERPRISE_LOGON = "EnterpriseLogon";

		// Token: 0x040001FA RID: 506
		public static string REPORT_BOOKMARK_URI = "RptBkUri";

		// Token: 0x040001FB RID: 507
		protected IReportSource m_IReportSource = null;

		// Token: 0x040001FC RID: 508
		protected bool m_bIsUpLevel = true;

		// Token: 0x040001FD RID: 509
		private string m_sDesignTimeImagePhysicalPath = string.Empty;

		// Token: 0x040001FE RID: 510
		private string m_sWebFormPhysicalPath = string.Empty;

		// Token: 0x040001FF RID: 511
		private string m_sImagePhysicalPath = string.Empty;

		// Token: 0x04000200 RID: 512
		protected HtmlContent m_HtmlContent = null;

		// Token: 0x04000201 RID: 513
		internal HighlightContent m_highlightContent = null;

		// Token: 0x04000202 RID: 514
		internal RendererEventAgent m_RendererEventAgent = new RendererEventAgent();

		// Token: 0x04000203 RID: 515
		private object m_EnterpriseLogon = null;

		// Token: 0x04000204 RID: 516
		private string m_EnterpriseLogonToken = "";

		// Token: 0x04000205 RID: 517
		private string m_sReportSourceClassFactoryName = ReportSourceFactory.DEFAULT_REPORTSOURCEFACTORYCLASSNAME;

		// Token: 0x04000206 RID: 518
		private IReportSourceFactory m_ReportSourceClassFactory = null;

		// Token: 0x04000207 RID: 519
		private string m_ReportBookmarkUri = "";

		// Token: 0x04000208 RID: 520
		private bool m_bNeedToGetReportInfo = true;

		// Token: 0x04000209 RID: 521
		private string m_sHyperlinkTarget = "_self";

		// Token: 0x0400020A RID: 522
		private bool m_RequiresRefresh = false;

		// Token: 0x0400020B RID: 523
		private bool m_ReuseParameterValuesOnRefresh = false;

		// Token: 0x0400020C RID: 524
		private TableLogOnInfos m_LogOnInfo = null;

		// Token: 0x0400020D RID: 525
		private ParameterFields m_ParameterFieldInfo = null;

		// Token: 0x0400020E RID: 526
		private string m_SelectionFormula = null;

		// Token: 0x0400020F RID: 527
		private bool m_bEnableToolTips = true;

		// Token: 0x04000210 RID: 528
		private SecurityPermission m_serializePerm = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);

		// Token: 0x04000211 RID: 529
		private object m_DataSource = null;

		// Token: 0x04000212 RID: 530
		protected CrystalReportSource m_CrystalReportSource = null;
	}
}
