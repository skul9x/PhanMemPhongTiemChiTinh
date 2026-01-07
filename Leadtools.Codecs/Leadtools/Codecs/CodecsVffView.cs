using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the view to use when loading VFF (Sun TAAC Bitmap) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///       For more information and an example, refer to <see cref="T:Leadtools.Codecs.CodecsVffOptions" />.
	///       </remarks>
	/// <noexample />
	// Token: 0x02000284 RID: 644
	public enum CodecsVffView
	{
		/// <summary>
		///       Right to left along the Y-Axis
		///       </summary>
		// Token: 0x040008CE RID: 2254
		RightToLeft = 3,
		/// <summary>
		///       Rear to front along the Z-Axis
		///       </summary>
		// Token: 0x040008CF RID: 2255
		RearToFront = 5,
		/// <summary>
		///       Front to rear along the Z-Axis
		///       </summary>
		// Token: 0x040008D0 RID: 2256
		FrontToRear = 4,
		/// <summary>
		///       Left to right along the Y-Axis
		///       </summary>
		// Token: 0x040008D1 RID: 2257
		LeftToRight = 2,
		/// <summary>
		///       Down to up along the X-Axis
		///       </summary>
		// Token: 0x040008D2 RID: 2258
		DownToUp = 1,
		/// <summary>
		///       Up to down along the X-Axis
		///       </summary>
		// Token: 0x040008D3 RID: 2259
		UpToDown = 0
	}
}
