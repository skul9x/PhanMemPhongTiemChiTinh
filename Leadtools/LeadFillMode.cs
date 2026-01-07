using System;

namespace Leadtools
{
	/// <summary>Specifies how a polygonal shape with crossing lines is filled. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The following figure describes how fill mode is used:</para>
	///   <para>
	///     <img src="FillMode.gif" />
	///   </para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.RasterImage.AddPolygonToRegion(Leadtools.RasterRegionXForm,Leadtools.RasterCollection{Leadtools.LeadPoint},Leadtools.LeadFillMode,Leadtools.RasterRegionCombineMode)" />.</example>
	// Token: 0x02000273 RID: 627
	public enum LeadFillMode
	{
		/// <summary>
		///       All pixels that are inside the resulting exterior lines are filled.
		///       </summary>
		// Token: 0x04000A4F RID: 2639
		Winding = 1,
		/// <summary>
		///       The filled area includes the area between odd-numbered and even-numbered polygon sides on each scan line.
		///       </summary>
		// Token: 0x04000A50 RID: 2640
		Alternate = 0
	}
}
