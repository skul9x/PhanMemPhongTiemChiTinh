using System;
using System.Security;
using System.Security.Permissions;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000004 RID: 4
	public class DummyPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002B36 File Offset: 0x00001B36
		public DummyPermissionAttribute(SecurityAction action) : base(action)
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002B44 File Offset: 0x00001B44
		public override IPermission CreatePermission()
		{
			return new SecurityPermission(PermissionState.None);
		}
	}
}
