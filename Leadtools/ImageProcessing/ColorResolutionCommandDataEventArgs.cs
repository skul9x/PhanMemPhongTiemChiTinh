using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Provides data for the <see cref="E:Leadtools.ImageProcessing.ColorResolutionCommand.Data">ColorResolutionCommand.Data</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para>This example will convert an image from 24 to 1 bits/pixel saving the data into an external image manually</para>
	///   <code lang="VB">        Public Sub ColorResolutionCommandDataEventArgsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_colorresData.bmp")
	///
	///    ' Load the source image from disk
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Create the destination image
	///    _row = 0
	///    _destImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, 1, RasterByteOrder.Rgb, RasterViewPerspective.TopLeft, Nothing, IntPtr.Zero, 0)
	///
	///    ' Color-res the image to 1 bits/pixel, we will save the data ourselves into
	///    ' the destination image
	///    Dim command As ColorResolutionCommand = New ColorResolutionCommand()
	///    command.BitsPerPixel = 1
	///    command.DitheringMethod = RasterDitheringMethod.FloydStein
	///    AddHandler command.Data, AddressOf command_Data
	///    command.Run(srcImage)
	///    RemoveHandler command.Data, AddressOf command_Data
	///
	///    ' Save it to disk
	///    codecs.Save(_destImage, destFileName, RasterImageFormat.Bmp, 4)
	///    _destImage.Dispose()
	///
	///    ' Clean Up
	///    srcImage.Dispose()
	/// End Sub
	///
	/// Private _destImage As RasterImage
	/// Private _row As Integer
	///
	/// Private Sub command_Data(ByVal sender As Object, ByVal e As ColorResolutionCommandDataEventArgs)
	///    ' Set the data into the destination image
	///    _destImage.SetRow(_row, e.Data, _destImage.BytesPerLine * e.Lines)
	///    _row += e.Lines
	///
	///    ' If you want the data in a managed buffer,
	///    ' you can do this
	///    ' byte[] data = new byte[_destImage.BytesPerLine * e.Lines];
	///    ' System.Runtime.InteropServices.Marshal.Copy(e.Data, data, 0, data.Length);
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void ColorResolutionCommandDataEventArgsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_colorresData.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // Create the destination image
	///    _row = 0;
	///    _destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       srcImage.Width,
	///       srcImage.Height,
	///       1,
	///       RasterByteOrder.Rgb,
	///       RasterViewPerspective.TopLeft,
	///       null,
	///       IntPtr.Zero,
	///       0);
	///
	///    // Color-res the image to 1 bits/pixel, we will save the data ourselves into
	///    // the destination image
	///    ColorResolutionCommand command = new ColorResolutionCommand();
	///    command.BitsPerPixel = 1;
	///    command.DitheringMethod = RasterDitheringMethod.FloydStein;
	///    command.Data += new EventHandler&lt;ColorResolutionCommandDataEventArgs&gt;(command_Data);
	///    command.Run(srcImage);
	///    command.Data -= new EventHandler&lt;ColorResolutionCommandDataEventArgs&gt;(command_Data);
	///
	///    // Save it to disk
	///    codecs.Save(_destImage, destFileName, RasterImageFormat.Bmp, 4);
	///    _destImage.Dispose();
	///
	///    // Clean Up
	///    srcImage.Dispose();
	/// }
	///
	/// RasterImage _destImage;
	/// int _row;
	///
	/// void command_Data(object sender, ColorResolutionCommandDataEventArgs e)
	/// {
	///    // Set the data into the destination image
	///    _destImage.SetRow(_row, e.Data, _destImage.BytesPerLine * e.Lines);
	///    _row += e.Lines;
	///
	///    // If you want the data in a managed buffer,
	///    // you can do this
	///    // byte[] data = new byte[_destImage.BytesPerLine * e.Lines];
	///    // System.Runtime.InteropServices.Marshal.Copy(e.Data, data, 0, data.Length);
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void ColorResolutionCommandDataEventArgsExample(RasterImage srcImage, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Create the destination image
	///    _row = 0;
	///    _destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       srcImage.Width,
	///       srcImage.Height,
	///       1,
	///       RasterByteOrder.Rgb,
	///       RasterViewPerspective.TopLeft,
	///       null,
	///       null,
	///       0);
	///
	///    // Color-res the image to 1 bits/pixel, we will save the data ourselves into
	///    // the destination image
	///    ColorResolutionCommand command = new ColorResolutionCommand();
	///    command.BitsPerPixel = 1;
	///    command.DitheringMethod = RasterDitheringMethod.FloydStein;
	///    command.Data += new EventHandler&lt;ColorResolutionCommandDataEventArgs&gt;(command_Data);
	///    command.Run(srcImage);
	///    command.Data -= new EventHandler&lt;ColorResolutionCommandDataEventArgs&gt;(command_Data);
	///
	///    // Save it to disk
	///    codecs.Save(_destImage, destStream, RasterImageFormat.Bmp, 4);
	///    _destImage.Dispose();
	///
	///    // Clean Up
	///    srcImage.Dispose();
	/// }
	///
	/// RasterImage _destImage;
	/// int _row;
	///
	/// void command_Data(object sender, ColorResolutionCommandDataEventArgs e)
	/// {
	///    // Set the data into the destination image
	///    _destImage.SetRow(_row, e.DataArray, 0, _destImage.BytesPerLine * e.Lines);
	///    _row += e.Lines;
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub ColorResolutionCommandDataEventArgsExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Create the destination image
	///    _row = 0
	///    _destImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, 1, RasterByteOrder.Rgb, RasterViewPerspective.TopLeft, Nothing, Nothing, 0)
	///
	///    ' Color-res the image to 1 bits/pixel, we will save the data ourselves into
	///    ' the destination image
	///    Dim command As ColorResolutionCommand = New ColorResolutionCommand()
	///    command.BitsPerPixel = 1
	///    command.DitheringMethod = RasterDitheringMethod.FloydStein
	///    AddHandler command.Data, AddressOf command_Data
	///    command.Run(srcImage)
	///    RemoveHandler command.Data, AddressOf command_Data
	///
	///    ' Save it to disk
	///    codecs.Save(_destImage, destStream, RasterImageFormat.Bmp, 4)
	///    _destImage.Dispose()
	///
	///    ' Clean Up
	///    srcImage.Dispose()
	/// End Sub
	///
	/// Private _destImage As RasterImage
	/// Private _row As Integer
	///
	/// Private Sub command_Data(ByVal sender As Object, ByVal e As ColorResolutionCommandDataEventArgs)
	///    ' Set the data into the destination image
	///    _destImage.SetRow(_row, e.DataArray, 0, _destImage.BytesPerLine * e.Lines)
	///    _row += e.Lines
	/// End Sub</code>
	/// </example>
	// Token: 0x02000267 RID: 615
	public class ColorResolutionCommandDataEventArgs : EventArgs
	{
		// Token: 0x060008E2 RID: 2274 RVA: 0x0001939C File Offset: 0x0001879C
		internal ColorResolutionCommandDataEventArgs(RasterImage image, int lines, IntPtr data)
		{
			this.a = image;
			this.a = lines;
			this.a = data;
			this.a = false;
			this.a = null;
		}

		/// <summary>Gets the source image being converted. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The source <see cref="T:Leadtools.RasterImage" />being converted.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x00006CA0 File Offset: 0x000060A0
		public RasterImage Image
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the number of lines in the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs.Data" /> or <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs.DataArray" />buffers. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The number of lines in the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs.Data" /> or <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs.DataArray" />buffers.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs" /></example>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x00006CB4 File Offset: 0x000060B4
		public int Lines
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the unmanaged buffer containing one or more lines of output image data that the command has already converted. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       The buffer containing one or more lines of output image data that the command has already converted.
		///       </value>
		/// <remarks>
		///   <para>This property returns the data in an unmanaged buffer.  You can use the <see cref="M:System.Runtime.InteropServices.Marshal.Copy(System.IntPtr,System.Byte[],System.Int32,System.Int32)">Marshal.Copy</see> method to copy this
		///       data to a managed buffer.</para>
		///   <para>To get the data in a managed array, use the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs.DataArray" /> property.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs" /></example>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x00006CC8 File Offset: 0x000060C8
		public IntPtr Data
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets the managed buffer containing one or more lines of output image data that the command has already converted. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The buffer containing one or more lines of output image data that the command has already converted.
		///       </value>
		/// <remarks>
		///   <para>This property returns the data in a managed buffer. To get the data in an unmanaged buffer, use the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs.Data" /> property.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs" /></example>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x000193D4 File Offset: 0x000187D4
		public byte[] DataArray
		{
			get
			{
				if (this.a == null && this.a != null && this.a != IntPtr.Zero)
				{
					int num = this.a;
					if (num > 0)
					{
						uint num2 = (uint)(this.a.BytesPerLine * num);
						byte[] destination = new byte[num2];
						this.a = destination;
						Marshal.Copy(this.a, destination, 0, (int)num2);
					}
				}
				return this.a;
			}
		}

		/// <summary>Gets or sets a value indicating whether to abort the color resolution command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to abort the color resolution command, false to continue.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs" /></example>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00006CE0 File Offset: 0x000060E0
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x00006CF4 File Offset: 0x000060F4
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

		// Token: 0x04000850 RID: 2128
		private RasterImage a;

		// Token: 0x04000851 RID: 2129
		private int a;

		// Token: 0x04000852 RID: 2130
		private IntPtr a;

		// Token: 0x04000853 RID: 2131
		private bool a;

		// Token: 0x04000854 RID: 2132
		private byte[] a;
	}
}
