using System;

namespace Leadtools
{
	/// <summary>Indicates whether window level changes are used by the paint and image processing functions or only by the paint functions. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000230 RID: 560
	public enum RasterWindowLevelMode
	{
		/// <summary>
		///       Window level changes used for both paint and image processing functions
		///       </summary>
		// Token: 0x04000651 RID: 1617
		PaintAndProcessing = 1,
		/// <summary>
		///       Window level changes used only by the paint functions
		///       </summary>
		// Token: 0x04000652 RID: 1618
		Paint = 0
	}
}
