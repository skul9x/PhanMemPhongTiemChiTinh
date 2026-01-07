using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the pre-defined quality factor for saving LEAD CMP compressed images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.CompressionUsingLEADandJPEGFormats">Compression Using LEAD and JPEG Formats</seealso>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200027E RID: 638
	public enum CodecsCmpQualityFactorPredefined
	{
		/// <summary>
		///   <para>Custom Quality Factor.</para>
		/// </summary>
		// Token: 0x040008A1 RID: 2209
		Custom = -10,
		/// <summary>
		///   <para>Maximum compression</para>
		///   <para>This option gives maximum compression. It is equivalent to a Q factor of 255.</para>
		/// </summary>
		// Token: 0x040008A2 RID: 2210
		MaximumCompression,
		/// <summary>
		///   <para>Maximum compression keeping quality</para>
		///   <para>This option provides maximum compression while maintaining as high as possible image quality.</para>
		/// </summary>
		// Token: 0x040008A3 RID: 2211
		MaximumQuality,
		/// <summary>
		///   <para>Size more important than quality (less tiling)</para>
		///   <para>This option produces less tiling in the image than the previous options. However, it may distort some text or straight lines. It is a good option for image database applications.</para>
		/// </summary>
		// Token: 0x040008A4 RID: 2212
		LessTiling,
		/// <summary>
		///   <para>Size more important that quality (sharp)</para>
		///   <para>This option is recommended for images that have sharp edges. For example, an image that has a text overlay or an image with many straight lines. While it creates a larger file than the next option, it retains better edges.</para>
		/// </summary>
		// Token: 0x040008A5 RID: 2213
		Sharp,
		/// <summary>
		///   <para>Quality and size equally important</para>
		///   <para>This option provides the highest compression while maintaining good image quality. Try this option first, then move up or down the list accordingly to obtain acceptable compression size and image quality.</para>
		/// </summary>
		// Token: 0x040008A6 RID: 2214
		QualityAndSize,
		/// <summary>
		///   <para>Quality more important than size</para>
		///   <para>While more colors are removed, most of them are colors or shades that are close to one another. The compressed image will appear very much like the original image. It will take some study to see the difference.</para>
		/// </summary>
		// Token: 0x040008A7 RID: 2215
		Quality,
		/// <summary>
		///   <para>Quality far more important than size</para>
		///   <para>This option removes colors not noticed by the human eye. Most viewers cannot tell the difference between an image compressed at this level and the original image.</para>
		/// </summary>
		// Token: 0x040008A8 RID: 2216
		SuperQuality,
		/// <summary>
		///   <para>Perfect quality 2</para>
		///   <para>This will produce a smaller file size than PQ1 while maintaining similar quality.</para>
		/// </summary>
		// Token: 0x040008A9 RID: 2217
		PerfectQuality2,
		/// <summary>
		///   <para>Perfect quality 1</para>
		///   <para>This option compresses all colors of a 24-bit file and maintains the quality of the original image at a smaller file size. As the name suggests, there is no visual loss of color at this setting.</para>
		/// </summary>
		// Token: 0x040008AA RID: 2218
		PerfectQuality1
	}
}
