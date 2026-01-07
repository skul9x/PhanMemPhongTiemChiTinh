using System;
using System.Runtime.CompilerServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Batch processes a collection of <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> object on a collection of <see cref="T:Leadtools.RasterImage" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       Use the <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" /> class to perform "batch" image processing, where one or more commands are
	///       executed on one or more images.
	///       </remarks>
	/// <example>
	///   <para>This example will load multiple images from disk and executes multiple image proecessing commands on them before 
	///       saving the result into a single multi-page tif file.</para>
	///   <code lang="VB">        Public Sub RasterCommandProcessorExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "RasterCommandProcessor.tif")
	///
	///    ' create a raster command processor
	///    Dim processor As RasterCommandProcessor = New RasterCommandProcessor()
	///
	///    ' add the commands (color-res to 8 then flip)
	///    processor.Commands.Add(New ColorResolutionCommand(ColorResolutionCommandMode.InPlace, 8, RasterByteOrder.Rgb, RasterDitheringMethod.None, ColorResolutionCommandPaletteFlags.Optimized, Nothing))
	///    processor.Commands.Add(New FlipCommand(False))
	///
	///    ' load the images
	///    Const imageCount As Integer = 2
	///    For i As Integer = 0 To imageCount - 1
	///       Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, String.Format("Image{0}.cmp", i + 1))
	///       processor.Images.Add(codecs.Load(srcFileName))
	///    Next i
	///
	///    ' run the commands
	///    AddHandler processor.Progress, AddressOf processor_Progress
	///    processor.Run()
	///    RemoveHandler processor.Progress, AddressOf processor_Progress
	///
	///    ' save the result image as multi-page tif file
	///    If File.Exists(destFileName) Then
	///       File.Delete(destFileName)
	///    End If
	///
	///    For i As Integer = 0 To imageCount - 1
	///       codecs.Save(processor.Images(i), destFileName, RasterImageFormat.Tif, 8, 1, 1, -1, CodecsSavePageMode.Append)
	///    Next i
	///
	///    ' clean up
	///    For i As Integer = 0 To imageCount - 1
	///       processor.Images(i).Dispose()
	///    Next i
	///
	/// End Sub
	///
	/// Private Sub processor_Progress(ByVal sender As Object, ByVal e As RasterCommandProcessorProgressEventArgs)
	///    ' show information about the command
	///    Console.Write("Running command {0} ({1}) of {2}, ", e.CommandNumber, e.Command, e.TotalCommands)
	///    Console.Write("On image {0} ({1} by {2} pixels) of {3}, ", e.ImageNumber, e.Image.Width, e.Image.Height, e.TotalImages)
	///    Console.WriteLine("{0}% done", e.Percent)
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterCommandProcessorExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "RasterCommandProcessor.tif");
	///
	///    // create a raster command processor
	///    RasterCommandProcessor processor = new RasterCommandProcessor();
	///
	///    // add the commands (color-res to 8 then flip)
	///    processor.Commands.Add(new ColorResolutionCommand(
	///       ColorResolutionCommandMode.InPlace,
	///       8,
	///       RasterByteOrder.Rgb,
	///       RasterDitheringMethod.None,
	///       ColorResolutionCommandPaletteFlags.Optimized,
	///       null));
	///    processor.Commands.Add(new FlipCommand(false));
	///
	///    // load the images
	///    const int imageCount = 4;
	///    for(int i = 0; i &lt; imageCount; i++)
	///    {
	///       string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, string.Format("Image{0}.cmp", (i + 1)%2+1));
	///       processor.Images.Add(codecs.Load(srcFileName));
	///    }
	///
	///    // run the commands
	///    processor.Progress += new EventHandler&lt;RasterCommandProcessorProgressEventArgs&gt;(processor_Progress);
	///    processor.Run();
	///    processor.Progress -= new EventHandler&lt;RasterCommandProcessorProgressEventArgs&gt;(processor_Progress);
	///
	///    // save the result image as multi-page tif file
	///    if(File.Exists(destFileName))
	///       File.Delete(destFileName);
	///
	///    for(int i = 0; i &lt; imageCount; i++)
	///       codecs.Save(
	///          processor.Images[i],
	///          destFileName,
	///          RasterImageFormat.Tif,
	///          8,
	///          1,
	///          1,
	///          -1,
	///          CodecsSavePageMode.Append);
	///
	///    // clean up
	///    for(int i = 0; i &lt; imageCount; i++)
	///       processor.Images[i].Dispose();
	///
	/// }
	///
	/// void processor_Progress(object sender, RasterCommandProcessorProgressEventArgs e)
	/// {
	///    // show information about the command
	///    Console.Write("Running command {0} ({1}) of {2}, ", e.CommandNumber, e.Command, e.TotalCommands);
	///    Console.Write("On image {0} ({1} by {2} pixels) of {3}, ", e.ImageNumber, e.Image.Width, e.Image.Height, e.TotalImages);
	///    Console.WriteLine("{0}% done", e.Percent);
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterCommandProcessorExample(RasterImage image1, RasterImage image2, RasterImage image3, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // create a raster command processor
	///    RasterCommandProcessor processor = new RasterCommandProcessor();
	///
	///    // add the commands (color-res to 8 then flip)
	///    processor.Commands.Add(new ColorResolutionCommand(
	///       ColorResolutionCommandMode.InPlace,
	///       8,
	///       RasterByteOrder.Rgb,
	///       RasterDitheringMethod.None,
	///       ColorResolutionCommandPaletteFlags.Optimized,
	///       null));
	///    processor.Commands.Add(new FlipCommand(false));
	///
	///    // add the images
	///    processor.Images.Add(image1);
	///    processor.Images.Add(image2);
	///    processor.Images.Add(image3);
	///
	///    // run the commands
	///    processor.Progress += new EventHandler&lt;RasterCommandProcessorProgressEventArgs&gt;(processor_Progress);
	///    processor.Run();
	///    processor.Progress -= new EventHandler&lt;RasterCommandProcessorProgressEventArgs&gt;(processor_Progress);
	///
	///    // save the result image as multi-page tif file
	///    for(int i = 0; i &lt; 3; i++)
	///       codecs.Save(
	///          processor.Images[i],
	///          destStream,
	///          RasterImageFormat.Tif,
	///          8,
	///          1,
	///          1,
	///          -1,
	///          CodecsSavePageMode.Append);
	///
	///    // clean up
	///    for(int i = 0; i &lt; 3; i++)
	///       processor.Images[i].Dispose();
	/// }
	///
	/// void processor_Progress(object sender, RasterCommandProcessorProgressEventArgs e)
	/// {
	///    // show information about the command
	///    Console.Write("Running command {0} ({1}) of {2}, ", e.CommandNumber, e.Command, e.TotalCommands);
	///    Console.Write("On image {0} ({1} by {2} pixels) of {3}, ", e.ImageNumber, e.Image.Width, e.Image.Height, e.TotalImages);
	///    Debug.WriteLine("{0}% done", e.Percent);
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterCommandProcessorExample(ByVal image1 As RasterImage, ByVal image2 As RasterImage, ByVal image3 As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' create a raster command processor
	///    Dim processor As RasterCommandProcessor = New RasterCommandProcessor()
	///
	///    ' add the commands (color-res to 8 then flip)
	///    processor.Commands.Add(New ColorResolutionCommand(ColorResolutionCommandMode.InPlace, 8, RasterByteOrder.Rgb, RasterDitheringMethod.None, ColorResolutionCommandPaletteFlags.Optimized, Nothing))
	///    processor.Commands.Add(New FlipCommand(False))
	///
	///    ' add the images
	///    processor.Images.Add(image1)
	///    processor.Images.Add(image2)
	///    processor.Images.Add(image3)
	///
	///    ' run the commands
	///    AddHandler processor.Progress, AddressOf processor_Progress
	///    processor.Run()
	///    RemoveHandler processor.Progress, AddressOf processor_Progress
	///
	///    ' save the result image as multi-page tif file
	///    For i As Integer = 0 To 2
	///       codecs.Save(processor.Images(i), destStream, RasterImageFormat.Tif, 8, 1, 1, -1, CodecsSavePageMode.Append)
	///    Next i
	///
	///    ' clean up
	///    For i As Integer = 0 To 2
	///       processor.Images(i).Dispose()
	///    Next i
	/// End Sub
	///
	/// Private Sub processor_Progress(ByVal sender As Object, ByVal e As RasterCommandProcessorProgressEventArgs)
	///    ' show information about the command
	///    Console.Write("Running command {0} ({1}) of {2}, ", e.CommandNumber, e.Command, e.TotalCommands)
	///    Console.Write("On image {0} ({1} by {2} pixels) of {3}, ", e.ImageNumber, e.Image.Width, e.Image.Height, e.TotalImages)
	///    Debug.WriteLine("{0}% done", e.Percent)
	/// End Sub</code>
	/// </example>
	// Token: 0x020002B0 RID: 688
	public class RasterCommandProcessor
	{
		/// <summary>Occurs during the processing of the image processing commands. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <event>
		///       The event handler receives an argument of type <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessorProgressEventArgs" /> containing data
		///       related to this event.
		///       </event>
		/// <remarks>You can use this event to get progress status, or to cancel the process.</remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060009A6 RID: 2470 RVA: 0x00018554 File Offset: 0x00017954
		// (remove) Token: 0x060009A7 RID: 2471 RVA: 0x00018578 File Offset: 0x00017978
		public event EventHandler<RasterCommandProcessorProgressEventArgs> Progress
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler<RasterCommandProcessorProgressEventArgs>)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler<RasterCommandProcessorProgressEventArgs>)Delegate.Remove(this.a, value);
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" /> class with default values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///       The new object will have empty and initializes <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Commands" /> and <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Images" /> collections.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x060009A9 RID: 2473 RVA: 0x000185E4 File Offset: 0x000179E4
		public RasterCommandProcessor()
		{
			this.a = new RasterCollection<IRasterCommand>();
			this.a = new RasterCollection<RasterImage>();
			this.a = RasterCommandProcessorCancel.None;
		}

		/// <summary>The collection of <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> objects to be run on the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Images" /> objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The collection of <see cref="T:Leadtools.ImageProcessing.RasterCommand" /> objects to be run on the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Images" /> objects.
		///       </value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x000185BC File Offset: 0x000179BC
		public RasterCollection<IRasterCommand> Commands
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>The collection of <see cref="T:Leadtools.RasterImage" /> objects to run the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Commands" /> on. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The collection of <see cref="T:Leadtools.RasterImage" /> objects to run the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Commands" /> on.
		///       </value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x000185D0 File Offset: 0x000179D0
		public RasterCollection<RasterImage> Images
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Runs the image processing commands on the images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///       Each <see cref="T:Leadtools.RasterImage" /> object in the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Images" /> collection will be processed using each <see cref="T:Leadtools.ImageProcessing.RasterCommand" />
		///       (image processing command) in the <see cref="P:Leadtools.ImageProcessing.RasterCommandProcessor.Commands" /> collection.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.RasterCommandProcessor" />.
		///       </example>
		// Token: 0x060009AC RID: 2476 RVA: 0x00018614 File Offset: 0x00017A14
		public void Run()
		{
			bool flag = true;
			int num = 0;
			for (;;)
			{
				RasterCollection<RasterImage> rasterCollection = this.a;
				if (num >= rasterCollection.Count || !flag)
				{
					break;
				}
				this.b = num;
				RasterImage rasterImage = this.a[num];
				rasterImage.DisableEvents();
				RasterImageChangedFlags rasterImageChangedFlags = RasterImageChangedFlags.None;
				try
				{
					bool flag2 = true;
					int num2 = 0;
					for (;;)
					{
						RasterCollection<IRasterCommand> rasterCollection2 = this.a;
						if (num2 >= rasterCollection2.Count || !flag2)
						{
							break;
						}
						this.a = num2;
						IRasterCommand rasterCommand = this.a[num2];
						EventHandler<RasterCommandProgressEventArgs> value = new EventHandler<RasterCommandProgressEventArgs>(this.a);
						rasterCommand.Progress += value;
						try
						{
							rasterImageChangedFlags |= rasterCommand.Run(rasterImage);
						}
						finally
						{
							rasterCommand.Progress -= value;
						}
						RasterCommandProcessorCancel rasterCommandProcessorCancel = this.a;
						if (rasterCommandProcessorCancel == RasterCommandProcessorCancel.Image || rasterCommandProcessorCancel == RasterCommandProcessorCancel.All)
						{
							flag2 = false;
						}
						num2++;
					}
				}
				finally
				{
					rasterImage.EnableEvents();
				}
				rasterImage.OnChanged(new RasterImageChangedEventArgs(rasterImageChangedFlags));
				if (this.a == RasterCommandProcessorCancel.All)
				{
					flag = false;
				}
				else
				{
					this.a = RasterCommandProcessorCancel.None;
				}
				num++;
			}
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00018740 File Offset: 0x00017B40
		private void a(object A_1, RasterCommandProgressEventArgs A_2)
		{
			RasterCollection<RasterImage> rasterCollection = this.a;
			RasterCollection<RasterImage> rasterCollection2 = rasterCollection;
			RasterCollection<RasterImage> rasterCollection3 = rasterCollection;
			RasterCollection<IRasterCommand> rasterCollection4 = this.a;
			RasterCollection<IRasterCommand> rasterCollection5 = rasterCollection4;
			RasterCollection<IRasterCommand> rasterCollection6 = rasterCollection4;
			int num = this.b;
			int num2 = this.a;
			RasterCommandProcessorProgressEventArgs rasterCommandProcessorProgressEventArgs = new RasterCommandProcessorProgressEventArgs(A_2.Percent, rasterCollection6[num2], num2 + 1, rasterCollection5.Count, rasterCollection3[num], num + 1, rasterCollection2.Count);
			EventHandler<RasterCommandProcessorProgressEventArgs> eventHandler = this.a;
			if (eventHandler != null)
			{
				eventHandler(this, rasterCommandProcessorProgressEventArgs);
			}
			if (rasterCommandProcessorProgressEventArgs.Cancel != RasterCommandProcessorCancel.None)
			{
				A_2.Cancel = true;
			}
		}

		// Token: 0x04000AF9 RID: 2809
		private RasterCollection<IRasterCommand> a;

		// Token: 0x04000AFA RID: 2810
		private RasterCollection<RasterImage> a;

		// Token: 0x04000AFB RID: 2811
		private RasterCommandProcessorCancel a;

		// Token: 0x04000AFC RID: 2812
		private int a;

		// Token: 0x04000AFD RID: 2813
		private int b;

		// Token: 0x04000AFE RID: 2814
		private EventHandler<RasterCommandProcessorProgressEventArgs> a;
	}
}
