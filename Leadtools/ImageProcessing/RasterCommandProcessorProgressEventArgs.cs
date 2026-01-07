using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Provides data for the <see cref="E:Leadtools.ImageProcessing.RasterCommandProcessor.Progress" /> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       The <see cref="E:Leadtools.ImageProcessing.RasterCommandProcessor.Progress" /> event occurs when a control is redrawn. A <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessorProgressEventArgs" />
	///       specifies information on which image and command is being currently processed.
	///       </remarks>
	/// <example>
	///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
	///       </example>
	// Token: 0x020002AF RID: 687
	public class RasterCommandProcessorProgressEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessorProgressEventArgs" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="percent">The percentage completion of the current command.</param>
		/// <param name="command">The <see cref="T:Leadtools.ImageProcessing.IRasterCommand" /> object currently being executed.</param>
		/// <param name="commandNumber">The index of the current <paramref name="RasterCommand" /> in the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Commands" /> collection.</param>
		/// <param name="totalCommands">The total number of commands to be executed.</param>
		/// <param name="image">The <see cref="T:Leadtools.RasterImage" /> object being processed.</param>
		/// <param name="imageNumber">The index of the current <paramref name="RasterImage" /> in the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Images" /> collection.</param>
		/// <param name="totalImages">The total number of images to be processed.</param>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x0600099C RID: 2460 RVA: 0x000187CC File Offset: 0x00017BCC
		public RasterCommandProcessorProgressEventArgs(int percent, IRasterCommand command, int commandNumber, int totalCommands, RasterImage image, int imageNumber, int totalImages)
		{
			this.a = RasterCommandProcessorCancel.None;
			this.a = percent;
			this.a = command;
			this.b = commandNumber;
			this.c = totalCommands;
			this.a = image;
			this.d = imageNumber;
			this.e = totalImages;
		}

		/// <summary>Determine how to process or cancel the current command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Value which indicates whether to continue with the image processing command or to cancel it.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x000184A0 File Offset: 0x000178A0
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x000184B4 File Offset: 0x000178B4
		public RasterCommandProcessorCancel Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets the percentage completion of the current command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The percentage completion of the command.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x000184C8 File Offset: 0x000178C8
		public int Percent
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the <see cref="T:Leadtools.ImageProcessing.IRasterCommand" /> object currently being executed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="T:Leadtools.ImageProcessing.IRasterCommand" /> object currently being executed.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x000184DC File Offset: 0x000178DC
		public IRasterCommand Command
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the index of the current <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> in the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Commands" /> collection. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The index of the current <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> in the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Commands" /> collection.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x000184F0 File Offset: 0x000178F0
		public int CommandNumber
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>Gets the total number of commands to be executed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The total number of commands to be executed.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00018504 File Offset: 0x00017904
		public int TotalCommands
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>Gets the <see cref="T:Leadtools.RasterImage" /> object being processed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="T:Leadtools.RasterImage" /> object being processed.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00018518 File Offset: 0x00017918
		public RasterImage Image
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the index of the current <see cref="T:Leadtools.RasterImage" /> in the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Images" /> collection. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The index of the current <see cref="T:Leadtools.RasterImage" /> in the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Images" /> collection.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0001852C File Offset: 0x0001792C
		public int ImageNumber
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>Gets the total number of images to be processed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The total number of images to be processed.</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00018540 File Offset: 0x00017940
		public int TotalImages
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x04000AF1 RID: 2801
		private RasterCommandProcessorCancel a;

		// Token: 0x04000AF2 RID: 2802
		private int a;

		// Token: 0x04000AF3 RID: 2803
		private IRasterCommand a;

		// Token: 0x04000AF4 RID: 2804
		private int b;

		// Token: 0x04000AF5 RID: 2805
		private int c;

		// Token: 0x04000AF6 RID: 2806
		private RasterImage a;

		// Token: 0x04000AF7 RID: 2807
		private int d;

		// Token: 0x04000AF8 RID: 2808
		private int e;
	}
}
