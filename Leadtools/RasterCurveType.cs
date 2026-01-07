using System;

namespace Leadtools
{
	/// <summary>Indicates the type of curve that is being defined. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000274 RID: 628
	public enum RasterCurveType
	{
		/// <summary>
		///       A smooth curve that goes through all of the points. In this case, there must be at least three points.
		///       </summary>
		// Token: 0x04000A52 RID: 2642
		Standard = 1,
		/// <summary>
		///       A series of Bezier curves that use the points as control points. In this case, the number of points must be 3n + 1,
		///       where n &gt;= 1. For example, number of points can be 4, 7, 10, 13, and so on. The first four points define the first Bezier curve,
		///       and each subsequent group of three points defines the next Bezier curve, using the last point of the previous Bezier curve as the
		///       starting point.
		///       </summary>
		// Token: 0x04000A53 RID: 2643
		Bezier = 0
	}
}
