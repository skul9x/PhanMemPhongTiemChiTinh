using System;

namespace Leadtools
{
	/// <summary>Indicates the Leadtools Kernel type. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020002AB RID: 683
	public enum RasterKernelType
	{
		/// <summary>
		///       Kernel is an Evaluation build, and will expire at some point in the future.  Kernel will also display an evaluation message box during
		///       execution
		///       </summary>
		// Token: 0x04000AEE RID: 2798
		Evaluation = 1,
		/// <summary>
		///       Kernel is a Release build
		///       </summary>
		// Token: 0x04000AEF RID: 2799
		Release = 0
	}
}
