using System;

namespace System.Web.Http.Tracing
{
	/// <summary>Specifies an enumeration of tracing level.</summary>
	// Token: 0x020000CC RID: 204
	public enum TraceLevel
	{
		/// <summary>Tracing is disabled.</summary>
		// Token: 0x0400016F RID: 367
		Off,
		/// <summary>Trace level for debugging traces.</summary>
		// Token: 0x04000170 RID: 368
		Debug,
		/// <summary>Trace level for informational traces.</summary>
		// Token: 0x04000171 RID: 369
		Info,
		/// <summary>Trace level for warning traces.</summary>
		// Token: 0x04000172 RID: 370
		Warn,
		/// <summary>Trace level for error traces.</summary>
		// Token: 0x04000173 RID: 371
		Error,
		/// <summary>Trace level for fatal traces.</summary>
		// Token: 0x04000174 RID: 372
		Fatal
	}
}
