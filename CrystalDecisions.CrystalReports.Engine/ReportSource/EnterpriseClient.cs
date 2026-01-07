using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.Enterprise;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000092 RID: 146
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	public class EnterpriseClient
	{
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00020F40 File Offset: 0x0001FF40
		public static string ASSEMBLYNAME_FRAMEWORK
		{
			get
			{
				return EnterpriseClient.m_ASSEMBLYNAME_FRAMEWORK;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00020F58 File Offset: 0x0001FF58
		public static string ASSEMBLYNAME_INFOSTORE
		{
			get
			{
				return EnterpriseClient.m_ASSEMBLYNAME_INFOSTORE;
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00020F70 File Offset: 0x0001FF70
		[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
		public static bool IsEnterpriseInstalled()
		{
			return false;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00020F84 File Offset: 0x0001FF84
		public static object LoginToEnterprise(object obj)
		{
			if (obj == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00020FA4 File Offset: 0x0001FFA4
		public static EnterpriseSession Login(EnterpriseReport entRptLoc)
		{
			if (entRptLoc == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00020FC4 File Offset: 0x0001FFC4
		protected static EnterpriseSession LogonAndGetToken(string server, string username, string password, string authenticationType, out string rLogonToken)
		{
			if (server == null)
			{
			}
			if (username == null)
			{
			}
			if (password == null)
			{
			}
			if (authenticationType == null)
			{
			}
			rLogonToken = null;
			throw new NotSupportedException();
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00021010 File Offset: 0x00020010
		protected static EnterpriseSession LogonWithToken(string server, string logonToken)
		{
			if (server == null)
			{
			}
			if (logonToken == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x0400046D RID: 1133
		private static readonly string m_ASSEMBLYNAME_FRAMEWORK = "CrystalDecisions.Enterprise.Framework, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304";

		// Token: 0x0400046E RID: 1134
		private static readonly string m_ASSEMBLYNAME_INFOSTORE = "CrystalDecisions.Enterprise.InfoStore, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304";
	}
}
