using System;

namespace Leadtools
{
	/// <summary>Determines how to fit the image in the destination rectangle. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       Used by the the <see cref="M:Leadtools.RasterImage.CalculatePaintModeRectangle(System.Int32,System.Int32,Leadtools.LeadRect,Leadtools.RasterPaintSizeMode,Leadtools.RasterPaintAlignMode,Leadtools.RasterPaintAlignMode)">RasterImage.CalculatePaintModeRectangle</see> method to
	///       determines how to fit the image in the destination rectangle.
	///       </remarks>
	/// <noexample />
	// Token: 0x02000238 RID: 568
	public enum RasterPaintSizeMode
	{
		// Token: 0x04000676 RID: 1654
		FitHeight = 5,
		/// <summary>
		///       Fit the image to fill the destination rectangle.  Aspect ratio might not be maintained.
		///       </summary>
		// Token: 0x04000677 RID: 1655
		Stretch = 4,
		/// <summary>
		///       Fit the image width to be the size of the width of the destination rectangle while maintaining the aspect ratio
		///       </summary>
		// Token: 0x04000678 RID: 1656
		FitWidth = 3,
		/// <summary>
		///       Always fit the image into the destination rectangle while maintaining the aspect ratio even if the image size is smaller than the destination rectangle
		///       </summary>
		// Token: 0x04000679 RID: 1657
		FitAlways = 2,
		/// <summary>
		///       Fit the image into the destination rectangle while maintaining the aspect ratio.  If the image size is smaller than the destination rectangle, no resizing is done
		///       </summary>
		// Token: 0x0400067A RID: 1658
		Fit = 1,
		/// <summary>
		///       Normal, no sizing
		///       </summary>
		// Token: 0x0400067B RID: 1659
		Normal = 0
	}
}
