using System;

namespace Leadtools
{
	/// <summary>Indicates whether pages are added, removed or inserted from a <see cref="T:Leadtools.RasterImage" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       For more information, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" /></remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.RasterImagePagesChangedEventArgs" />.</example>
	// Token: 0x0200026B RID: 619
	public enum RasterImagePagesChangedAction
	{
		// Token: 0x04000868 RID: 2152
		Replaced = 3,
		/// <summary>
		///       The pages being inserted.
		///       </summary>
		// Token: 0x04000869 RID: 2153
		Inserted = 2,
		/// <summary>
		///       The pages are removed.
		///       </summary>
		// Token: 0x0400086A RID: 2154
		Removed = 1,
		/// <summary>
		///       The pages being added.
		///       </summary>
		// Token: 0x0400086B RID: 2155
		Added = 0
	}
}
