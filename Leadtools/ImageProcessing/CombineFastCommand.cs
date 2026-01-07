using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Combines image data from two images (source and destination), letting you specify
	///       the areas to be combined and the operations to be performed when combining the
	///       data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Combining images|Color planes</keywords>
	/// <remarks>
	///   <para>
	///               As an example, suppose you use <see cref="T:Leadtools.ImageProcessing.Effects.SpatialFilterCommand" /> class to
	///               apply an edge detection filter. You can then use this class to combine the
	///               resulting image with the original one to produce an image with hard edges.
	///           </para>
	///   <para>
	///               The CombineFastCommand class works by combining the image in the
	///               <see cref="P:Leadtools.ImageProcessing.CombineFastCommand.DestinationImage" /> property with the image passed to the
	///               <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method. The
	///               <see cref="P:Leadtools.ImageProcessing.CombineFastCommand.DestinationImage" /> will then hold the result of the combine
	///               operation.
	///           </para>
	///   <para>The CombineFastCommand flags are divided into four groupings: source (SRC)
	///           flags, destination (DST) flags, operation (OP) flags, and resulting image (RES)
	///           flags. The flags apply only to the defined rectangles (not necessarily the whole
	///           image). The flags are applied in the following order:</para>
	///   <list type="number">
	///     <item>Operations on the source and destination rectangles are applied. These
	///               are implemented at the same time.</item>
	///     <item>Combining operations are performed.</item>
	///     <item>Operations on the resulting rectangle are applied.</item>
	///   </list>
	///   <para>
	///               You can use a bitwise OR (|) to specify one flag from each group. 
	///               <list type="table"><item><term><b>Group</b></term><description><b>Flags</b></description></item><item><term>Flags that define treatment of the source rectangle</term><description>None, SourceNot, Source0, Source1</description></item><item><term>Flags that define treatment of the destination rectangle</term><description>DestinationNot, Destination0, Destination1</description></item><item><term>Flags that define the operation to use when combining the
	///                       data</term><description>OperationOr, OperationXor, OperationAdd,
	///                       OperationSubtractSource, OperationSubtractDestination,
	///                       OperationMultiply, OperationDivideSource, OperationDivideDestination,
	///                       OperationAverage, OperationMinimum, OperationMaximum</description></item><item><term>Flags that define treatment of the resulting image
	///                       rectangle</term><description>ResultNot, Result0, Result1, SourceCopy</description></item></list></para>
	///   <para>Certain flags when combined have no meaning:</para>
	///   <list type="bullet">
	///     <item>Setting the flag (RES flags) to either CB_RES_0 or CB_RES_1 will render
	///               the rest of the flags useless.</item>
	///     <item>Setting the SRC and DST flags to CB_SRC_0 and CB_DST_0 respectively, then
	///               the OP flags (the operation flags) will be useless.</item>
	///     <item>Setting the SRC and DST flags to CB_SRC_1 and CB_DST_1 respectively, then
	///               the OP flags (the operation flags) will be useless.</item>
	///     <item>Setting the flag (OP Flags) to CB_OP_ADD or CB_OP_OR or CB_OP_MAX, while
	///               setting the (SRC flags) to CB_SRC_1 will make the (DST flags) useless.</item>
	///     <item>Setting the flag (OP Flags) to CB_OP_ADD or CB_OP_OR or CB_OP_MAX, while
	///               setting the (DST flags) to CB_SRC_1 will make the (SRC flags) useless.</item>
	///     <item>Setting the flag (OP Flags) to CB_OP_AND or CB_OP_SUBDST or CB_OP_MIN,
	///               while setting the (SRC flags) to CB_SRC_0 will make the (DST flags)
	///               useless.</item>
	///     <item>Setting the flag (OP Flags) to CB_OP_AND or CB_OP_SUBSRC or CB_OP_MIN,
	///               while setting the (DST flags) to CB_SRC_0 will make the (SRC flags)
	///               useless.</item>
	///   </list>
	///   <para>
	///               For more options, like specifying the color plane, use
	///               <see cref="T:Leadtools.ImageProcessing.Effects.CombineCommand" />.
	///           </para>
	///   <para>
	///               For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Processing an
	///               Image</see>.
	///           </para>
	/// </remarks>
	/// <example>
	///   <para>The following example loads two images and combines them using an "AND"
	///       operation.</para>
	///   <code lang="VB">        Public Sub CombineFastCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName1 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim srcFileName2 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image2.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "CombineFastCommand.bmp")
	///
	///    ' Load the source images from disk
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName1)
	///    Dim destImage As RasterImage = codecs.Load(srcFileName2)
	///
	///    ' Combine them
	///    Dim command As CombineFastCommand = New CombineFastCommand()
	///
	///    ' Specify a position in the destination image
	///    command.DestinationRectangle = New LeadRect(destImage.Width \ 8, destImage.Height \ 8, destImage.Width, destImage.Height)
	///    command.SourcePoint = LeadPoint.Empty
	///    command.DestinationImage = destImage
	///    command.Flags = CombineFastCommandFlags.OperationAdd Or CombineFastCommandFlags.Destination0
	///    command.Run(srcImage)
	///
	///    ' Save it to disk
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    destImage.Dispose()
	///    srcImage.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CombineFastCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName1 = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string srcFileName2 = Path.Combine(LEAD_VARS.ImagesDir, "Image2.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "CombineFastCommand.bmp");
	///
	///    // Load the source images from disk
	///    RasterImage srcImage = codecs.Load(srcFileName1);
	///    RasterImage destImage = codecs.Load(srcFileName2);
	///
	///    // Combine them
	///    CombineFastCommand command = new CombineFastCommand();
	///
	///    // Specify a position in the destination image
	///    command.DestinationRectangle = new LeadRect(
	///       destImage.Width / 8,
	///       destImage.Height / 8,
	///       destImage.Width,
	///       destImage.Height);
	///    command.SourcePoint = LeadPoint.Empty;
	///    command.DestinationImage = destImage;
	///    command.Flags = CombineFastCommandFlags.OperationAdd | CombineFastCommandFlags.Destination0;
	///    command.Run(srcImage);
	///
	///    // Save it to disk
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    destImage.Dispose();
	///    srcImage.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void CombineFastCommandExample(RasterImage srcImage, RasterImage destImage, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Combine them
	///    CombineFastCommand command = new CombineFastCommand();
	///
	///    // Specify a position in the destination image
	///    command.DestinationRectangle = new LeadRect(
	///       destImage.Width / 8,
	///       destImage.Height / 8,
	///       destImage.Width,
	///       destImage.Height);
	///    command.SourcePoint = LeadPoint.Empty;
	///    command.DestinationImage = destImage;
	///    command.Flags = CombineFastCommandFlags.OperationAdd | CombineFastCommandFlags.Destination0;
	///    command.Run(srcImage);
	///
	///    // Save it to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Png, 24);
	///
	///    // Clean Up
	///    destImage.Dispose();
	///    srcImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CombineFastCommandExample(ByVal srcImage As RasterImage, ByVal destImage As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Combine them
	///    Dim command As CombineFastCommand = New CombineFastCommand()
	///
	///    ' Specify a position in the destination image
	///    command.DestinationRectangle = New LeadRect(destImage.Width / 8, destImage.Height / 8, destImage.Width, destImage.Height)
	///    command.SourcePoint = LeadPoint.Empty
	///    command.DestinationImage = destImage
	///    command.Flags = CombineFastCommandFlags.OperationAdd Or CombineFastCommandFlags.Destination0
	///    command.Run(srcImage)
	///
	///    ' Save it to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Png, 24)
	///
	///    ' Clean Up
	///    destImage.Dispose()
	///    srcImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002B7 RID: 695
	public class CombineFastCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <paramref name="destinationImage" /> will hold the result of combining this image with the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /></example>
		/// <param name="destinationImage">The destination image for the command.</param>
		/// <param name="destinationRectangle">The rectangle for the destination image.</param>
		/// <param name="sourcePoint">The origin point for the source rectangle.</param>
		/// <param name="flags">Flags which control the combine command.</param>
		// Token: 0x060009B9 RID: 2489 RVA: 0x00019550 File Offset: 0x00018950
		public CombineFastCommand(RasterImage destinationImage, LeadRect destinationRectangle, LeadPoint sourcePoint, CombineFastCommandFlags flags)
		{
			this.a = destinationImage;
			this.a = destinationRectangle;
			this.a = sourcePoint;
			this.a = flags;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>Default values are as follows:</para>
		///   <blockquote dir="ltr" style="MARGIN-RIGHT: 0px">
		///     <para>
		///       <span lang="EN">Flags: SourceCopy</span>
		///     </para>
		///     <para>
		///       <span lang="EN">SourcePoint: {X=0,Y=0}</span>
		///     </para>
		///     <para>
		///       <span lang="EN">DestinationRectangle:
		///               {X=0,Y=0,Width=0,Height=0}</span>
		///     </para>
		///     <para>
		///       <span lang="EN">DestinationImage: null</span>
		///     </para>
		///     <para>
		///       <span lang="EN">HasProgress: False</span>
		///     </para>
		///   </blockquote>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /></example>
		// Token: 0x060009BA RID: 2490 RVA: 0x00019504 File Offset: 0x00018904
		public CombineFastCommand()
		{
			this.a = null;
			LeadRect leadRect = new LeadRect(0, 0, 0, 0);
			LeadRect leadRect2 = leadRect;
			this.a = leadRect2;
			LeadPoint leadPoint = new LeadPoint(0, 0);
			LeadPoint leadPoint2 = leadPoint;
			this.a = leadPoint2;
			this.a = CombineFastCommandFlags.SourceCopy;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009BB RID: 2491 RVA: 0x00019448 File Offset: 0x00018848
		public override string ToString()
		{
			return "Combine Fast";
		}

		/// <summary>Gets or sets the destination image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The destination <see cref="T:Leadtools.RasterImage" />.</value>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /> works by combining the image in the <see cref="P:Leadtools.ImageProcessing.CombineFastCommand.DestinationImage" /> property with the image passed to the
		///       <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.  The <see cref="P:Leadtools.ImageProcessing.CombineFastCommand.DestinationImage" /> will then the result of the combine operation..</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /></example>
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0001945C File Offset: 0x0001885C
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x00019470 File Offset: 0x00018870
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

		/// <summary>Gets or sets the rectangle in the destination image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The rectangle in the destination image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /></example>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00019484 File Offset: 0x00018884
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0001949C File Offset: 0x0001889C
		public LeadRect DestinationRectangle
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

		/// <summary>Gets or sets the origin of the source rectangle. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The origin of the source rectangle.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /></example>
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x000194B0 File Offset: 0x000188B0
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x000194C8 File Offset: 0x000188C8
		public LeadPoint SourcePoint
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

		/// <summary>Gets or sets the flags which control the combine command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The flags which control the combine command.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CombineFastCommand" /></example>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x000194DC File Offset: 0x000188DC
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x000194F0 File Offset: 0x000188F0
		public CombineFastCommandFlags Flags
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
		// Token: 0x060009C4 RID: 2500 RVA: 0x00019580 File Offset: 0x00018980
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			RasterImage rasterImage = this.a;
			if (rasterImage == null)
			{
				throw new InvalidOperationException("DestinationImage cannot be null");
			}
			RasterImage rasterImage2 = rasterImage;
			rasterImage2.DisableEvents();
			_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)bitmap.ToPointer();
			_BITMAPHANDLE* ptr2 = (_BITMAPHANDLE*)rasterImage2.CurrentBitmapHandle.ToPointer();
			int result;
			try
			{
				LeadPoint leadPoint = this.a;
				LeadPoint leadPoint2 = this.a;
				LeadRect leadRect = this.a;
				LeadRect leadRect2 = this.a;
				LeadRect leadRect3 = this.a;
				LeadRect leadRect4 = this.a;
				CombineFastCommandFlags combineFastCommandFlags = this.a;
				int y = leadRect3.Y;
				int x = leadRect4.X;
				result = <Module>.L_CombineBitmapKrn(ptr2, x, y, leadRect2.Width, leadRect.Height, ptr, leadPoint2.X, leadPoint.Y, (uint)combineFastCommandFlags);
			}
			finally
			{
				rasterImage2.UpdateCurrentBitmapHandle();
				rasterImage2.EnableEvents();
				rasterImage2.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data));
			}
			return result;
		}

		// Token: 0x04000B08 RID: 2824
		private RasterImage a;

		// Token: 0x04000B09 RID: 2825
		private LeadRect a;

		// Token: 0x04000B0A RID: 2826
		private LeadPoint a;

		// Token: 0x04000B0B RID: 2827
		private CombineFastCommandFlags a;
	}
}
