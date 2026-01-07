using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the order of progression. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
	// Token: 0x02000280 RID: 640
	public enum CodecsJpeg2000ProgressionsOrder
	{
		/// <summary>
		///       Color-axis order.  Image starts out gray. Color is added as more data is decoded. Image data stored
		///       by color channel, starting with channely Y, then U, then V. If the transform to YUV option
		///       is used, the lowest decompressed image level for RGB is grayscale. Otherwise, the output is only the red
		///       channel.
		///       </summary>
		// Token: 0x040008B1 RID: 2225
		ComponentPositionResolutionLayer = 4,
		/// <summary>
		///       Position–axis order. Image starts out as a series of blocks starting from the top left corner. Additional
		///       portions of the image become visible as more data is decoded. Image data stored by spatial location.
		///       </summary>
		// Token: 0x040008B2 RID: 2226
		PositionComponentResolutionLayer = 3,
		/// <summary>
		///       Resolution-axis order. Image starts out small and becomves larger as additional data is decoded. 
		///       Higher compression ratios achieved by leaving lower resolutions 
		///       in the file.
		///       </summary>
		// Token: 0x040008B3 RID: 2227
		ResolutionPositionComponentLayer = 2,
		/// <summary>
		///       Resolution-axis order. Image starts out small and becomes larger as additional data is decoded.
		///       Higher compression ratios achieved by leaving lower resolutions in the file.
		///       </summary>
		// Token: 0x040008B4 RID: 2228
		ResolutionLayerComponentPosition = 1,
		/// <summary>
		///       Quality–axis order. Image starts out blurry and becomes clearer and more detailed
		///       as additional data is decoded.
		///       </summary>
		// Token: 0x040008B5 RID: 2229
		LayerResolutionComponentPosition = 0
	}
}
