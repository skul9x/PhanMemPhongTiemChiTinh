using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000084 RID: 132
	[CLSCompliant(true)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[Serializable]
	public class InternalEnterpriseLogonInfo : ISerializable
	{
		// Token: 0x0600051A RID: 1306 RVA: 0x0001AE7C File Offset: 0x00019E7C
		public InternalEnterpriseLogonInfo()
		{
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001AED0 File Offset: 0x00019ED0
		internal InternalEnterpriseLogonInfo(InternalEnterpriseLogonInfo entLogonInfo)
		{
			this.CmsServer = entLogonInfo.CmsServer;
			this.Username = entLogonInfo.Username;
			this.Password = entLogonInfo.Password;
			this.AuthenticationType = entLogonInfo.AuthenticationType;
			this.LogonToken = entLogonInfo.LogonToken;
			this.ParentDoc = entLogonInfo.ParentDoc;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001AF74 File Offset: 0x00019F74
		public InternalEnterpriseLogonInfo(SerializationInfo info, StreamingContext context)
		{
			this.m_sApsServer = info.GetString(InternalEnterpriseLogonInfo.TAG_APS);
			this.m_sUsername = info.GetString(InternalEnterpriseLogonInfo.TAG_USERNAME);
			string @string = info.GetString(InternalEnterpriseLogonInfo.TAG_PASSWORD);
			string sPassword = EncryptionManager2.DecryptDataFromBase64String(@string);
			this.m_sPassword = sPassword;
			this.m_sAuthenticationType = info.GetString(InternalEnterpriseLogonInfo.TAG_AUTHTYPE);
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001B018 File Offset: 0x0001A018
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0001B030 File Offset: 0x0001A030
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue("")]
		public string ApsServer
		{
			get
			{
				return this.CmsServer;
			}
			set
			{
				this.CmsServer = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001B03C File Offset: 0x0001A03C
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0001B054 File Offset: 0x0001A054
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[CREngineResDescription("IDS_ENTRPT_APSSERVER")]
		[DefaultValue("")]
		[Browsable(true)]
		[Category("Data")]
		public string CmsServer
		{
			get
			{
				return this.m_sApsServer;
			}
			set
			{
				this.m_sApsServer = value;
				this.CloseParentDocIfNeeded();
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001B068 File Offset: 0x0001A068
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001B080 File Offset: 0x0001A080
		[DefaultValue("")]
		[CREngineResDescription("IDS_ENTRPT_USERNAME")]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Data")]
		public string Username
		{
			get
			{
				return this.m_sUsername;
			}
			set
			{
				this.m_sUsername = value;
				this.CloseParentDocIfNeeded();
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0001B094 File Offset: 0x0001A094
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x0001B0AC File Offset: 0x0001A0AC
		[CREngineResDescription("IDS_ENTRPT_PASSWORD")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue("")]
		[Category("Data")]
		[Browsable(true)]
		public string Password
		{
			get
			{
				return this.m_sPassword;
			}
			set
			{
				this.m_sPassword = value;
				this.CloseParentDocIfNeeded();
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0001B0C0 File Offset: 0x0001A0C0
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0001B0D8 File Offset: 0x0001A0D8
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Data")]
		[Browsable(true)]
		[CREngineResDescription("IDS_ENTRPT_AUTHTYPE")]
		public string AuthenticationType
		{
			get
			{
				return this.m_sAuthenticationType;
			}
			set
			{
				this.m_sAuthenticationType = value;
				this.CloseParentDocIfNeeded();
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001B0EC File Offset: 0x0001A0EC
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0001B104 File Offset: 0x0001A104
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string LogonToken
		{
			get
			{
				return this.m_sLogonToken;
			}
			set
			{
				this.m_sLogonToken = value;
				this.CloseParentDocIfNeeded();
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0001B118 File Offset: 0x0001A118
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0001B130 File Offset: 0x0001A130
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		internal ReportClientDocumentWrapper ParentDoc
		{
			get
			{
				return this.m_ParentDoc;
			}
			set
			{
				this.m_ParentDoc = value;
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001B13C File Offset: 0x0001A13C
		protected void CloseParentDocIfNeeded()
		{
			if (this.m_ParentDoc != null)
			{
				this.m_ParentDoc.CloseDocIfNeeded();
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001B16C File Offset: 0x0001A16C
		public override bool Equals(object obj)
		{
			InternalEnterpriseLogonInfo internalEnterpriseLogonInfo = obj as InternalEnterpriseLogonInfo;
			bool result;
			if (internalEnterpriseLogonInfo == null)
			{
				result = false;
			}
			else
			{
				bool flag = object.Equals(this.CmsServer, internalEnterpriseLogonInfo.CmsServer) && object.Equals(this.Username, internalEnterpriseLogonInfo.Username) && object.Equals(this.Password, internalEnterpriseLogonInfo.Password) && object.Equals(this.AuthenticationType, internalEnterpriseLogonInfo.AuthenticationType) && object.Equals(this.LogonToken, internalEnterpriseLogonInfo.LogonToken);
				result = flag;
			}
			return result;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001B1F8 File Offset: 0x0001A1F8
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001B210 File Offset: 0x0001A210
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue(InternalEnterpriseLogonInfo.TAG_APS, this.m_sApsServer);
			info.AddValue(InternalEnterpriseLogonInfo.TAG_USERNAME, this.m_sUsername);
			string value = EncryptionManager2.EncryptDataToBase64String(this.m_sPassword);
			info.AddValue(InternalEnterpriseLogonInfo.TAG_PASSWORD, value);
			info.AddValue(InternalEnterpriseLogonInfo.TAG_AUTHTYPE, this.m_sAuthenticationType);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001B270 File Offset: 0x0001A270
		public EnterpriseReport ToEnterpriseReport()
		{
			return new EnterpriseReport
			{
				CmsServer = this.CmsServer,
				Username = this.Username,
				Password = this.Password,
				AuthenticationType = this.AuthenticationType,
				LogonToken = this.LogonToken
			};
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001B2CC File Offset: 0x0001A2CC
		public static InternalEnterpriseLogonInfo FromEnterpriseReport(EnterpriseReport entRpt)
		{
			return new InternalEnterpriseLogonInfo
			{
				CmsServer = entRpt.CmsServer,
				Username = entRpt.Username,
				Password = entRpt.Password,
				AuthenticationType = entRpt.AuthenticationType,
				LogonToken = entRpt.LogonToken
			};
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001B328 File Offset: 0x0001A328
		public void SaveToViewState(Hashtable viewStateTable)
		{
			viewStateTable[InternalEnterpriseLogonInfo.TAG_APS] = this.m_sApsServer;
			viewStateTable[InternalEnterpriseLogonInfo.TAG_USERNAME] = this.m_sUsername;
			viewStateTable[InternalEnterpriseLogonInfo.TAG_PASSWORD] = this.m_sPassword;
			viewStateTable[InternalEnterpriseLogonInfo.TAG_AUTHTYPE] = this.m_sAuthenticationType;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001B380 File Offset: 0x0001A380
		public void LoadFromViewState(Hashtable viewStateTable)
		{
			if (viewStateTable != null)
			{
				this.m_sApsServer = (string)viewStateTable[InternalEnterpriseLogonInfo.TAG_APS];
				this.m_sUsername = (string)viewStateTable[InternalEnterpriseLogonInfo.TAG_USERNAME];
				this.m_sPassword = (string)viewStateTable[InternalEnterpriseLogonInfo.TAG_PASSWORD];
				this.m_sAuthenticationType = (string)viewStateTable[InternalEnterpriseLogonInfo.TAG_AUTHTYPE];
			}
		}

		// Token: 0x0400041F RID: 1055
		public static readonly string TAG_APS = "APS";

		// Token: 0x04000420 RID: 1056
		public static readonly string TAG_USERNAME = "USER";

		// Token: 0x04000421 RID: 1057
		public static readonly string TAG_PASSWORD = "PWD";

		// Token: 0x04000422 RID: 1058
		public static readonly string TAG_AUTHTYPE = "AUTH";

		// Token: 0x04000423 RID: 1059
		protected string m_sApsServer = string.Empty;

		// Token: 0x04000424 RID: 1060
		protected string m_sUsername = string.Empty;

		// Token: 0x04000425 RID: 1061
		protected string m_sPassword = string.Empty;

		// Token: 0x04000426 RID: 1062
		protected string m_sAuthenticationType = string.Empty;

		// Token: 0x04000427 RID: 1063
		protected string m_sLogonToken = string.Empty;

		// Token: 0x04000428 RID: 1064
		[CLSCompliant(false)]
		protected ReportClientDocumentWrapper m_ParentDoc = null;
	}
}
