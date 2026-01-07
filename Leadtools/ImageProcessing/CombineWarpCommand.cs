using System;
using <CppImplementationDetails>;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing
{
	/// <summary>Combines image data from the source image (the slave) and the destination image (the master), using a perspective warp. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>Combining images|Warping</keywords>
	/// <remarks>
	///   <para>You can warp the entire source image, or a portion of the source image. To warp a portion of the source 
	///       image, set <see cref="P:Leadtools.ImageProcessing.CombineWarpCommand.SourceRectangle" /> accordingly. To warp the entire source image, set the following:</para>
	///   <para>
	///     <code>
	///       CombineWarp.Command.SourceRectangle = new LeadRect(0, 0, RasterImage.Width, RasterImage.Height);
	///       </code>
	///   </para>
	///   <para>The warp area in the destination image is specified in <see cref="M:Leadtools.ImageProcessing.CombineWarpCommand.SetDestinationPoints(Leadtools.LeadPoint[])" />.
	///       The polygon specified in <see cref="M:Leadtools.ImageProcessing.CombineWarpCommand.SetDestinationPoints(Leadtools.LeadPoint[])" /> must:</para>
	///   <para>
	///     <list>
	///       <item>
	///         <description>Be concave</description>
	///       </item>
	///       <item>
	///         <description>Fit entirely on the destination bitmap</description>
	///       </item>
	///     </list>
	///   </para>
	///   <para>If either of these conditions is false, this class will throw an exception.</para>
	///   <para>The ordering of the points in <see cref="M:Leadtools.ImageProcessing.CombineWarpCommand.SetDestinationPoints(Leadtools.LeadPoint[])" /> can affect the resulting warp. For example, if the 
	///       source image is the following:</para>
	///   <para>
	///     <img src="WarpEx1.gif" />
	///   </para>
	///   <para>then ordering the points in <see cref="M:Leadtools.ImageProcessing.CombineWarpCommand.SetDestinationPoints(Leadtools.LeadPoint[])" /> as shown below results in the following warp:</para>
	///   <para>
	///     <img src="WarpEx2.gif" />
	///   </para>
	///   <para>while ordering the points in <see cref="M:Leadtools.ImageProcessing.CombineWarpCommand.SetDestinationPoints(Leadtools.LeadPoint[])" /> as shown below, results in the following warp:</para>
	///   <para>
	///     <img src="WarpEx3.gif" />
	///   </para>
	///   <para>The <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" /> works by combining the image in the <see cref="P:Leadtools.ImageProcessing.CombineWarpCommand.DestinationImage" /> property with the image
	///       passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.  The <see cref="P:Leadtools.ImageProcessing.CombineWarpCommand.DestinationImage" /> will then hold the result of the combine operation..</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	///   <para>This command does not support signed data images.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will warp combines two images.</para>
	///   <code lang="VB">        Public Sub CombineWarpCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName1 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim srcFileName2 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image2.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "CombineWarpCommand.bmp")
	///
	///    ' Load the source images from disk
	///    Dim parentImage As RasterImage = codecs.Load(srcFileName1)
	///    Dim childImage As RasterImage = codecs.Load(srcFileName2)
	///
	///    ' Combine them
	///    Dim command As CombineWarpCommand = New CombineWarpCommand()
	///
	///    Dim destPoints As LeadPoint() = {New LeadPoint(100, 100), New LeadPoint(200, 75), New LeadPoint(200, 250), New LeadPoint(100, 200)}
	///
	///    command.DestinationImage = parentImage
	///    command.SetDestinationPoints(destPoints)
	///    command.SourceRectangle = New LeadRect(0, 0, childImage.Width, childImage.Height)
	///    command.Flags = CombineWarpCommandFlags.Bilinear
	///    command.Run(childImage)
	///
	///    ' Save it to disk
	///    codecs.Save(parentImage, destFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    parentImage.Dispose()
	///    childImage.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CombineWarpCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName1 = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string srcFileName2 = Path.Combine(LEAD_VARS.ImagesDir, "Image2.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "CombineWarpCommand.bmp");
	///
	///    // Load the source images from disk
	///    RasterImage parentImage = codecs.Load(srcFileName1);
	///    RasterImage childImage = codecs.Load(srcFileName2);
	///
	///    // Combine them
	///    CombineWarpCommand command = new CombineWarpCommand();
	///
	///    LeadPoint[] destPoints =
	///    {
	///       new LeadPoint(100,100),
	///       new LeadPoint(200,75),
	///       new LeadPoint(200,250),
	///       new LeadPoint(100,200)
	///    };
	///
	///    command.DestinationImage = parentImage;
	///    command.SetDestinationPoints(destPoints);
	///    command.SourceRectangle = new LeadRect(0, 0, childImage.Width, childImage.Height);
	///    command.Flags = CombineWarpCommandFlags.Bilinear;
	///    command.Run(childImage);
	///
	///    // Save it to disk
	///    codecs.Save(parentImage, destFileName, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    parentImage.Dispose();
	///    childImage.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x020002B9 RID: 697
	public class CombineWarpCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /> with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="destinationImage">The destination image for the command.</param>
		/// <param name="destinationPoints">An array that contains the four points that define the warp area in the destination image.</param>
		/// <param name="sourceRectangle">Defines the area of the source image to be warped.</param>
		/// <param name="flags">Flags that indicate the type of interpolation to use, if interpolation is used.</param>
		/// <remarks>
		///   <paramref name="destinationImage" /> will hold the result of combing this image with the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" />.</example>
		// Token: 0x060009C5 RID: 2501 RVA: 0x00019790 File Offset: 0x00018B90
		public CombineWarpCommand(RasterImage destinationImage, LeadPoint[] destinationPoints, LeadRect sourceRectangle, CombineWarpCommandFlags flags)
		{
			if (destinationPoints != null && destinationPoints.Length == 4)
			{
				this.a = destinationImage;
				this.a = destinationPoints;
				this.a = sourceRectangle;
				this.a = flags;
				return;
			}
			throw new ArgumentException("DestinationPoints must have a length of 4", "destinationPoints");
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" />.</example>
		// Token: 0x060009C6 RID: 2502 RVA: 0x0001974C File Offset: 0x00018B4C
		public CombineWarpCommand()
		{
			this.a = null;
			this.a = new LeadPoint[4];
			LeadRect leadRect = new LeadRect(0, 0, 0, 0);
			LeadRect leadRect2 = leadRect;
			this.a = leadRect2;
			this.a = CombineWarpCommandFlags.None;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009C7 RID: 2503 RVA: 0x00019694 File Offset: 0x00018A94
		public override string ToString()
		{
			return "Combine Warp";
		}

		/// <summary>Gets or sets the destination image <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The destination <see cref="T:Leadtools.RasterImage" />.</value>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" /> works by combining the image in the <see cref="P:Leadtools.ImageProcessing.CombineWarpCommand.DestinationImage" /> property with
		///       the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.  The <see cref="P:Leadtools.ImageProcessing.CombineWarpCommand.DestinationImage" /> will then the result of the combine operation..</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" />.</example>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x000196A8 File Offset: 0x00018AA8
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x000196BC File Offset: 0x00018ABC
		public RasterImage DestinationImage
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

		/// <summary>Gets an array that contains the four points that define the warp area in the destination image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <returns>An array that contains the four points that define the warp area in the destination image.</returns>
		/// <remarks>
		///       Use the <see cref="M:Leadtools.ImageProcessing.CombineWarpCommand.SetDestinationPoints(Leadtools.LeadPoint[])" /> method to set the array of points.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" />.</example>
		// Token: 0x060009CA RID: 2506 RVA: 0x000196D0 File Offset: 0x00018AD0
		public LeadPoint[] GetDestinationPoints()
		{
			return this.a;
		}

		/// <summary>Sets an array that contains the four points that define the warp area in the destination image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="value">An array that contains the four points that define the warp area in the destination image.</param>
		/// <remarks>Use the <see cref="M:Leadtools.ImageProcessing.CombineWarpCommand.GetDestinationPoints" /> method to get the array of points.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" />.</example>
		// Token: 0x060009CB RID: 2507 RVA: 0x000196E4 File Offset: 0x00018AE4
		public void SetDestinationPoints(LeadPoint[] value)
		{
			this.a = value;
		}

		/// <summary>Gets or sets the area of the source image to be warped. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.LeadRect" /> which defines the area of the source image to be warped.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" />.</example>
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x000196F8 File Offset: 0x00018AF8
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x00019710 File Offset: 0x00018B10
		public LeadRect SourceRectangle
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

		/// <summary>Gets or sets the flags that indicate the type of interpolation to use, if interpolation is used. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>Flags that indicate the type of interpolation to use, if interpolation is used.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineWarpCommand" />.</example>
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00019724 File Offset: 0x00018B24
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x00019738 File Offset: 0x00018B38
		public CombineWarpCommandFlags Flags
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

		/// <exclude />
		// Token: 0x060009D0 RID: 2512 RVA: 0x000197DC File Offset: 0x00018BDC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			LeadPoint[] array = this.a;
			if (array != null && array.Length == 4)
			{
				RasterImage rasterImage = this.a;
				if (rasterImage == null)
				{
					throw new InvalidOperationException("DestinationImage cannot be null");
				}
				RasterImage rasterImage2 = rasterImage;
				rasterImage2.DisableEvents();
				_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)rasterImage2.CurrentBitmapHandle.ToPointer();
				try
				{
					_BITMAPHANDLE* ptr2 = (_BITMAPHANDLE*)bitmap.ToPointer();
					$ArrayType$$$BY03UtagPOINT@@ $ArrayType$$$BY03UtagPOINT@@;
					IntPtr dest = new IntPtr((void*)(&$ArrayType$$$BY03UtagPOINT@@));
					GeneralConverter.ConvertPoint(this.a, dest);
					LeadRect leadRect = this.a;
					tagPOINT x = leadRect.X;
					LeadRect leadRect2 = this.a;
					*(ref x + 4) = leadRect2.Y;
					LeadRect leadRect3 = this.a;
					LeadRect leadRect4 = this.a;
					CombineWarpCommandFlags combineWarpCommandFlags = this.a;
					return <Module>.L_CombineBitmapWarp(ptr, ref $ArrayType$$$BY03UtagPOINT@@, ptr2, x, leadRect4.Width, leadRect3.Height, (uint)combineWarpCommandFlags);
				}
				finally
				{
					rasterImage2.UpdateCurrentBitmapHandle();
					rasterImage2.EnableEvents();
					rasterImage2.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data));
				}
			}
			throw new ArgumentException("DestinationPoints must have a length of 4");
		}

		// Token: 0x04000B23 RID: 2851
		private RasterImage a;

		// Token: 0x04000B24 RID: 2852
		private LeadPoint[] a;

		// Token: 0x04000B25 RID: 2853
		private LeadRect a;

		// Token: 0x04000B26 RID: 2854
		private CombineWarpCommandFlags a;
	}
}
