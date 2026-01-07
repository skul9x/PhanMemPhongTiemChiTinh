using System;

namespace Leadtools
{
	/// <summary>Indicates how to close the curve. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000275 RID: 629
	public enum RasterCurveClose
	{
		/// <summary>
		///       For n points draw (n - 1) segments. For example, for points {P0, P1, P2, P3, P4}, draw segments P0P1, P1P2, P2P3, P3P4 (but not P4P0)
		///       </summary>
		// Token: 0x04000A55 RID: 2645
		PartialClose = 2,
		/// <summary>
		///       For n points, draw (n - 3) segments. For example, for points {P0, P1, P2, P3, P4}, draw segments P1P2 and P2P3
		///       </summary>
		// Token: 0x04000A56 RID: 2646
		NoClose = 0,
		/// <summary>
		///       For n points draw (n) segments. For example, for points {P0, P1, P2, P3, P4}, draw segments P0P1, P1P2, P2P3, P3P4, P4P0
		///       </summary>
		// Token: 0x04000A57 RID: 2647
		Close
	}
}
