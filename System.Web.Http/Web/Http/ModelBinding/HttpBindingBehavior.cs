using System;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Enumerates the behavior of the HTTP binding.</summary>
	// Token: 0x020000B0 RID: 176
	public enum HttpBindingBehavior
	{
		/// <summary>The optional binding behavior</summary>
		// Token: 0x0400013A RID: 314
		Optional,
		/// <summary>Never use HTTP binding.</summary>
		// Token: 0x0400013B RID: 315
		Never,
		/// <summary>HTTP binding is required.</summary>
		// Token: 0x0400013C RID: 316
		Required
	}
}
