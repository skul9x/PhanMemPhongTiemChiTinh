using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Moves the corners of an image in the fashion of a parallelogram. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Shearing</keywords>
	/// <remarks>
	///   <para>You specify an angle of slant, horizontal or vertical shear, and the fill color for the created space. 
	///       The following is a horizontal example:</para>
	///   <para>
	///     <img src="Shear.gif" />
	///   </para>
	///   <para>The angle is expressed in hundredths of degrees, with a limit of 4500 (45 degrees).</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example shears the image 15 degrees vertically, filling extra space with blue.</para>
	///   <code lang="VB">        Public Sub ShearCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "ShearCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Shear the image 15 degrees vertically
	///    Dim command As ShearCommand = New ShearCommand()
	///    command.Angle = -15 * 100
	///    command.FillColor = New RasterColor(255, 255, 255)
	///    command.Horizontal = False
	///    command.Run(image)
	///
	///    ' Save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 32)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void ShearCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "ShearCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Shear the image 15 degrees vertically
	///    ShearCommand command = new ShearCommand();
	///    command.Angle = -15 * 100;
	///    command.FillColor = new RasterColor(255, 255, 255);
	///    command.Horizontal = false;
	///    command.Run(image);
	///
	///    // Save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 32);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void ShearCommandExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Shear the image 15 degrees vertically
	///    ShearCommand command = new ShearCommand();
	///    command.Angle = -15 * 100;
	///    command.FillColor = new RasterColor(255, 255, 255);
	///    command.Horizontal = false;
	///    command.Run(image);
	///
	///    // Save the image back to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 32);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub ShearCommandExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Shear the image 15 degrees vertically
	///    Dim command As ShearCommand = New ShearCommand()
	///    command.Angle = -15 * 100
	///    command.FillColor = New RasterColor(255, 255, 255)
	///    command.Horizontal = False
	///    command.Run(image)
	///
	///    ' Save the image back to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 32)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002CB RID: 715
	public class ShearCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ShearCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="angle">The angle of slant in hundredths of degrees.</param>
		/// <param name="horizontal">The direction of the slant.</param>
		/// <param name="fillColor">The fill color.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ShearCommand" />.</example>
		// Token: 0x06000A28 RID: 2600 RVA: 0x0001A974 File Offset: 0x00019D74
		public ShearCommand(int angle, [MarshalAs(UnmanagedType.U1)] bool horizontal, RasterColor fillColor)
		{
			this.a = angle;
			this.a = horizontal;
			this.a = fillColor;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ShearCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>This command does not support 32-bit grayscale images.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ShearCommand" />.</example>
		// Token: 0x06000A29 RID: 2601 RVA: 0x0001A930 File Offset: 0x00019D30
		public ShearCommand()
		{
			this.a = 1500;
			this.a = true;
			RasterColor rasterColor = new RasterColor(255, 255, 255);
			this.a = rasterColor;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000A2A RID: 2602 RVA: 0x0001A8A0 File Offset: 0x00019CA0
		public override string ToString()
		{
			return "Shear";
		}

		/// <summary>Gets or sets the angle of slant. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The angle of slant.</value>
		/// <remarks>
		///       Positive values are for clockwise angles; negative values are for counterclockwise angles. The angle is expressed in hundredths of
		///       degrees, with a limit of 4500 (45 degrees).
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ShearCommand" />.</example>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0001A8B4 File Offset: 0x00019CB4
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x0001A8C8 File Offset: 0x00019CC8
		public int Angle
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

		/// <summary>Gets or sets the direction of the slant. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true for horizontal shear, or false for vertical shear.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ShearCommand" />.</example>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0001A8DC File Offset: 0x00019CDC
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x0001A8F0 File Offset: 0x00019CF0
		public bool Horizontal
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

		/// <summary>Gets or sets the background fill color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The background fill color.</value>
		/// <remarks>Used to fill any new area created by the shear.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ShearCommand" />.</example>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x0001A904 File Offset: 0x00019D04
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x0001A91C File Offset: 0x00019D1C
		public RasterColor FillColor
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
		// Token: 0x06000A31 RID: 2609 RVA: 0x0001A99C File Offset: 0x00019D9C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor rasterColor = this.a;
				bool flag = this.a;
				int num = this.a;
				result = <Module>.L_ShearBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), num, flag ? 1 : 0, rasterColor.ColorRef);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Size);
			}
			return result;
		}

		// Token: 0x04000B58 RID: 2904
		private int a;

		// Token: 0x04000B59 RID: 2905
		private bool a;

		// Token: 0x04000B5A RID: 2906
		private RasterColor a;
	}
}
