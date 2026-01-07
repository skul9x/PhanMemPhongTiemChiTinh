using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Indicates whether or not to continue with the image processing command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020002B1 RID: 689
	public enum RasterCommandProcessorCancel
	{
		/// <summary>
		///       Stop the process completely, aborting all commands on all images.
		///       </summary>
		// Token: 0x04000B00 RID: 2816
		All = 3,
		/// <summary>
		///       Stop the current command, but only for the current image.  Continue with the current command on the next image in
		///       the collection.
		///       </summary>
		// Token: 0x04000B01 RID: 2817
		Image = 2,
		/// <summary>
		///       Stop the current command, but continue with the next command in the collection.
		///       </summary>
		// Token: 0x04000B02 RID: 2818
		Command = 1,
		/// <summary>
		///       Default, continue normally.
		///       </summary>
		// Token: 0x04000B03 RID: 2819
		None = 0
	}
}
