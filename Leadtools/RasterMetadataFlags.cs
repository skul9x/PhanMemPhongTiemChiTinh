using System;

namespace Leadtools
{
	/// <summary>Indicates the type of metadata. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000234 RID: 564
	[Flags]
	public enum RasterMetadataFlags
	{
		/// <summary>
		///       All (Comments, Tags, Markers and GeoKeys)
		///       </summary>
		// Token: 0x0400065F RID: 1631
		All = 15,
		/// <summary>
		///       GeoKeys
		///       </summary>
		// Token: 0x04000660 RID: 1632
		GeoKeys = 8,
		/// <summary>
		///       Markers
		///       </summary>
		// Token: 0x04000661 RID: 1633
		Markers = 4,
		/// <summary>
		///       Tags
		///       </summary>
		// Token: 0x04000662 RID: 1634
		Tags = 2,
		/// <summary>
		///       Comments
		///       </summary>
		// Token: 0x04000663 RID: 1635
		Comments = 1,
		/// <summary>
		///       None
		///       </summary>
		// Token: 0x04000664 RID: 1636
		None = 0
	}
}
