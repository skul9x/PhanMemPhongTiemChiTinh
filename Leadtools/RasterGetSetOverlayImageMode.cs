using System;

namespace Leadtools
{
	/// <summary>Determines how to set or retrieve the overlay <see cref="T:Leadtools.RasterImage" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>This enumeration is used for the <paramref name="mode" /> parameter for
	///       <see cref="M:Leadtools.RasterImage.GetOverlayImage(System.Int32,Leadtools.RasterGetSetOverlayImageMode)">RasterImage.GetOverlayImage</see> and
	///       <see cref="M:Leadtools.RasterImage.SetOverlayImage(System.Int32,Leadtools.RasterImage,Leadtools.RasterGetSetOverlayImageMode)">RasterImage.SetOverlayImage</see>.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.OverlayOverview">Overlay Overview</see>.</para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000235 RID: 565
	public enum RasterGetSetOverlayImageMode
	{
		/// <summary>
		///       A copy of the overlay image is retrieved/inserted from/into the overlay list.
		///       </summary>
		// Token: 0x04000666 RID: 1638
		Copy,
		/// <summary>
		///   <para>For <see cref="M:Leadtools.RasterImage.GetOverlayImage(System.Int32,Leadtools.RasterGetSetOverlayImageMode)">RasterImage.GetOverlayImage</see>, the actual overlay
		///       image is retrieved. The image is also removed from the overlay list</para>
		///   <para>For <see cref="M:Leadtools.RasterImage.SetOverlayImage(System.Int32,Leadtools.RasterImage,Leadtools.RasterGetSetOverlayImageMode)">RasterImage.SetOverlayImage</see>, the overlay image is
		///       moved into the overlay list. It will also be reset, so you cannot make changes to it.</para>
		/// </summary>
		// Token: 0x04000667 RID: 1639
		Move = 3,
		/// <summary>
		///       The actual overlay image is retrieved/inserted. No copy is made.
		///       </summary>
		// Token: 0x04000668 RID: 1640
		NoCopy = 1
	}
}
