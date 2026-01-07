using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Flags for the <see cref="P:Leadtools.ImageProcessing.ScrambleCommand.Flags">ScrambleCommand.Flags</see> property. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020002C9 RID: 713
	[Flags]
	public enum ScrambleCommandFlags
	{
		/// <summary>
		///       Default.
		///       </summary>
		// Token: 0x04000B4C RID: 2892
		None = 0,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B4D RID: 2893
		Reserved9 = 512,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B4E RID: 2894
		Reserved8 = 256,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B4F RID: 2895
		Reserved7 = 128,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B50 RID: 2896
		Reserved6 = 64,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B51 RID: 2897
		Reserved5 = 32,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B52 RID: 2898
		Reserved4 = 16,
		/// <summary>
		///       Reserved.
		///       </summary>
		// Token: 0x04000B53 RID: 2899
		Reserved3 = 8,
		/// <summary>
		///       Decrypts the area (the reverse of an encrypt).
		///       </summary>
		// Token: 0x04000B54 RID: 2900
		Decrypt = 2,
		/// <summary>
		///       Encrypts the area (the reverse of a decrypt).
		///       </summary>
		// Token: 0x04000B55 RID: 2901
		Encrypt = 1,
		/// <summary>
		///       Restricts the encrypt/decrypt to the intersection of the area and the 'image' dimensions.
		///       </summary>
		// Token: 0x04000B56 RID: 2902
		Intersect = 4
	}
}
