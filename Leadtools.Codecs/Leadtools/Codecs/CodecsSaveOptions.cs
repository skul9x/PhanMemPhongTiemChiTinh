using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides access to generic file save options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
	// Token: 0x0200020F RID: 527
	public class CodecsSaveOptions
	{
		// Token: 0x06000574 RID: 1396 RVA: 0x0001D678 File Offset: 0x0001CA78
		internal CodecsSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._markers = false;
			this._tags = false;
			this._geoKeys = false;
			this._comments = false;
			this._retrieveDataFromImage = false;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsSaveOptions()
		{
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001D1FC File Offset: 0x0001C5FC
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Save.Markers", this._markers);
			CodecsOptionsSerializer.WriteOption(dic, "Save.Tags", this._tags);
			CodecsOptionsSerializer.WriteOption(dic, "Save.GeoKeys", this._geoKeys);
			CodecsOptionsSerializer.WriteOption(dic, "Save.Comments", this._comments);
			CodecsOptionsSerializer.WriteOption(dic, "Save.RetrieveDataFromImage", this._retrieveDataFromImage);
			string value = new string((char*)(this._owner.SaveFileOption + 1084L / (long)sizeof(_SAVEFILEOPTION)));
			CodecsOptionsSerializer.WriteOption(dic, "Save.Password", value);
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 262144) == 262144) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Save.MotorolaOrder", (byte)num != 0);
			int num2 = ((this._owner.SaveFlags & 1U) == 1U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Save.FixedPalette", (byte)num2 != 0);
			int num3 = ((this._owner.SaveFlags & 2U) == 2U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Save.OptimizedPalette", (byte)num3 != 0);
			int num4 = ((this._owner.SaveFlags & 8U) == 8U) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Save.GrayOutput", (byte)num4 != 0);
			int num5 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 134217728) == 134217728) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Save.UseImageDitheringMethod", (byte)num5 != 0);
			int num6 = ((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 16) == 16) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Save.InitAlpha", (byte)num6 != 0);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001D36C File Offset: 0x0001C76C
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			bool markers = this._markers;
			this._markers = CodecsOptionsSerializer.ReadOption(dic, "Lave.Markers", markers);
			bool tags = this._tags;
			this._tags = CodecsOptionsSerializer.ReadOption(dic, "Lave.Tags", tags);
			bool geoKeys = this._geoKeys;
			this._geoKeys = CodecsOptionsSerializer.ReadOption(dic, "Lave.GeoKeys", geoKeys);
			bool comments = this._comments;
			this._comments = CodecsOptionsSerializer.ReadOption(dic, "Lave.Comments", comments);
			bool retrieveDataFromImage = this._retrieveDataFromImage;
			this._retrieveDataFromImage = CodecsOptionsSerializer.ReadOption(dic, "Lave.RetrieveDataFromImage", retrieveDataFromImage);
			string defaultValue = new string((char*)(this._owner.SaveFileOption + 1084L / (long)sizeof(_SAVEFILEOPTION)));
			Tools.CopyString(CodecsOptionsSerializer.ReadOption(dic, "Lave.Password", defaultValue), (char*)(this._owner.SaveFileOption + 1084L / (long)sizeof(_SAVEFILEOPTION)), 255UL);
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 262144) == 262144) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Lave.MotorolaOrder", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag)
			{
				num2 |= 262144U;
			}
			else
			{
				num2 &= 4294705151U;
			}
			*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num2;
			int num3 = ((this._owner.SaveFlags & 1U) == 1U) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Lave.FixedPalette", (byte)num3 != 0);
			CodecsOptions owner2 = this._owner;
			uint num4 = owner2.SaveFlags;
			if (flag2)
			{
				num4 |= 1U;
			}
			else
			{
				num4 &= 4294967294U;
			}
			owner2.SaveFlags = num4;
			int num5 = ((this._owner.SaveFlags & 2U) == 2U) ? 1 : 0;
			bool flag3 = CodecsOptionsSerializer.ReadOption(dic, "Lave.OptimizedPalette", (byte)num5 != 0);
			CodecsOptions owner3 = this._owner;
			uint num6 = owner3.SaveFlags;
			if (flag3)
			{
				num6 |= 2U;
			}
			else
			{
				num6 &= 4294967293U;
			}
			owner3.SaveFlags = num6;
			int num7 = ((this._owner.SaveFlags & 8U) == 8U) ? 1 : 0;
			bool flag4 = CodecsOptionsSerializer.ReadOption(dic, "Lave.GrayOutput", (byte)num7 != 0);
			CodecsOptions owner4 = this._owner;
			uint num8 = owner4.SaveFlags;
			if (flag4)
			{
				num8 |= 8U;
			}
			else
			{
				num8 &= 4294967287U;
			}
			owner4.SaveFlags = num8;
			int num9 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 134217728) == 134217728) ? 1 : 0;
			bool flag5 = CodecsOptionsSerializer.ReadOption(dic, "Lave.UseImageDitheringMethod", (byte)num9 != 0);
			CodecsOptions owner5 = this._owner;
			uint num10 = (uint)(*(int*)(owner5.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag5)
			{
				num10 |= 134217728U;
			}
			else
			{
				num10 &= 4160749567U;
			}
			*(int*)(owner5.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num10;
			int num11 = ((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 16) == 16) ? 1 : 0;
			bool flag6 = CodecsOptionsSerializer.ReadOption(dic, "Lave.InitAlpha", (byte)num11 != 0);
			CodecsOptions owner6 = this._owner;
			uint num12 = (uint)(*(int*)(owner6.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag6)
			{
				num12 |= 16U;
			}
			else
			{
				num12 &= 4294967279U;
			}
			*(int*)(owner6.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (int)num12;
		}

		/// <summary>Intializes this instance of <see cref="T:Leadtools.Codecs.CodecsSaveOptions" /> to the default values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x06000578 RID: 1400 RVA: 0x0001D6B8 File Offset: 0x0001CAB8
		public void Reset()
		{
			this._owner.ResetSaveFileOption(1);
			this._markers = false;
			this._tags = false;
			this._geoKeys = false;
			this._comments = false;
			this._retrieveDataFromImage = false;
		}

		/// <summary>Enables or disables saving metadata markers during file save. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save any existing metadata markers.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00006624 File Offset: 0x00005A24
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00006638 File Offset: 0x00005A38
		public bool Markers
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._markers;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._markers = value;
			}
		}

		/// <summary>Enables or disables saving metadata tags during file save. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save any existing metadata tags.</value>
		/// <remarks>When LEADTOOLS saves an image that contains tags, the tags are always written first and the image data afterwards. This order is not configurable.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0000664C File Offset: 0x00005A4C
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00006660 File Offset: 0x00005A60
		public bool Tags
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._tags;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._tags = value;
			}
		}

		/// <summary>Enables or disables saving GeoKey metadata during file save. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save any existing GeoKey metadata.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00006674 File Offset: 0x00005A74
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00006688 File Offset: 0x00005A88
		public bool GeoKeys
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._geoKeys;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._geoKeys = value;
			}
		}

		/// <summary>Enables or disables saving metadata comments during file save. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save any existing metadata comments.</value>
		/// <remarks>When LEADTOOLS saves an image that contains tags, the tags are always written first and the image data 
		///       afterwards. This order is not configurable. LEADTOOLS treats non-image data as comments. For information about using 
		///       this function to support FlashPix, refer to <see cref="T:L.Topics.ImplementingExtendedFlashPixSupport">Implementing Extended FlashPix Support</see> .
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0000669C File Offset: 0x00005A9C
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x000066B0 File Offset: 0x00005AB0
		public bool Comments
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._comments;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._comments = value;
			}
		}

		/// <summary>Gets or sets a value that indicate whether to automatically populate the scanline buffers in <see cref="T:Leadtools.Codecs.CodecsSaveImageEventArgs" /> when using
		///       the <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to automatically populate the scanline buffers in <see cref="T:Leadtools.Codecs.CodecsSaveImageEventArgs" /> when using
		///       the <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see> event, or <strong>false</strong> to make the user
		///       responsible for populating the scanline buffers. Default value is <strong>false</strong>.</value>
		/// <remarks>
		///   <para>The <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" /> property works as the input and output buffer containing the image data to save. If
		///       the value of <see cref="P:Leadtools.Codecs.CodecsSaveOptions.RetrieveDataFromImage" /> is set to <strong>false</strong> (the default), then the user
		///       is always responsible for providing the image data by setting in <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" />. If the value of <see cref="P:Leadtools.Codecs.CodecsSaveOptions.RetrieveDataFromImage" /> is set to
		///       <strong>true</strong>, then the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will populate the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" /> prior to raising this event. The user
		///       can then inspect or modify the scanlines data or simple ignore it to save the original image data as is.</para>
		///   <para>Notice that on either case, the user must provide the scanline data in the source image original format (stored in the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Image" />
		///       property. The <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will then convert this data to the appropriate output format if needed, for example, if
		///       the user instructed the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object to save the image in a different file format than the original image.</para>
		/// </remarks>
		/// <example>
		///   <para>
		///     <para>The following example shows how to use <see cref="P:Leadtools.Codecs.CodecsSaveOptions.RetrieveDataFromImage" /> to:</para>
		///     <para>
		///       <list type="number">
		///         <item>
		///           <description>Save the image without instructing <see cref="T:Leadtools.Codecs.RasterCodecs" /> to automatically populate the data.
		///       Resulting in an output file with a blank image.</description>
		///         </item>
		///         <item>
		///           <description>Save the image while <see cref="T:Leadtools.Codecs.RasterCodecs" /> to automatically populate the data.
		///       Resulting in a correct output image.</description>
		///         </item>
		///         <item>
		///           <description>Save the image with <see cref="T:Leadtools.Codecs.RasterCodecs" /> automatically generating the data then manipulating it to generate
		///       an output file that is an invert of the original image.</description>
		///         </item>
		///       </list>
		///     </para>
		///   </para>
		///   <code lang="VB">      Private myMode As Integer
		/// Public Sub RetrieveDataFromImageExample()
		///
		///    Using codecs As New RasterCodecs()
		///       Dim srcFile As String = Path.Combine(LEAD_VARS.ImagesDir, "Sample1.cmp")
		///       Dim blankFile As String = Path.Combine(LEAD_VARS.ImagesDir, "Sample1_Blank.bmp")
		///       Dim defaultFile As String = Path.Combine(LEAD_VARS.ImagesDir, "Sample1_Default.bmp")
		///       Dim invertedFile As String = Path.Combine(LEAD_VARS.ImagesDir, "Sample1_Inverted.bmp")
		///
		///       ' Load the source image
		///       Using image As RasterImage = codecs.Load(srcFile)
		///          ' Subscribe to the SaveImage event
		///          AddHandler codecs.SaveImage, AddressOf codecs_SaveImage
		///
		///          ' First, set RetrieveDataFromImage to false and save
		///          ' This should generate a blank image
		///          myMode = 0
		///          codecs.Options.Save.RetrieveDataFromImage = False
		///          codecs.Save(image, blankFile, RasterImageFormat.Bmp, 24)
		///
		///          ' Next, set RetrieveDataFromImage to true but do not
		///          ' change the data, this should generate the correct image and is the equivalant
		///          ' to calling Save without subscribing to SaveImage
		///          myMode = 1
		///          codecs.Options.Save.RetrieveDataFromImage = True
		///          codecs.Save(image, defaultFile, RasterImageFormat.Bmp, 24)
		///
		///          ' Finally, leave RetrieveDataFromImage as true but change the data by inverting
		///          ' the scanlines, this should generate an inverted image
		///          myMode = 2
		///          codecs.Save(image, invertedFile, RasterImageFormat.Bmp, 24)
		///
		///          RemoveHandler codecs.SaveImage, AddressOf codecs_SaveImage
		///       End Using
		///    End Using
		///
		/// End Sub
		///
		/// Private Sub codecs_SaveImage(ByVal sender As Object, ByVal e As CodecsSaveImageEventArgs)
		///    ' This example works with 24 bpp images only
		///    Debug.Assert(e.Image.BitsPerPixel = 24)
		///
		///    Select Case myMode
		///       Case 0
		///          ' Do not do anything
		///
		///       Case 1
		///          ' Do not do anything
		///
		///       Case 2
		///          ' Invert the image data
		///          Dim scanlineLength As Integer = e.Image.BytesPerLine
		///          Dim scanline(scanlineLength - 1) As Byte
		///
		///          ' Loop through all the scanlines in the data
		///          For y As Integer = 0 To e.Lines - 1
		///             ' Get this row
		///             e.Buffer.GetData(y * scanlineLength, scanline, 0, scanlineLength)
		///
		///             ' Process it by inverting every pixel data
		///             For x As Integer = 0 To scanlineLength - 1
		///                scanline(x) = CByte(255 - scanline(x))
		///             Next
		///
		///             ' Copy it back to the event buffer
		///             e.Buffer.SetData(y * scanlineLength, scanline, 0, scanlineLength)
		///          Next
		///    End Select
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      private int myMode;
		/// public void RetrieveDataFromImageExample()
		/// {
		///    using(RasterCodecs codecs = new RasterCodecs())
		///    {
		///       string srcFile = Path.Combine(LEAD_VARS.ImagesDir, "Sample1.cmp");
		///       string blankFile = Path.Combine(LEAD_VARS.ImagesDir, "Sample1_Blank.bmp");
		///       string defaultFile = Path.Combine(LEAD_VARS.ImagesDir, "Sample1_Default.bmp");
		///       string invertedFile = Path.Combine(LEAD_VARS.ImagesDir, "Sample1_Inverted.bmp");
		///
		///       // Load the source image
		///       using(RasterImage image = codecs.Load(srcFile))
		///       {
		///          // Subscribe to the SaveImage event
		///          codecs.SaveImage += new EventHandler&lt;CodecsSaveImageEventArgs&gt;(codecs_SaveImage);
		///
		///          // First, set RetrieveDataFromImage to false and save
		///          // This should generate a blank image
		///          myMode = 0;
		///          codecs.Options.Save.RetrieveDataFromImage = false;
		///          codecs.Save(image, blankFile, RasterImageFormat.Bmp, 24);
		///
		///          // Next, set RetrieveDataFromImage to true but do not
		///          // change the data, this should generate the correct image and is the equivalant
		///          // to calling Save without subscribing to SaveImage
		///          myMode = 1;
		///          codecs.Options.Save.RetrieveDataFromImage = true;
		///          codecs.Save(image, defaultFile, RasterImageFormat.Bmp, 24);
		///
		///          // Finally, leave RetrieveDataFromImage as true but change the data by inverting
		///          // the scanlines, this should generate an inverted image
		///          myMode = 2;
		///          codecs.Save(image, invertedFile, RasterImageFormat.Bmp, 24);
		///
		///          codecs.SaveImage -= new EventHandler&lt;CodecsSaveImageEventArgs&gt;(codecs_SaveImage);
		///       }
		///    }
		/// }
		///
		/// private void codecs_SaveImage(object sender, CodecsSaveImageEventArgs e)
		/// {
		///    // This example works with 24 bpp images only
		///    Debug.Assert(e.Image.BitsPerPixel == 24);
		///
		///    switch(myMode)
		///    {
		///       case 0:
		///          // Do not do anything
		///          break;
		///
		///       case 1:
		///          // Do not do anything
		///          break;
		///
		///       case 2:
		///          // Invert the image data
		///          {
		///             int scanlineLength = e.Image.BytesPerLine;
		///             byte[] scanline = new byte[scanlineLength];
		///
		///             // Loop through all the scanlines in the data
		///             for(int y = 0; y &lt; e.Lines; y++)
		///             {
		///                // Get this row
		///                e.Buffer.GetData(y * scanlineLength, scanline, 0, scanlineLength);
		///
		///                // Process it by inverting every pixel data
		///                for(int x = 0; x &lt; scanlineLength; x++)
		///                {
		///                   scanline[x] = (byte)(255 - scanline[x]);
		///                }
		///
		///                // Copy it back to the event buffer
		///                e.Buffer.SetData(y * scanlineLength, scanline, 0, scanlineLength);
		///             }
		///          }
		///          break;
		///    }
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		/// </example>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x000066C4 File Offset: 0x00005AC4
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x000066D8 File Offset: 0x00005AD8
		public bool RetrieveDataFromImage
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._retrieveDataFromImage;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._retrieveDataFromImage = value;
			}
		}

		/// <summary>Gets or sets the password used when saving encrypted files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The password used when saving encrypted files.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001D6F8 File Offset: 0x0001CAF8
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0001D71C File Offset: 0x0001CB1C
		public unsafe string Password
		{
			get
			{
				return new string((char*)(this._owner.SaveFileOption + 1084L / (long)sizeof(_SAVEFILEOPTION)));
			}
			set
			{
				Tools.CopyString(value, (char*)(this._owner.SaveFileOption + 1084L / (long)sizeof(_SAVEFILEOPTION)), 255UL);
			}
		}

		/// <summary>Enables or disables saving the file as Motorola byte order when possible. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save the file using Motorola byte order, false to save the file using Intel byte order.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0001D748 File Offset: 0x0001CB48
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0001D778 File Offset: 0x0001CB78
		public unsafe bool MotorolaOrder
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 262144) == 262144) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 262144U;
				}
				else
				{
					num &= 4294705151U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Gets the resolutions to save when saving multi-resolution files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>An array of <see cref="T:Leadtools.LeadSize" /> structures indicating the resolutions to save.</returns>
		/// <remarks>
		///   <para>Currently, this only works with the JBIG format.</para>
		///   <para>For JBIG, the maximum number of resolutions that can be saved is 29.</para>
		///   <para>For a JBIG file, the values of different resolutions are implied because the dimensions of each resolution layer are
		///       half the dimensions of the one directly above it.</para>
		///   <para>
		///     <see cref="M:Leadtools.Codecs.CodecsSaveOptions.GetResolutions" /> and <see cref="M:Leadtools.Codecs.CodecsSaveOptions.SetResolutions(Leadtools.LeadSize[])" /> are used to determine the highest resolution layer
		///       which will be saved in a file. You can fill the array with an actual width and height, or you can fill either the width or
		///       height with a valid value, and specify 0 for the other dimension to allow Leadtools to calculate that dimension based on
		///       the image's aspect ratio during the next save operation.  Note that for JBIG, all the values set in the array are stored,
		///       but only the first item is used during an actual file save process.</para>
		///   <para>Ex.</para>
		///   <para>
		///     <code>
		///         uCount = 3
		///         Resolution[0].Width = 800
		///         Resolution[0].Height = 0
		///       </code>
		///   </para>
		///   <para>If you then save an image that is 1600 x 1200, the resolutions that are stored in the file would be:</para>
		///   <para>
		///     <code>
		///          800 x 600
		///          400 x 300
		///          200 x 150
		///       </code>
		///   </para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing JBIG Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x06000587 RID: 1415 RVA: 0x0001D7C0 File Offset: 0x0001CBC0
		public unsafe LeadSize[] GetResolutions()
		{
			uint num = 0U;
			int code = <Module>.L_GetSaveResolution(&num, null);
			RasterException.CheckErrorCode(code);
			if (num > 0U)
			{
				_DIMENSION* ptr = <Module>.new[]((ulong)num * 8UL, ref <Module>.std.nothrow);
				if (ptr != null)
				{
					LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 438, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				_DIMENSION* ptr2 = ptr;
				if (ptr == null)
				{
					throw new RasterException(RasterExceptionCode.NoMemory);
				}
				try
				{
					code = <Module>.L_GetSaveResolution(&num, ptr);
					RasterException.CheckErrorCode(code);
					return Tools.DimensionToSize(ptr, num);
				}
				finally
				{
					if (ptr2 != null)
					{
						LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 451, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						<Module>.delete[]((void*)ptr2);
					}
				}
			}
			return null;
		}

		/// <summary>Sets the resolutions to save when saving multi-resolution files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="resolutions">An array of <see cref="T:Leadtools.LeadSize" /> structures indicating the resolutions to save.</param>
		/// <remarks>
		///   <para>Currently, this only works with the JBIG format.</para>
		///   <para>For JBIG, the maximum number of resolutions that can be saved is 29.</para>
		///   <para>For a JBIG file, the values of different resolutions are implied because the dimensions of each resolution layer are
		///       half the dimensions of the one directly above it.</para>
		///   <para>
		///     <see cref="M:Leadtools.Codecs.CodecsSaveOptions.GetResolutions" /> and <see cref="M:Leadtools.Codecs.CodecsSaveOptions.SetResolutions(Leadtools.LeadSize[])" /> are used to determine the highest resolution layer
		///       which will be saved in a file. You can fill the array with an actual width and height, or you can fill either the width or
		///       height with a valid value, and specify 0 for the other dimension to allow Leadtools to calculate that dimension based on
		///       the image's aspect ratio during the next save operation.  Note that for JBIG, all the values set in the array are stored,
		///       but only the first item is used during an actual file save process.</para>
		///   <para>Ex.</para>
		///   <para>
		///     <code>
		///         uCount = 3
		///         Resolution[0].Width = 800
		///         Resolution[0].Height = 0
		///       </code>
		///   </para>
		///   <para>If you then save an image that is 1600 x 1200, the resolutions that are stored in the file would be:</para>
		///   <para>
		///     <code>
		///          800 x 600
		///          400 x 300
		///          200 x 150
		///       </code>
		///   </para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing JBIG Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x06000588 RID: 1416 RVA: 0x0001D86C File Offset: 0x0001CC6C
		public unsafe void SetResolutions(LeadSize[] resolutions)
		{
			_DIMENSION* ptr = Tools.SizeToDimension(resolutions);
			try
			{
				int num;
				if (resolutions != null)
				{
					num = resolutions.Length;
				}
				else
				{
					num = 0;
				}
				RasterException.CheckErrorCode(<Module>.L_SetSaveResolution((uint)num, ptr));
			}
			finally
			{
				if (ptr != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 470, (char*)(&<Module>.??_C@_1DG@LELIEKLE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAO?$AAp?$AAt?$AAi?$AAo?$AAn?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					<Module>.delete[]((void*)ptr);
				}
			}
		}

		/// <summary>Enables or disables saving the file using the LEAD fixed palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to force the saved image to use the LEAD fixed palette.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0001D8D4 File Offset: 0x0001CCD4
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0001D8F4 File Offset: 0x0001CCF4
		public bool FixedPalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.SaveFlags & 1U) == 1U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.SaveFlags;
				if (value)
				{
					num |= 1U;
				}
				else
				{
					num &= 4294967294U;
				}
				owner.SaveFlags = num;
			}
		}

		/// <summary>Enables or disables saving the file using an optimized palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to force the image to be saved using an optimized palette.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0001D924 File Offset: 0x0001CD24
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0001D944 File Offset: 0x0001CD44
		public bool OptimizedPalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.SaveFlags & 2U) == 2U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.SaveFlags;
				if (value)
				{
					num |= 2U;
				}
				else
				{
					num &= 4294967293U;
				}
				owner.SaveFlags = num;
			}
		}

		/// <summary>Enables or disables saving a TIFF or PNG file as grayscale, without a palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to force the output TIFF or PNG file to be saved as grayscale, without a palette</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001D974 File Offset: 0x0001CD74
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x0001D994 File Offset: 0x0001CD94
		public bool GrayOutput
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((this._owner.SaveFlags & 8U) == 8U) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = owner.SaveFlags;
				if (value)
				{
					num |= 8U;
				}
				else
				{
					num &= 4294967287U;
				}
				owner.SaveFlags = num;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use the image
		///       <see cref="P:Leadtools.RasterImage.DitheringMethod">RasterImage.DitheringMethod</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to use the image <see cref="P:Leadtools.RasterImage.DitheringMethod">RasterImage.DitheringMethod</see>;
		///       otherwise, false.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001D9C4 File Offset: 0x0001CDC4
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0001D9F4 File Offset: 0x0001CDF4
		public unsafe bool UseImageDitheringMethod
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 134217728) == 134217728) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 134217728U;
				}
				else
				{
					num &= 4160749567U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Indicates whether or not to initialize the alpha channel when saving images as 32 or 64-bit. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to set the alpha channel to ones (0xFF for 8-bit and OxFFFF for 16-bit), false to set the alpha channel to zeros.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsOptions" />.</example>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001DA3C File Offset: 0x0001CE3C
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0001DA68 File Offset: 0x0001CE68
		public unsafe bool InitAlpha
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) & 16) == 16) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 16U;
				}
				else
				{
					num &= 4294967279U;
				}
				*(int*)(owner.SaveFileOption + 1606L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x04000723 RID: 1827
		private CodecsOptions _owner;

		// Token: 0x04000724 RID: 1828
		private bool _markers;

		// Token: 0x04000725 RID: 1829
		private bool _tags;

		// Token: 0x04000726 RID: 1830
		private bool _geoKeys;

		// Token: 0x04000727 RID: 1831
		private bool _comments;

		// Token: 0x04000728 RID: 1832
		private bool _retrieveDataFromImage;
	}
}
