using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Security.Claims
{
	// Token: 0x02000438 RID: 1080
	public static class DynamicRoleClaimProvider
	{
		// Token: 0x06002867 RID: 10343 RVA: 0x000B9BB0 File Offset: 0x000B7DB0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Use ClaimsAuthenticationManager to add claims to a ClaimsIdentity", true)]
		public static void AddDynamicRoleClaims(ClaimsIdentity claimsIdentity, IEnumerable<Claim> claims)
		{
			claimsIdentity.ExternalClaims.Add(claims);
		}
	}
}
