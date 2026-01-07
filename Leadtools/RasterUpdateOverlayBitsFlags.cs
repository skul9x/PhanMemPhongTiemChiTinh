using System;

namespace Leadtools
{
	/// <summary>Determines whether the main image or the overlay image should be updated. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000236 RID: 566
	[Flags]
	public enum RasterUpdateOverlayBitsFlags
	{
		/// <summary>
		///       Clears the bits from the bitplane associated with the overlay that are not contained in the overlay image
		///       (use only in combination with <strong>FromOverlay</strong>)
		///       </summary>
		// Token: 0x0400066A RID: 1642
		Clear = 4,
		/// <summary>
		///       Update the overlay image with the bits from the corresponding bit plane of the main image. Can be or-ed with <strong>Clear</strong></summary>
		// Token: 0x0400066B RID: 1643
		FromImage = 2,
		/// <summary>
		///       Update the main image bits for the corresponding bitplane using the data from the overlay image.
		///       </summary>
		// Token: 0x0400066C RID: 1644
		FromOverlay = 1,
		/// <summary>
		///       No action.
		///       </summary>
		// Token: 0x0400066D RID: 1645
		None = 0
	}
}
