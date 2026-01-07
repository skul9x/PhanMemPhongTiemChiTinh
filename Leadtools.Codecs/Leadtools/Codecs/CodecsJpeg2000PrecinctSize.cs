using System;

namespace Leadtools.Codecs
{
	/// <summary>Values to specify the size of JPEG 2000 compressed packets, provides a mean of
	///       random access into a JPEG 2000 compressed stream. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///           Precincts are rectangular regions in the wavelet domain, within a given resolution
	///           level and image component that represent a spatial region on the image. They are
	///           used for limiting the size of JPEG 2000 compressed packets and to provide a means
	///           of random access into a JPEG 2000 compressed stream. For this reason, they should
	///           be used for interactive transfer of JPEG 2000 files as in JPIP applications. In
	///           general, dividing the image into precincts is better than tiling it. So it is
	///           recommended that users compress the image as one tile and use precincts to divide
	///           the spatial region. This will give better compression ratios and image quality. 
	///           <para>Using smaller precinct dimensions provides finer access to the compressed
	///           stream yet increases the compressed stream size. It is recommended to use
	///           HierarchicalOne128 and no tiling to generate JPEG 2000 files for any
	///           purpose.</para></remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
	// Token: 0x02000282 RID: 642
	public enum CodecsJpeg2000PrecinctSize
	{
		/// <summary>
		///       A precinct size of [X by X] will be applied to the first and second (smallest) reolutions
		///       of the image. The third and fourth resolution precinct dimensions would be [2X by 2X] and so on.
		///       So if the JPEG 2000 file has five levels and HierarchicalTwo512 is used, the precinct
		///       dimensions will be as follows:
		///       <list type="bullet"><item><description>
		///       [512x512] level 1
		///       </description></item><item><description>
		///       [512x512] level 2 
		///       </description></item><item><description>
		///       [1024x1024] level 3
		///       </description></item><item><description>
		///       [1024x1024] level 4
		///       </description></item><item><description>
		///       [2048x2048] level 5
		///       </description></item></list></summary>
		// Token: 0x040008BA RID: 2234
		HierarchicalTwo512 = 14,
		/// <summary>
		///       A precinct size of [X by X] will be applied to the first and second (smallest) reolutions
		///       of the image. The third and fourth resolution precinct dimensions would be [2X by 2X] and so on.
		///       So if the JPEG 2000 file has five levels and HierarchicalTwo256 is used, the precinct
		///       dimensions will be as follows:
		///       <list type="bullet"><item><description>
		///       [256x256] level 1
		///       </description></item><item><description>
		///       [256x256] level 2 
		///       </description></item><item><description>
		///       [512x512] level 3
		///       </description></item><item><description>
		///       [512x512] level 4
		///       </description></item><item><description>
		///       [1024x1024] level 5
		///       </description></item></list></summary>
		// Token: 0x040008BB RID: 2235
		HierarchicalTwo256 = 13,
		/// <summary>
		///       A precinct size of [X by X] will be applied to the first and second (smallest) reolutions
		///       of the image. The third and fourth resolution precinct dimensions would be [2X by 2X] and so on.
		///       So if the JPEG 2000 file has five levels and HierarchicalTwo128 is used, the precinct
		///       dimensions will be as follows:
		///       <list type="bullet"><item><description>
		///       [128x128] level 1
		///       </description></item><item><description>
		///       [128x128] level 2 
		///       </description></item><item><description>
		///       [256x256] level 3
		///       </description></item><item><description>
		///       [256x256] level 4
		///       </description></item><item><description>
		///       [512x512] level 5
		///       </description></item></list></summary>
		// Token: 0x040008BC RID: 2236
		HierarchicalTwo128 = 12,
		/// <summary>
		///       A precinct size of [X by X] will be applied to the first and second (smallest) reolutions
		///       of the image. The third and fourth resolution precinct dimensions would be [2X by 2X] and so on.
		///       So if the JPEG 2000 file has five levels and HierarchicalTwo64 is used, the precinct
		///       dimensions will be as follows:
		///       <list type="bullet"><item><description>
		///       [64x64] level 1
		///       </description></item><item><description>
		///       [64x64] level 2 
		///       </description></item><item><description>
		///       [128x128] level 3
		///       </description></item><item><description>
		///       [128x128] level 4
		///       </description></item><item><description>
		///       [256x256] level 5
		///       </description></item></list></summary>
		// Token: 0x040008BD RID: 2237
		HierarchicalTwo64 = 11,
		/// <summary>
		///       A precinct size of [X by X] will be applied to the first(smallest) resolution of the image. The second 
		///       resolution precinct dimension would be [2X by 2X]. The third resolution precinct dimension would be [4X by 4X] and so on. 
		///       If the JPEG 2000 file has five levels and HierarchicalOne512 is used, the precinct dimensions will be as follows:
		///       <list type="bullet"><item><description>
		///       [512x512] level 1
		///       </description></item><item><description>
		///       [1024x1024 level 2 
		///       </description></item><item><description>
		///       [2048x2048] level 3
		///       </description></item><item><description>
		///       [4096x4096]level 4
		///       </description></item><item><description>
		///       [8192x8192] level 5
		///       </description></item></list></summary>
		// Token: 0x040008BE RID: 2238
		HierarchicalOne512 = 10,
		/// <summary>
		///       A precinct size of [X by X] will be applied to the first(smallest) resolution of the image. The second 
		///       resolution precinct dimension would be [2X by 2X]. The third resolution precinct dimension would be [4X by 4X] and so on. 
		///       If the JPEG 2000 file has five levels and HierarchicalOne256 is used, the precinct dimensions will be as follows:
		///       <list type="bullet"><item><description>
		///       [256x256] level 1
		///       </description></item><item><description>
		///       [512x512] level 2 
		///       </description></item><item><description>
		///       [1024x1024] level 3
		///       </description></item><item><description>
		///       [2048x2048] level 4
		///       </description></item><item><description>
		///       [4096x4096] level 5
		///       </description></item></list></summary>
		// Token: 0x040008BF RID: 2239
		HierarchicalOne256 = 9,
		/// <summary>
		///       A precinct size of [X by X] will be applied to the first(smallest) resolution of the image. The second 
		///       resolution precinct dimension would be [2X by 2X]. The third resolution precinct dimension would be [4X by 4X] and so on. 
		///       If the JPEG 2000 file has five levels and HierarchicalOne128 is used, the precinct dimensions will be as follows:
		///       <list type="bullet"><item><description>
		///       [128x128] level 1
		///       </description></item><item><description>
		///       [256x256]level 2 
		///       </description></item><item><description>
		///       [512x512]level 3
		///       </description></item><item><description>
		///       [1024x1024] level 4
		///       </description></item><item><description>
		///       [2048x2048] level 5
		///       </description></item></list></summary>
		// Token: 0x040008C0 RID: 2240
		HierarchicalOne128 = 8,
		/// <summary>
		///       A precinct size of [X by X] will be applied to the first(smallest) resolution of the image. The second 
		///       resolution precinct dimension would be [2X by 2X]. The third resolution precinct dimension would be [4X by 4X] and so on. 
		///       If the JPEG 2000 file has five levels and HierarchicalOne64 is used, the precinct dimensions will be as follows:
		///       <list type="bullet"><item><description>
		///       [64x64] level 1
		///       </description></item><item><description>
		///       [128x128] level 2 
		///       </description></item><item><description>
		///       [256x256] level 3
		///       </description></item><item><description>
		///       [512x512] level 4
		///       </description></item><item><description>
		///       [1024x1024] level 5
		///       </description></item></list></summary>
		// Token: 0x040008C1 RID: 2241
		HierarchicalOne64 = 7,
		/// <summary>
		///       For all resolution levels, a precinct dimension of [2048x2048] will be applied.
		///       </summary>
		// Token: 0x040008C2 RID: 2242
		Uniform2048 = 6,
		/// <summary>
		///       For all resolution levels, a precinct dimension of [1024x1024] will be applied.
		///       </summary>
		// Token: 0x040008C3 RID: 2243
		Uniform1024 = 5,
		/// <summary>
		///       For all resolution levels, a precinct dimension of [512x512] will be applied.
		///       </summary>
		// Token: 0x040008C4 RID: 2244
		Uniform512 = 4,
		/// <summary>
		///       For all resolution levels, a precinct dimension of [256x256] will be applied.
		///       </summary>
		// Token: 0x040008C5 RID: 2245
		Uniform256 = 3,
		/// <summary>
		///       For all resolution levels, a precinct dimension of [128x128] will be applied.
		///       </summary>
		// Token: 0x040008C6 RID: 2246
		Uniform128 = 2,
		/// <summary>
		///       For all resolution levels, a precinct dimension of [64x64] will be applied.
		///       </summary>
		// Token: 0x040008C7 RID: 2247
		Uniform64 = 1,
		/// <summary>
		///       No precinct is used, size is infinite.
		///       </summary>
		// Token: 0x040008C8 RID: 2248
		Full = 0
	}
}
