using System;

namespace Leadtools
{
	/// <summary>Controls the creation of an image region. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200022E RID: 558
	public enum RasterRegionCombineMode
	{
		/// <summary>
		///   <para>The resulting region includes only the new region. The existing region, if any, is discarded. The following example shows the result, where the ellipse is the new region and the shaded area is the resulting region.</para>
		///   <para>
		///     <img src="RasterRegionCombineMode_Set.gif" />
		///   </para>
		/// </summary>
		// Token: 0x0400063E RID: 1598
		Set = 1,
		/// <summary>
		///   <para>The resulting region includes everything in the image, except the new region. The existing region, if any, is discarded. The following example shows the result, where the ellipse is the new region and the shaded area is the resulting region.</para>
		///   <para>
		///     <img src="RasterRegionCombineMode_SetNot.gif" />
		///   </para>
		/// </summary>
		// Token: 0x0400063F RID: 1599
		SetNot = 6,
		/// <summary>
		///   <para>The resulting region includes the area inside the existing region and the area inside the new region, except for any areas where the two intersect. The following example shows the result, where the rectangle is the existing region, the ellipse is the new one, and the shaded area is the resulting region.</para>
		///   <para>
		///     <img src="RasterRegionCombineMode_Xor.gif" />
		///   </para>
		/// </summary>
		// Token: 0x04000640 RID: 1600
		Xor = 5,
		/// <summary>
		///   <para>The resulting region includes the area inside the existing region and the area inside the new region. The following example shows the result, where the rectangle is the existing region, the ellipse is the new one, and the shaded area is the resulting region.</para>
		///   <para>
		///     <img src="RasterRegionCombineMode_Or.gif" />
		///   </para>
		/// </summary>
		// Token: 0x04000641 RID: 1601
		Or = 4,
		/// <summary>
		///   <para>The resulting region includes the intersection of the area inside the existing region and the area outside the new region. The following example shows the result, where the rectangle is the existing region, the ellipse is the new one, and the shaded area is the resulting region.</para>
		///   <para>
		///     <img src="RasterRegionCombineMode_AndNotRegion.gif" />
		///   </para>
		/// </summary>
		// Token: 0x04000642 RID: 1602
		AndNotRegion = 3,
		/// <summary>
		///   <para>The resulting region includes the intersection of the area outside the existing region and the area inside the new region. The following example shows the result, where the rectangle is the existing region, the ellipse is the new one, and the shaded area is the resulting region.</para>
		///   <para>
		///     <img src="RasterRegionCombineMode_AndNotImage.gif" />
		///   </para>
		/// </summary>
		// Token: 0x04000643 RID: 1603
		AndNotImage = 2,
		/// <summary>
		///   <para>The resulting region includes only the intersection of the existing region and the new one. The following example shows the result, where the rectangles represent the existing region, the ellipse represents the new one, and the shaded area represents the resulting region.</para>
		///   <para>
		///     <img src="RasterRegionCombineMode_And.gif" />
		///   </para>
		/// </summary>
		// Token: 0x04000644 RID: 1604
		And = 0
	}
}
