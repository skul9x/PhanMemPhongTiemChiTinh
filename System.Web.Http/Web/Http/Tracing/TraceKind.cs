using System;

namespace System.Web.Http.Tracing
{
	/// <summary>Specifies the kind of tracing operation.</summary>
	// Token: 0x020000CB RID: 203
	public enum TraceKind
	{
		/// <summary>Single trace, not part of a Begin/End trace pair.</summary>
		// Token: 0x0400016B RID: 363
		Trace,
		/// <summary>Trace marking the beginning of some operation.</summary>
		// Token: 0x0400016C RID: 364
		Begin,
		/// <summary>Trace marking the end of some operation.</summary>
		// Token: 0x0400016D RID: 365
		End
	}
}
