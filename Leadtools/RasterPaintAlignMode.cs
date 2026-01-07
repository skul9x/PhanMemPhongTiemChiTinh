using System;

namespace Leadtools
{
	/// <summary>Determines how to align the image in the destination rectangle. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       Used by the the <see cref="M:Leadtools.RasterImage.CalculatePaintModeRectangle(System.Int32,System.Int32,Leadtools.LeadRect,Leadtools.RasterPaintSizeMode,Leadtools.RasterPaintAlignMode,Leadtools.RasterPaintAlignMode)">RasterImage.CalculatePaintModeRectangle</see> method to
	///       determines how to align the image in the destination rectangle.
	///       </remarks>
	/// <noexample />
	// Token: 0x02000239 RID: 569
	public enum RasterPaintAlignMode
	{
		/// <summary>
		///       Align the image to the right (if this is the horizontal alignment) or bottom (if this is the vertical alignment) of the destination rectangle.
		///       </summary>
		// Token: 0x0400067D RID: 1661
		Far = 3,
		/// <summary>
		///       Center the image in the middle of the destination rectangle.
		///       </summary>
		// Token: 0x0400067E RID: 1662
		CenterAlways = 2,
		/// <summary>
		///       Center the image in the middle of the destination rectangle. If the image size is greater than the destination rectangle size then do not center the image.
		///       </summary>
		// Token: 0x0400067F RID: 1663
		Center = 1,
		/// <summary>
		///       Align the image to the left (if this is the horizontal alignment) or top (if this is the vertical alignment) of the destination rectangle.
		///       </summary>
		// Token: 0x04000680 RID: 1664
		Near = 0
	}
}
