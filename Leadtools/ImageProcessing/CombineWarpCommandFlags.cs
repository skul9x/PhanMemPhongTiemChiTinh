using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Flags for the <see cref="P:Leadtools.ImageProcessing.CombineWarpCommand.Flags">CombineWarpCommand.Flags</see> property. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020002BA RID: 698
	[Flags]
	public enum CombineWarpCommandFlags
	{
		/// <summary>
		///       Default (No interpolation).
		///       </summary>
		// Token: 0x04000B28 RID: 2856
		None = 0,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B29 RID: 2857
		Reserved9 = 512,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B2A RID: 2858
		Reserved8 = 256,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B2B RID: 2859
		Reserved7 = 128,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B2C RID: 2860
		Reserved6 = 64,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B2D RID: 2861
		Reserved5 = 32,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B2E RID: 2862
		Reserved4 = 16,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B2F RID: 2863
		Reserved3 = 8,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B30 RID: 2864
		Reserved2 = 4,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B31 RID: 2865
		Reserved1 = 2,
		/// <summary>
		///       Bilinear interpolation. This value is only valid if the bits per pixel of the image is 1-bit, 
		///       8-bit grayscale, 12-bit without a lookup table, 16-bit without a lookup table, 24, 32, 48, or 64.
		///       </summary>
		// Token: 0x04000B32 RID: 2866
		Bilinear = 1
	}
}
