using System;

namespace Leadtools
{
	/// <summary>Determines which attributes are to be retrieved or changed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>This enumeration is used with the <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.GetOverlayAttributes</see>
	///       and the <see cref="M:Leadtools.RasterImage.GetOverlayAttributes(System.Int32,Leadtools.RasterGetSetOverlayAttributesFlags)">RasterImage.UpdateOverlayAttributes</see> methods.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000237 RID: 567
	[Flags]
	public enum RasterGetSetOverlayAttributesFlags
	{
		/// <summary>
		///       The flags should be retrieved/changed.
		///       <para>The following properties should be retrieved/changed:</para><list type="bullet"><item><description><see cref="P:Leadtools.RasterOverlayAttributes.AutoPaint">RasterOverlayAttributes.AutoPaint</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.AutoProcess">RasterOverlayAttributes.AutoProcess</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.UseBitPlane">RasterOverlayAttributes.UseBitPlane</see></description></item></list></summary>
		// Token: 0x0400066F RID: 1647
		Flags = 4,
		/// <summary>
		///       The color should be retrieved/changed.
		///       <see cref="P:Leadtools.RasterOverlayAttributes.Color">RasterOverlayAttributes.Color</see> contains/will be updated with the
		///       new color.
		///       </summary>
		// Token: 0x04000670 RID: 1648
		Color = 2,
		/// <summary>
		///       The top-left position should be retrieved/changed. <see cref="P:Leadtools.RasterOverlayAttributes.Origin">RasterOverlayAttributes.Origin</see> contains/will be updated with the new top-left offset.
		///       </summary>
		// Token: 0x04000671 RID: 1649
		Origin = 1,
		/// <summary>
		///       The DICOM-related attributes should be retrieved/changed.
		///       <para>The following properties should be retrieved/changed:</para><list type="bullet"><item><description><see cref="P:Leadtools.RasterOverlayAttributes.Rows">RasterOverlayAttributes.Rows</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.Columns">RasterOverlayAttributes.Columns</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.Type">RasterOverlayAttributes.Type</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.BitsAllocated">RasterOverlayAttributes.BitsAllocated</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.Description">RasterOverlayAttributes.Description</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.Subtype">RasterOverlayAttributes.Subtype</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.Label">RasterOverlayAttributes.Label</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.RoiArea">RasterOverlayAttributes.RoiArea</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.RoiMean">RasterOverlayAttributes.RoiMean</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.RoiStandardDeviation">RasterOverlayAttributes.ROIStandardDeviation</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.FramesInOverlay">RasterOverlayAttributes.FramesInOverlay</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.ImageFrameOrigin">RasterOverlayAttributes.ImageFrameOrigin</see></description></item><item><description><see cref="P:Leadtools.RasterOverlayAttributes.ActivationLayer">RasterOverlayAttributes.ActivationLayer</see></description></item></list></summary>
		// Token: 0x04000672 RID: 1650
		Dicom = 16,
		/// <summary>
		///       The corresponding bitplane position should be retrieved/changed.
		///       <see cref="P:Leadtools.RasterOverlayAttributes.BitPosition">RasterOverlayAttributes.BitPosition</see> contains/will be updated with the
		///       new bitplane index.
		///       </summary>
		// Token: 0x04000673 RID: 1651
		BitIndex = 8,
		/// <summary>
		///       No action.
		///       </summary>
		// Token: 0x04000674 RID: 1652
		None = 0
	}
}
