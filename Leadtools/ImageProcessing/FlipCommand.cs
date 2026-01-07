using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Flips a <see cref="T:Leadtools.RasterImage" /> from top to bottom or from left to right. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Flipping|Rotating|Orientation</keywords>
	/// <remarks>
	///   <para>This command can flip an image from top to bottom (vertically) or from left to right (horizontally).</para>
	/// </remarks>
	/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
	/// <example>
	///   <para>This example will load an image and then flip it before saving it back to disk.</para>
	///   <code lang="VB">        Public Sub FlipCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim flipExamplesImage1 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_horizontal.bmp")
	///    Dim flipExamplesImage2 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_horizontal.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Flip the image horizontally (reverse)
	///    Dim cmd As FlipCommand = New FlipCommand()
	///    cmd.Horizontal = True
	///    cmd.Run(image)
	///
	///    ' Save the image to disk
	///    codecs.Save(image, flipExamplesImage1, RasterImageFormat.Bmp, 24)
	///
	///    ' Flip the image vertically
	///    cmd.Horizontal = False
	///    cmd.Run(image)
	///
	///    ' Save the image to disk
	///    codecs.Save(image, flipExamplesImage2, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void FlipCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string flipExamplesImage1 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_horizontal.bmp");
	///    string flipExamplesImage2 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_horizontal.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Flip the image horizontally (reverse)
	///    FlipCommand cmd = new FlipCommand();
	///    cmd.Horizontal = true;
	///    cmd.Run(image);
	///
	///    // Save the image to disk
	///    codecs.Save(
	///       image,
	///       flipExamplesImage1,
	///       RasterImageFormat.Bmp,
	///       24);
	///
	///    // Flip the image vertically
	///    cmd.Horizontal = false;
	///    cmd.Run(image);
	///
	///    // Save the image to disk
	///    codecs.Save(
	///       image,
	///       flipExamplesImage2,
	///       RasterImageFormat.Bmp,
	///       24);
	///
	///    // Clean up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void FlipCommandExample(RasterImage image, Stream destStream1, Stream destStream2)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Flip the image horizontally (reverse)
	///    FlipCommand cmd = new FlipCommand();
	///    cmd.Horizontal = true;
	///    cmd.Run(image);
	///
	///    // Save the image to disk
	///    codecs.Save(
	///       image,
	///       destStream1,
	///       RasterImageFormat.Bmp,
	///       24);
	///
	///    // Flip the image vertically
	///    cmd.Horizontal = false;
	///    cmd.Run(image);
	///
	///    // Save the image to disk
	///    codecs.Save(
	///       image,
	///       destStream2,
	///       RasterImageFormat.Bmp,
	///       24);
	///
	///    // Clean up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub FlipCommandExample(ByVal image As RasterImage, ByVal destStream1 As Stream, ByVal destStream2 As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Flip the image horizontally (reverse)
	///    Dim cmd As FlipCommand = New FlipCommand()
	///    cmd.Horizontal = True
	///    cmd.Run(image)
	///
	///    ' Save the image to disk
	///    codecs.Save(image, destStream1, RasterImageFormat.Bmp, 24)
	///
	///    ' Flip the image vertically
	///    cmd.Horizontal = False
	///    cmd.Run(image)
	///
	///    ' Save the image to disk
	///    codecs.Save(image, destStream2, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002C1 RID: 705
	public class FlipCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.FlipCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="horizontal">true to flip horizontally (left to right), false to flip vertically (top to bottom).</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009F4 RID: 2548 RVA: 0x0001A0A0 File Offset: 0x000194A0
		public FlipCommand([MarshalAs(UnmanagedType.U1)] bool horizontal)
		{
			this.a = horizontal;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.FlipCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///       Default value for the <see cref="P:Leadtools.ImageProcessing.FlipCommand.Horizontal" /> property is false.
		///       </remarks>
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.FlipCommand" /></example>
		// Token: 0x060009F5 RID: 2549 RVA: 0x0001A084 File Offset: 0x00019484
		public FlipCommand()
		{
			this.a = false;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009F6 RID: 2550 RVA: 0x0001A03C File Offset: 0x0001943C
		public override string ToString()
		{
			if (this.a)
			{
				return "Reverse";
			}
			return "Flip";
		}

		/// <summary>Specifies whether the image is to be flipped horizontally or vertically. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to flip the image horizontally (left to right), false to flip the image vertically (top to bottom).</value>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.ImageProcessing.FlipCommand" /></example>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x0001A05C File Offset: 0x0001945C
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x0001A070 File Offset: 0x00019470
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

		/// <exclude />
		// Token: 0x060009F9 RID: 2553 RVA: 0x0001A0BC File Offset: 0x000194BC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)bitmap.ToPointer();
				bool flag = this.a;
				int num;
				if (flag)
				{
					num = <Module>.L_IntReverseBitmap(ptr);
				}
				else
				{
					num = <Module>.L_IntFlipBitmap(ptr);
				}
				if (num == 1 && *(long*)(ptr + 196L / (long)sizeof(_BITMAPHANDLE)) != 0L)
				{
					changedFlags |= RasterImageChangedFlags.OverlaysInfo;
				}
				result = num;
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
				if (image.HasRegion)
				{
					changedFlags |= RasterImageChangedFlags.Region;
				}
			}
			return result;
		}

		// Token: 0x04000B3B RID: 2875
		private bool a;
	}
}
