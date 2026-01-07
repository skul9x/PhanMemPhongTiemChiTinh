using System;

namespace Leadtools
{
	/// <summary>Indicates which members of the <see cref="T:Leadtools.RasterImageMemoryInformation" /> structure are valid. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200026C RID: 620
	[Flags]
	public enum RasterImageInformationFlags
	{
		/// <summary>
		///       None.
		///       </summary>
		// Token: 0x0400086D RID: 2157
		None = 0,
		/// <summary>
		///   <see cref="P:Leadtools.RasterImageMemoryInformation.MemoryFlags" /> property is valid
		///       </summary>
		// Token: 0x0400086E RID: 2158
		Memory = 1,
		/// <summary>
		///   <see cref="P:Leadtools.RasterImageMemoryInformation.TileViews" /> property is valid
		///       </summary>
		// Token: 0x0400086F RID: 2159
		TileViews = 32,
		/// <summary>
		///   <see cref="P:Leadtools.RasterImageMemoryInformation.MaximumTileViews" /> property is valid
		///       </summary>
		// Token: 0x04000870 RID: 2160
		MaximumTileViews = 16,
		/// <summary>
		///   <see cref="P:Leadtools.RasterImageMemoryInformation.ConventionalTiles" /> property is valid
		///       </summary>
		// Token: 0x04000871 RID: 2161
		ConventionalTiles = 8,
		/// <summary>
		///   <see cref="P:Leadtools.RasterImageMemoryInformation.TotalTiles" /> property is valid
		///       </summary>
		// Token: 0x04000872 RID: 2162
		TotalTiles = 4,
		/// <summary>
		///   <see cref="P:Leadtools.RasterImageMemoryInformation.TileSize" /> property is valid
		///       </summary>
		// Token: 0x04000873 RID: 2163
		TileSize = 2
	}
}
