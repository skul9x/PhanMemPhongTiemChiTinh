using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the view to use when loading ANZ (Analyze) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///       For more information and an example, refer to <see cref="T:Leadtools.Codecs.CodecsAnzOptions" />.
	///       </remarks>
	/// <noexample />
	// Token: 0x02000242 RID: 578
	public enum CodecsAnzView
	{
		/// <summary>
		///       View is from front
		///       </summary>
		// Token: 0x04000841 RID: 2113
		Coronal = 2,
		/// <summary>
		///       View is from right side
		///       </summary>
		// Token: 0x04000842 RID: 2114
		Sagittal = 1,
		/// <summary>
		///       View is from underneath
		///       </summary>
		// Token: 0x04000843 RID: 2115
		Transverse = 0
	}
}
