using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.Enterprise;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000093 RID: 147
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class EnterpriseHelper
	{
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x0002105C File Offset: 0x0002005C
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00021070 File Offset: 0x00020070
		public static int LOGONTOKEN_VALIDMINUTES
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == 0)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00021090 File Offset: 0x00020090
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x000210A4 File Offset: 0x000200A4
		public static int LOGONTOKEN_VALIDNUMOFLOGONS
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				if (value == 0)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x000210C4 File Offset: 0x000200C4
		public int ENTERR_ITEM_NOT_FOUND_INT_COLLECTION
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000210D8 File Offset: 0x000200D8
		public string GetEnterpriseLogonToken(object enSession)
		{
			if (enSession == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x000210F8 File Offset: 0x000200F8
		[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
		public EnterpriseSession GetEnterpriseSession(object logon)
		{
			if (logon == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00021118 File Offset: 0x00020118
		public string GetURIFromInfoObject(object docID, EnterpriseSession enSession)
		{
			if (docID == null)
			{
			}
			if (enSession == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00021148 File Offset: 0x00020148
		public bool IsInfoObject(object docID)
		{
			if (docID == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00021168 File Offset: 0x00020168
		public object UpdateLatestInstance(object docID, EnterpriseSession eSession)
		{
			if (docID == null)
			{
			}
			if (eSession == null)
			{
			}
			throw new NotSupportedException();
		}
	}
}
