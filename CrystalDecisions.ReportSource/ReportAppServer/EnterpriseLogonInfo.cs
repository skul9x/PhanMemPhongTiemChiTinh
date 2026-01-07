using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Security.Permissions;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000019 RID: 25
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[Serializable]
	public class EnterpriseLogonInfo : ISerializable
	{
		// Token: 0x0600015C RID: 348 RVA: 0x00006F30 File Offset: 0x00005F30
		public EnterpriseLogonInfo()
		{
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00006F84 File Offset: 0x00005F84
		internal EnterpriseLogonInfo(EnterpriseLogonInfo entLogonInfo)
		{
			if (entLogonInfo == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006FEC File Offset: 0x00005FEC
		public EnterpriseLogonInfo(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
			}
			context.GetType();
			throw new NotSupportedException();
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00007060 File Offset: 0x00006060
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00007074 File Offset: 0x00006074
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public string ApsServer
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == null)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00007094 File Offset: 0x00006094
		// (set) Token: 0x06000162 RID: 354 RVA: 0x000070A8 File Offset: 0x000060A8
		[Category("Data")]
		[Browsable(true)]
		[ReportSourceSysDescription("IDS_ENTRPT_APSSERVER")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public string CmsServer
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == null)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000163 RID: 355 RVA: 0x000070C8 File Offset: 0x000060C8
		// (set) Token: 0x06000164 RID: 356 RVA: 0x000070DC File Offset: 0x000060DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[ReportSourceSysDescription("IDS_ENTRPT_USERNAME")]
		[Browsable(true)]
		[Category("Data")]
		public string Username
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == null)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000165 RID: 357 RVA: 0x000070FC File Offset: 0x000060FC
		// (set) Token: 0x06000166 RID: 358 RVA: 0x00007110 File Offset: 0x00006110
		[Browsable(true)]
		[ReportSourceSysDescription("IDS_ENTRPT_PASSWORD")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Data")]
		public string Password
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == null)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00007130 File Offset: 0x00006130
		// (set) Token: 0x06000168 RID: 360 RVA: 0x00007144 File Offset: 0x00006144
		[ReportSourceSysDescription("IDS_ENTRPT_AUTHTYPE")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Data")]
		[Browsable(true)]
		public string AuthenticationType
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == null)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00007164 File Offset: 0x00006164
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00007178 File Offset: 0x00006178
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string LogonToken
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == null)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00007198 File Offset: 0x00006198
		protected void CloseParentDocIfNeeded()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000071A0 File Offset: 0x000061A0
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000071C0 File Offset: 0x000061C0
		public override int GetHashCode()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000071D4 File Offset: 0x000061D4
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
			}
			context.GetType();
			throw new NotSupportedException();
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007200 File Offset: 0x00006200
		public EnterpriseReport ToEnterpriseReport()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00007214 File Offset: 0x00006214
		public static EnterpriseLogonInfo FromEnterpriseReport(EnterpriseReport entRpt)
		{
			if (entRpt == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00007234 File Offset: 0x00006234
		public void SaveToViewState(Hashtable viewStateTable)
		{
			if (viewStateTable == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00007254 File Offset: 0x00006254
		public void LoadFromViewState(Hashtable viewStateTable)
		{
			if (viewStateTable == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x04000060 RID: 96
		public static readonly string TAG_APS = "APS";

		// Token: 0x04000061 RID: 97
		public static readonly string TAG_USERNAME = "USER";

		// Token: 0x04000062 RID: 98
		public static readonly string TAG_PASSWORD = "PWD";

		// Token: 0x04000063 RID: 99
		public static readonly string TAG_AUTHTYPE = "AUTH";

		// Token: 0x04000064 RID: 100
		protected string m_sApsServer = string.Empty;

		// Token: 0x04000065 RID: 101
		protected string m_sUsername = string.Empty;

		// Token: 0x04000066 RID: 102
		protected string m_sPassword = string.Empty;

		// Token: 0x04000067 RID: 103
		protected string m_sAuthenticationType = string.Empty;

		// Token: 0x04000068 RID: 104
		protected string m_sLogonToken = string.Empty;

		// Token: 0x04000069 RID: 105
		protected EnterpriseReportDocument m_ParentDoc = null;
	}
}
