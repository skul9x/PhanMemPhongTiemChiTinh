using System;

namespace System.Web.Http.Description
{
	/// <summary> Describes where the parameter come from. </summary>
	// Token: 0x0200002D RID: 45
	public enum ApiParameterSource
	{
		/// <summary>The parameter come from Uri.</summary>
		// Token: 0x0400003F RID: 63
		FromUri,
		/// <summary>The parameter come from Body.</summary>
		// Token: 0x04000040 RID: 64
		FromBody,
		/// <summary>The location is unknown.</summary>
		// Token: 0x04000041 RID: 65
		Unknown
	}
}
