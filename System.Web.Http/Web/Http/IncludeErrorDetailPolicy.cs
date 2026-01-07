using System;

namespace System.Web.Http
{
	/// <summary>Specifies whether error details, such as exception messages and stack traces, should be included in error messages.</summary>
	// Token: 0x0200002F RID: 47
	public enum IncludeErrorDetailPolicy
	{
		/// <summary>Use the default behavior for the host environment. For ASP.NET hosting, use the value from the customErrors element in the Web.config file. For self-hosting, use the value <see cref="F:System.Web.Http.IncludeErrorDetailPolicy.LocalOnly" />.</summary>
		// Token: 0x04000043 RID: 67
		Default,
		/// <summary>Only include error details when responding to a local request. </summary>
		// Token: 0x04000044 RID: 68
		LocalOnly,
		/// <summary>Always include error details.</summary>
		// Token: 0x04000045 RID: 69
		Always,
		/// <summary>Never include error details. </summary>
		// Token: 0x04000046 RID: 70
		Never
	}
}
