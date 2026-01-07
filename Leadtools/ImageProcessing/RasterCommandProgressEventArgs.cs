using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Provides data for the <see cref="E:Leadtools.ImageProcessing.RasterCommand.Progress" /> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       All classes derived from <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> has a <see cref="E:Leadtools.ImageProcessing.RasterCommand.Progress" /> event that will provide
	///       feedback on the percentage of the command processing.  You can use this event to update a user interface progress bar
	///       for example.
	///       </remarks>
	/// <example>
	///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" /></example>
	// Token: 0x02000261 RID: 609
	public class RasterCommandProgressEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.RasterCommandProgressEventArgs" /> class with specific values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="percent">The percentage completion of the command.</param>
		/// <remarks>The value of <see cref="P:Leadtools.ImageProcessing.RasterCommandProgressEventArgs.Cancel" /> is initialized to false by default.</remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" /></example>
		// Token: 0x060008A5 RID: 2213 RVA: 0x0001881C File Offset: 0x00017C1C
		public RasterCommandProgressEventArgs(int percent)
		{
			this.a = percent;
			this.a = false;
		}

		/// <summary>Gets the percentage completion of the command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The percentage completion of the command.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" /></example>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x00006AF4 File Offset: 0x00005EF4
		public int Percent
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets or sets a value indicating whether the image processing command should be canceled. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image processing command should be canceled; false to continue normally.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommand" /></example>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00006B08 File Offset: 0x00005F08
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x00006B1C File Offset: 0x00005F1C
		public bool Cancel
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.a;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000845 RID: 2117
		private int a;

		// Token: 0x04000846 RID: 2118
		private bool a;
	}
}
