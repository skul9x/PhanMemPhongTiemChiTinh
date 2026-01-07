using System;
using System.Runtime.InteropServices;
using System.Text;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	/// <summary>Provides functionality for getting information about image files supported by
	///       LEADTOOLS. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <strong>Note:</strong> For information about loading PDF files, refer to
	///           <see cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plugin Features</see>.
	///       </remarks>
	/// <seealso cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading and Saving Large Tiff Files</seealso>
	/// <seealso cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</seealso>
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <seealso cref="T:Leadtools.Codecs.CodecsPdfLoadOptions">CodecsPdfLoadOptions</seealso>
	/// <seealso cref="T:Leadtools.Codecs.CodecsPdfOptions">CodecsPdfOptions</seealso>
	/// <seealso cref="T:Leadtools.Codecs.CodecsPdfSaveOptions">CodecsPdfSaveOptions</seealso>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsImageInfoExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    ' try a GIF
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "eye.gif")
	///    Dim info As CodecsImageInfo = codecs.GetInformation(srcFileName, True)
	///    Console.WriteLine("Information for: {0}", srcFileName)
	///    Console.WriteLine(String.Format("BitsPerPixel: {0}", info.BitsPerPixel))
	///    Console.WriteLine(String.Format("BytesPerLine: {0}", info.BytesPerLine))
	///    Console.WriteLine(String.Format("ColorSpace: {0}", info.ColorSpace.ToString()))
	///    Console.WriteLine(String.Format("Compresion: {0}", info.Compression))
	///    Console.WriteLine(String.Format("Fax: {0}", info.Fax))
	///    Console.WriteLine(String.Format("Format: {0}", info.Format))
	///    If info.Gif.HasAnimationBackground Then
	///       Console.WriteLine(String.Format("Gif.AnimationBackground: {0}", info.Gif.AnimationBackground.ToString()))
	///    End If
	///    Console.WriteLine(String.Format("Gif.AnimationHeight: {0}", info.Gif.AnimationHeight))
	///    Console.WriteLine(String.Format("Gif.AnimationWidth: {0}", info.Gif.AnimationWidth))
	///    If info.Gif.HasAnimationLoop Then
	///       Console.WriteLine(String.Format("Gif.AnimationLoop: {0}", info.Gif.AnimationLoop.ToString()))
	///    End If
	///    If info.Gif.HasAnimationPalette Then
	///       Dim pal As RasterColor() = info.Gif.GetAnimationPalette()
	///       Console.WriteLine("GifAnimationPalette:" &amp; Constants.vbLf)
	///       Dim x As Integer = 0
	///       Do While x &lt; pal.Length
	///          Console.Write("{0},", pal(x))
	///          x += 1
	///       Loop
	///       Console.WriteLine(Constants.vbLf)
	///    End If
	///    Console.WriteLine(String.Format("Gif.IsInterlaced: {0}", info.Gif.IsInterlaced.ToString()))
	///    Console.WriteLine(String.Format("PageNumber: {0}", info.PageNumber))
	///    Console.WriteLine(String.Format("TotalPages: {0}", info.TotalPages))
	///
	///    ' try a FAX TIFF
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "OCR1.TIF")
	///    info = codecs.GetInformation(srcFileName, True)
	///    Console.WriteLine("Information for: {0}", srcFileName)
	///    Console.WriteLine(String.Format("Width: {0}", info.Width))
	///    Console.WriteLine(String.Format("Height: {0}", info.Height))
	///    Console.WriteLine(String.Format("IsLink: {0}", info.IsLink.ToString()))
	///    Console.WriteLine(String.Format("IsRotated: {0}", info.IsRotated.ToString()))
	///    Console.WriteLine(String.Format("Fax.IsCompressed: {0}", info.Fax.IsCompressed.ToString()))
	///    If info.HasResolution Then
	///       Console.WriteLine(String.Format("X Resolution: {0}", info.XResolution))
	///       Console.WriteLine(String.Format("Y Resolution: {0}", info.YResolution))
	///    End If
	///    Console.WriteLine(String.Format("Tiff.HasNoPalette: {0}", info.Tiff.HasNoPalette.ToString()))
	///    Console.WriteLine(String.Format("Tiff.ImageFileDirectoryOffset: {0}", info.Tiff.ImageFileDirectoryOffset.ToString()))
	///    Console.WriteLine(String.Format("Tiff.IsImageFileDirectoryOffsetValid: {0}", info.Tiff.IsImageFileDirectoryOffsetValid.ToString()))
	///
	///    ' try a PNG
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "compression.png")
	///    info = codecs.GetInformation(srcFileName, True)
	///    Console.WriteLine("Information for: {0}", srcFileName)
	///    Console.WriteLine(String.Format("HasAlpha: {0}", info.HasAlpha.ToString()))
	///
	///    ' try a DICOM
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.dcm")
	///    info = codecs.GetInformation(srcFileName, True)
	///    Console.WriteLine("Information for: {0}", srcFileName)
	///    Console.WriteLine(String.Format("IsSigned: {0}", info.IsSigned.ToString()))
	///
	///    ' try a JPEG
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "cannon.jpg")
	///    info = codecs.GetInformation(srcFileName, True)
	///    Console.WriteLine("Information for: {0}", srcFileName)
	///    Console.WriteLine(String.Format("Name: {0}", info.Name))
	///    Console.WriteLine(String.Format("Jpeg.HasStamp: {0}", info.Jpeg.HasStamp.ToString()))
	///    Console.WriteLine(String.Format("Jpeg.IsLossless: {0}", info.Jpeg.IsLossless.ToString()))
	///    Console.WriteLine(String.Format("Jpeg.IsProgressive: {0}", info.Jpeg.IsProgressive.ToString()))
	///    Console.WriteLine(String.Format("Order: {0}", info.Order.ToString()))
	///    Console.WriteLine(String.Format("SizeDisk: {0}", info.SizeDisk))
	///    Console.WriteLine(String.Format("SizeMemory: {0}", info.SizeMemory))
	///
	///    ' try a PSD
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.psd")
	///    info = codecs.GetInformation(srcFileName, True)
	///    Console.WriteLine("Information for: {0}", srcFileName)
	///    Console.WriteLine(String.Format("Psd.Layers: {0}", info.Psd.Layers))
	///
	///    ' try a BMP
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Ulay1.bmp")
	///    info = codecs.GetInformation(srcFileName, True)
	///    Console.WriteLine("Information for: {0}", srcFileName)
	///    Console.WriteLine(String.Format("ViewPerspective: {0}", info.ViewPerspective))
	///
	///    ' Clean up
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsImageInfoExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    // try a GIF
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "eye.gif");
	///    CodecsImageInfo info = codecs.GetInformation(srcFileName, true);
	///    Console.WriteLine("Information for: {0}", srcFileName);
	///    Console.WriteLine(string.Format("BitsPerPixel: {0}", info.BitsPerPixel));
	///    Console.WriteLine(string.Format("BytesPerLine: {0}", info.BytesPerLine));
	///    Console.WriteLine(string.Format("ColorSpace: {0}", info.ColorSpace.ToString()));
	///    Console.WriteLine(string.Format("Compresion: {0}", info.Compression));
	///    Console.WriteLine(string.Format("Fax: {0}", info.Fax));
	///    Console.WriteLine(string.Format("Format: {0}", info.Format));
	///    if(info.Gif.HasAnimationBackground)
	///       Console.WriteLine(string.Format("Gif.AnimationBackground: {0}", info.Gif.AnimationBackground.ToString()));
	///    Console.WriteLine(string.Format("Gif.AnimationHeight: {0}", info.Gif.AnimationHeight));
	///    Console.WriteLine(string.Format("Gif.AnimationWidth: {0}", info.Gif.AnimationWidth));
	///    if(info.Gif.HasAnimationLoop)
	///       Console.WriteLine(string.Format("Gif.AnimationLoop: {0}", info.Gif.AnimationLoop.ToString()));
	///    if (info.Gif.HasAnimationPalette)
	///    {
	///       RasterColor[] pal = info.Gif.GetAnimationPalette();
	///       Console.WriteLine("GifAnimationPalette:\n");
	///       for(int x=0; x&lt;pal.Length; x++)
	///       {
	///          Console.Write("{0},",pal[x]);
	///       }
	///       Console.WriteLine("\n");
	///    }
	///    Console.WriteLine(string.Format("Gif.IsInterlaced: {0}", info.Gif.IsInterlaced.ToString()));
	///    Console.WriteLine(string.Format("PageNumber: {0}", info.PageNumber));
	///    Console.WriteLine(string.Format("TotalPages: {0}", info.TotalPages));
	///
	///    // try a FAX TIFF
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir,"OCR1.TIF");
	///    info = codecs.GetInformation(srcFileName, true);
	///    Console.WriteLine("Information for: {0}", srcFileName);
	///    Console.WriteLine(string.Format("Width: {0}", info.Width));
	///    Console.WriteLine(string.Format("Height: {0}", info.Height));
	///    Console.WriteLine(string.Format("IsLink: {0}", info.IsLink.ToString()));
	///    Console.WriteLine(string.Format("IsRotated: {0}", info.IsRotated.ToString()));
	///    Console.WriteLine(string.Format("Fax.IsCompressed: {0}", info.Fax.IsCompressed.ToString()));
	///    if(info.HasResolution)
	///    {
	///       Console.WriteLine(string.Format("X Resolution: {0}", info.XResolution));
	///       Console.WriteLine(string.Format("Y Resolution: {0}", info.YResolution));
	///    }
	///    Console.WriteLine(string.Format("Tiff.HasNoPalette: {0}", info.Tiff.HasNoPalette.ToString()));
	///    Console.WriteLine(string.Format("Tiff.ImageFileDirectoryOffset: {0}", info.Tiff.ImageFileDirectoryOffset.ToString()));
	///    Console.WriteLine(string.Format("Tiff.IsImageFileDirectoryOffsetValid: {0}", info.Tiff.IsImageFileDirectoryOffsetValid.ToString()));
	///
	///    // try a PNG
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "compression.png");
	///    info = codecs.GetInformation(srcFileName, true);
	///    Console.WriteLine("Information for: {0}", srcFileName);
	///    Console.WriteLine(string.Format("HasAlpha: {0}", info.HasAlpha.ToString()));
	///
	///    // try a DICOM
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.dcm");
	///    info = codecs.GetInformation(srcFileName, true);
	///    Console.WriteLine("Information for: {0}", srcFileName);
	///    Console.WriteLine(string.Format("IsSigned: {0}", info.IsSigned.ToString()));
	///
	///    // try a JPEG
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "cannon.jpg");
	///    info = codecs.GetInformation(srcFileName, true);
	///    Console.WriteLine("Information for: {0}", srcFileName);
	///    Console.WriteLine(string.Format("Name: {0}", info.Name));
	///    Console.WriteLine(string.Format("Jpeg.HasStamp: {0}", info.Jpeg.HasStamp.ToString()));
	///    Console.WriteLine(string.Format("Jpeg.IsLossless: {0}", info.Jpeg.IsLossless.ToString()));
	///    Console.WriteLine(string.Format("Jpeg.IsProgressive: {0}", info.Jpeg.IsProgressive.ToString()));
	///    Console.WriteLine(string.Format("Order: {0}", info.Order.ToString()));
	///    Console.WriteLine(string.Format("SizeDisk: {0}", info.SizeDisk));
	///    Console.WriteLine(string.Format("SizeMemory: {0}", info.SizeMemory));
	///
	///    // try a PSD
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.psd");
	///    info = codecs.GetInformation(srcFileName, true);
	///    Console.WriteLine("Information for: {0}", srcFileName);
	///    Console.WriteLine(string.Format("Psd.Layers: {0}", info.Psd.Layers));
	///
	///    // try a BMP
	///    srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Ulay1.bmp");
	///    info = codecs.GetInformation(srcFileName, true);
	///    Console.WriteLine("Information for: {0}", srcFileName);
	///    Console.WriteLine(string.Format("ViewPerspective: {0}", info.ViewPerspective));
	///
	///    // Clean up
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x020001D6 RID: 470
	public class CodecsImageInfo : IDisposable
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x00016910 File Offset: 0x00015D10
		internal static CodecsImageInfo FromUnmanaged(IntPtr fileInfo)
		{
			return new CodecsImageInfo(fileInfo);
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x000037C4 File Offset: 0x00002BC4
		internal unsafe IntPtr Unmanaged
		{
			get
			{
				IntPtr result = new IntPtr((void*)this._fileInfo);
				return result;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x000037E0 File Offset: 0x00002BE0
		internal unsafe _FILEINFO* FileInfo
		{
			get
			{
				return this._fileInfo;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00016950 File Offset: 0x00015D50
		private unsafe CodecsImageInfo(IntPtr fileInfo)
		{
			this.Initialize((_FILEINFO*)fileInfo.ToPointer());
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x060003FD RID: 1021 RVA: 0x00016924 File Offset: 0x00015D24
		public unsafe CodecsImageInfo()
		{
			_FILEINFO fileinfo;
			LtSystemExports.L_MemorySet((void*)(&fileinfo), 0, 2292UL);
			this.Initialize(&fileinfo);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00016970 File Offset: 0x00015D70
		internal unsafe void Initialize(_FILEINFO* fileInfo)
		{
			_FILEINFO* fileInfo2 = this._fileInfo;
			if (fileInfo2 != null)
			{
				_FILEINFO* ptr = fileInfo2;
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr, 30, (char*)(&<Module>.??_C@_1CO@IEPKGLPL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAI?$AAm?$AAa?$AAg?$AAe?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete((void*)ptr);
				this._fileInfo = null;
			}
			_FILEINFO* ptr2 = <Module>.@new(2292UL, ref <Module>.std.nothrow);
			if (ptr2 != null)
			{
				LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)ptr2, 34, (char*)(&<Module>.??_C@_1CO@IEPKGLPL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAI?$AAm?$AAa?$AAg?$AAe?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			this._fileInfo = ptr2;
			if (ptr2 == null)
			{
				throw new RasterException(RasterExceptionCode.NoMemory);
			}
			LtSystemExports.L_MemoryCopy((void*)ptr2, (void*)fileInfo, 2292UL);
			this._gif = new CodecsGifImageInfo(this._fileInfo);
			this._fax = new CodecsFaxImageInfo(this._fileInfo);
			this._jpeg = new CodecsJpegImageInfo(this._fileInfo);
			this._tiff = new CodecsTiffImageInfo(this._fileInfo);
			this._psd = new CodecsPsdImageInfo(this._fileInfo);
			this._document = new CodecsDocumentImageInfo(this._fileInfo);
			this._vector = new CodecsVectorImageInfo(this._fileInfo);
			this._pst = new CodecsPstImageInfo(this._fileInfo);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00016A70 File Offset: 0x00015E70
		private unsafe void ~CodecsImageInfo()
		{
			_FILEINFO* fileInfo = this._fileInfo;
			if (fileInfo != null)
			{
				_FILEINFO* ptr = fileInfo;
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr, 68, (char*)(&<Module>.??_C@_1CO@IEPKGLPL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAI?$AAm?$AAa?$AAg?$AAe?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete((void*)ptr);
				this._fileInfo = null;
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00016A70 File Offset: 0x00015E70
		private unsafe void !CodecsImageInfo()
		{
			_FILEINFO* fileInfo = this._fileInfo;
			if (fileInfo != null)
			{
				_FILEINFO* ptr = fileInfo;
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr, 68, (char*)(&<Module>.??_C@_1CO@IEPKGLPL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAI?$AAm?$AAa?$AAg?$AAe?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete((void*)ptr);
				this._fileInfo = null;
			}
		}

		/// <summary>Creates an exact copy of the current page of this <see cref="T:Leadtools.Codecs.CodecsImageInfo" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> this method creates.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000401 RID: 1025 RVA: 0x00016AA8 File Offset: 0x00015EA8
		public unsafe CodecsImageInfo Clone()
		{
			CodecsImageInfo codecsImageInfo = new CodecsImageInfo();
			LtSystemExports.L_MemoryCopy((void*)codecsImageInfo._fileInfo, (void*)this._fileInfo, 2292UL);
			RasterColor[] palette = this._palette;
			if (palette != null)
			{
				codecsImageInfo._palette = (palette.Clone() as RasterColor[]);
			}
			else
			{
				codecsImageInfo._palette = null;
			}
			return codecsImageInfo;
		}

		/// <summary>Gets the image file format. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The image file format.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x000037F4 File Offset: 0x00002BF4
		public unsafe RasterImageFormat Format
		{
			get
			{
				return (RasterImageFormat)(*(int*)(this._fileInfo + 4L / (long)sizeof(_FILEINFO)));
			}
		}

		/// <summary>Gets the file name. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The file name.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00003810 File Offset: 0x00002C10
		public unsafe string Name
		{
			get
			{
				return new string((char*)(this._fileInfo + 8L / (long)sizeof(_FILEINFO)));
			}
		}

		/// <summary>Gets the width of the image in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The width of the image in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000382C File Offset: 0x00002C2C
		public unsafe int Width
		{
			get
			{
				return *(int*)(this._fileInfo + 1032L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the height of the image in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The height of the image in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000384C File Offset: 0x00002C4C
		public unsafe int Height
		{
			get
			{
				return *(int*)(this._fileInfo + 1036L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the bits per pixel of the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The bits per pixel of the image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000386C File Offset: 0x00002C6C
		public unsafe int BitsPerPixel
		{
			get
			{
				return *(int*)(this._fileInfo + 1040L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the number of bytes per scanline for the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>the number of bytes per scanline for the image data..</value>
		/// <remarks>
		///       The BytesPerLine is rounded upward to the nearest multiple of four.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000388C File Offset: 0x00002C8C
		public unsafe int BytesPerLine
		{
			get
			{
				_FILEINFO* fileInfo = this._fileInfo;
				return (int)((uint)(*(int*)(fileInfo + 1040L / (long)sizeof(_FILEINFO)) * *(int*)(fileInfo + 1032L / (long)sizeof(_FILEINFO)) + 31) >> 3 & 4294967292U);
			}
		}

		/// <summary>Gets the size of the image file on disk. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The size of the image file on disk.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x000038C4 File Offset: 0x00002CC4
		public unsafe long SizeDisk
		{
			get
			{
				return *(long*)(this._fileInfo + 1044L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the size of the image when loaded uncompressed in memory. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The size of the image when loaded uncompressed in memory.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x000038E4 File Offset: 0x00002CE4
		public unsafe long SizeMemory
		{
			get
			{
				return *(long*)(this._fileInfo + 1052L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the compression of the image file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> containing the compression of the image file.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00003904 File Offset: 0x00002D04
		public unsafe string Compression
		{
			get
			{
				return new string((char*)(this._fileInfo + 1060L / (long)sizeof(_FILEINFO)));
			}
		}

		/// <summary>Gets the view perspective of the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The view perspective of the image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00003924 File Offset: 0x00002D24
		public unsafe RasterViewPerspective ViewPerspective
		{
			get
			{
				return (RasterViewPerspective)(*(int*)(this._fileInfo + 1100L / (long)sizeof(_FILEINFO)));
			}
		}

		/// <summary>Gets the byte order of the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The byte order of the image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00003944 File Offset: 0x00002D44
		public unsafe RasterByteOrder Order
		{
			get
			{
				return (RasterByteOrder)(*(int*)(this._fileInfo + 1104L / (long)sizeof(_FILEINFO)));
			}
		}

		/// <summary>Gets the color space of the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The color space of the image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00003964 File Offset: 0x00002D64
		public unsafe CodecsColorSpaceType ColorSpace
		{
			get
			{
				return (CodecsColorSpaceType)(*(int*)(this._fileInfo + 2180L / (long)sizeof(_FILEINFO)));
			}
		}

		/// <summary>Gets the page number of the file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The page number of the file.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x00003984 File Offset: 0x00002D84
		public unsafe int PageNumber
		{
			get
			{
				return *(int*)(this._fileInfo + 1108L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the total number of pages in the file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The total number of pages in the file.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000039A4 File Offset: 0x00002DA4
		public unsafe int TotalPages
		{
			get
			{
				return *(int*)(this._fileInfo + 1112L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Determines whether or not the file has resolution values (DPI) stored inside. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image file has resolution values stored inside, false otherwise.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x000039C4 File Offset: 0x00002DC4
		public unsafe bool HasResolution
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 131072) == 131072) ? 1 : 0) == 0) ? 1 : 0) != 0;
			}
		}

		/// <summary>Gets the horizontal resolution (DPI) of the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The horizontal resolution (DPI) of the image.</value>
		/// <remarks>
		///       The <see cref="P:Leadtools.Codecs.CodecsImageInfo.XResolution" /> is valid only when the value of <see cref="P:Leadtools.Codecs.CodecsImageInfo.HasResolution" /> is true.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000039F4 File Offset: 0x00002DF4
		public unsafe int XResolution
		{
			get
			{
				return *(int*)(this._fileInfo + 1116L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the vertical resolution (DPI) of the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The vertical resolution (DPI) of the image.</value>
		/// <remarks>
		///       The <see cref="P:Leadtools.Codecs.CodecsImageInfo.YResolution" /> is valid only when the value of <see cref="P:Leadtools.Codecs.CodecsImageInfo.HasResolution" /> is true.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00003A14 File Offset: 0x00002E14
		public unsafe int YResolution
		{
			get
			{
				return *(int*)(this._fileInfo + 1120L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00003A34 File Offset: 0x00002E34
		public unsafe int HorizontalTiles
		{
			get
			{
				return *(int*)(this._fileInfo + 2284L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00003A54 File Offset: 0x00002E54
		public unsafe int VerticalTiles
		{
			get
			{
				return *(int*)(this._fileInfo + 2288L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Determines whether or not the image has a rotated view perspective. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image has a rotated view perspective, false otherwise.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00003A74 File Offset: 0x00002E74
		public unsafe bool IsRotated
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 256) == 256) ? 1 : 0) != 0;
			}
		}

		/// <summary>Determines whether or not the image data is signed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image data contains signed (negative) values, false otherwise.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00003AA0 File Offset: 0x00002EA0
		public unsafe bool IsSigned
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 512) == 512) ? 1 : 0) != 0;
			}
		}

		/// <summary>Determines whether or not the image contains alpha channel information. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image contains alpha channel information, false otherwise.</value>
		/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00003ACC File Offset: 0x00002ECC
		public unsafe bool HasAlpha
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 2048) == 2048) ? 1 : 0) != 0;
			}
		}

		/// <summary>Determines whether or not the file is an image file or a link to an image file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the file is a link to an image file, false otherwise.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00003AF8 File Offset: 0x00002EF8
		public unsafe bool IsLink
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 16384) == 16384) ? 1 : 0) != 0;
			}
		}

		/// <summary>Gets the images's palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>An array of <see cref="T:Leadtools.RasterColor" /> structure that represents the image's palette.</value>
		/// <remarks>The palette is only used when loading RAW files.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		/// <returns>
		/// </returns>
		// Token: 0x06000419 RID: 1049 RVA: 0x00003B24 File Offset: 0x00002F24
		public RasterColor[] GetPalette()
		{
			return this._palette;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00016AF8 File Offset: 0x00015EF8
		internal void SetPalette(RasterColor[] palette)
		{
			if (palette != null)
			{
				this._palette = (palette.Clone() as RasterColor[]);
			}
			else
			{
				this._palette = null;
			}
		}

		/// <summary>Gets extra information about the image if the file format is GIF. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsGifImageInfo" /> object that contains extra information about the image if the file format is GIF.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00003B38 File Offset: 0x00002F38
		public CodecsGifImageInfo Gif
		{
			get
			{
				return this._gif;
			}
		}

		/// <summary>Gets extra information about the image if the file format is FAX. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsFaxImageInfo" /> object that contains extra information about the image if the file format is FAX.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00003B4C File Offset: 0x00002F4C
		public CodecsFaxImageInfo Fax
		{
			get
			{
				return this._fax;
			}
		}

		/// <summary>Gets extra information about the image if the file format is JPEG or LEAD CMP. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsJpegImageInfo" /> object that contains extra information about the image if the file format is JPEG or LEAD CMP.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00003B60 File Offset: 0x00002F60
		public CodecsJpegImageInfo Jpeg
		{
			get
			{
				return this._jpeg;
			}
		}

		/// <summary>Gets extra information about the image if the file format is TIFF. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsTiffImageInfo" /> object that contains extra information about the image if the file format is TIFF.</value>
		/// <seealso cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading and Saving Large Tiff Files</seealso>
		/// <seealso cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00003B74 File Offset: 0x00002F74
		public CodecsTiffImageInfo Tiff
		{
			get
			{
				return this._tiff;
			}
		}

		/// <summary>Gets extra information about the image if the file format is PSD. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsPsdImageInfo" /> object that contains extra information about the image if the file format is PSD.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00003B88 File Offset: 0x00002F88
		public CodecsPsdImageInfo Psd
		{
			get
			{
				return this._psd;
			}
		}

		/// <summary>Gets extra information about the image if the file is a document format. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" /> object containing the document format information such as its logical size.</value>
		/// <remarks>
		///   <para>LEADTOOLS provides support for loading a document as a raster image. Documents formats such as PDF, XPS, DOC/DOCX, PPT/PPTX, XLS/XLSX, RTF and Text
		///       do not contain physical width, height or resolution. It is up to the loader (in this case, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object) to
		///       specify the transformation from logical coordinates to physical pixels through a process called rasterization.
		///       For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
		///   <para>The <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" /> class contains properties that specify the original document logical size on disk.
		///       This can be useful when calculating the rasterization parameters based on your application viewing needs.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />.</example>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00003B9C File Offset: 0x00002F9C
		public CodecsDocumentImageInfo Document
		{
			get
			{
				return this._document;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00003BB0 File Offset: 0x00002FB0
		public CodecsVectorImageInfo Vector
		{
			get
			{
				return this._vector;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00003BC4 File Offset: 0x00002FC4
		public CodecsPstImageInfo Pst
		{
			get
			{
				return this._pst;
			}
		}

		/// <summary>Returns a string containing the image information in a human readable format. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>A string containing the image information.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x06000423 RID: 1059 RVA: 0x00016B24 File Offset: 0x00015F24
		public unsafe override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			RasterImageFormat rasterImageFormat = (RasterImageFormat)(*(int*)(this._fileInfo + 4L / (long)sizeof(_FILEINFO)));
			stringBuilder.AppendFormat("Format:          {0}{1}", rasterImageFormat, Environment.NewLine);
			string arg = new string((char*)(this._fileInfo + 8L / (long)sizeof(_FILEINFO)));
			stringBuilder.AppendFormat("Name:            {0}{1}", arg, Environment.NewLine);
			int num = *(int*)(this._fileInfo + 1032L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("Width:           {0}{1}", num, Environment.NewLine);
			int num2 = *(int*)(this._fileInfo + 1036L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("Height:          {0}{1}", num2, Environment.NewLine);
			int num3 = *(int*)(this._fileInfo + 1040L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("BitsPerPixel:    {0}{1}", num3, Environment.NewLine);
			long num4 = *(long*)(this._fileInfo + 1044L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("SizeDisk:        {0}{1}", num4, Environment.NewLine);
			long num5 = *(long*)(this._fileInfo + 1052L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("SizeMemory:      {0}{1}", num5, Environment.NewLine);
			string arg2 = new string((char*)(this._fileInfo + 1060L / (long)sizeof(_FILEINFO)));
			stringBuilder.AppendFormat("Compression:     {0}{1}", arg2, Environment.NewLine);
			RasterViewPerspective rasterViewPerspective = (RasterViewPerspective)(*(int*)(this._fileInfo + 1100L / (long)sizeof(_FILEINFO)));
			stringBuilder.AppendFormat("ViewPerspective: {0}{1}", rasterViewPerspective, Environment.NewLine);
			RasterByteOrder rasterByteOrder = (RasterByteOrder)(*(int*)(this._fileInfo + 1104L / (long)sizeof(_FILEINFO)));
			stringBuilder.AppendFormat("Order:           {0}{1}", rasterByteOrder, Environment.NewLine);
			int num6 = *(int*)(this._fileInfo + 1108L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("PageNumber:      {0}{1}", num6, Environment.NewLine);
			int num7 = *(int*)(this._fileInfo + 1112L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("TotalPages:      {0}{1}", num7, Environment.NewLine);
			int num8 = ((((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 131072) == 131072) ? 1 : 0) == 0) ? 1 : 0;
			stringBuilder.AppendFormat("HasResolution:   {0}{1}", (byte)num8 != 0, Environment.NewLine);
			int num9 = *(int*)(this._fileInfo + 1116L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("XResolution:     {0}{1}", num9, Environment.NewLine);
			int num10 = *(int*)(this._fileInfo + 1120L / (long)sizeof(_FILEINFO));
			stringBuilder.AppendFormat("YResolution:     {0}{1}", num10, Environment.NewLine);
			int num11 = ((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 256) == 256) ? 1 : 0;
			stringBuilder.AppendFormat("IsRotated :      {0}{1}", (byte)num11 != 0, Environment.NewLine);
			int num12 = ((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 512) == 512) ? 1 : 0;
			stringBuilder.AppendFormat("IsSigned:        {0}{1}", (byte)num12 != 0, Environment.NewLine);
			int num13 = ((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 2048) == 2048) ? 1 : 0;
			stringBuilder.AppendFormat("HasAlpha:        {0}{1}", (byte)num13 != 0, Environment.NewLine);
			int num14 = ((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 16384) == 16384) ? 1 : 0;
			stringBuilder.AppendFormat("IsLink:          {0}{1}", (byte)num14 != 0, Environment.NewLine);
			stringBuilder.AppendLine("Gif");
			CodecsGifImageInfo gif = this._gif;
			stringBuilder.AppendFormat("   HasAnimationLoop:       {0}{1}", gif.HasAnimationLoop, Environment.NewLine);
			CodecsGifImageInfo gif2 = this._gif;
			stringBuilder.AppendFormat("   AnimationLoop:          {0}{1}", gif2.AnimationLoop, Environment.NewLine);
			CodecsGifImageInfo gif3 = this._gif;
			stringBuilder.AppendFormat("   AnimationWidth:         {0}{1}", gif3.AnimationWidth, Environment.NewLine);
			CodecsGifImageInfo gif4 = this._gif;
			stringBuilder.AppendFormat("   AnimationHeight:        {0}{1}", gif4.AnimationHeight, Environment.NewLine);
			CodecsGifImageInfo gif5 = this._gif;
			stringBuilder.AppendFormat("   HasAnimationBackground: {0}{1}", gif5.HasAnimationBackground, Environment.NewLine);
			RasterColor animationBackground = this._gif.AnimationBackground;
			stringBuilder.AppendFormat("   AnimationBackground:    {0}{1}", animationBackground, Environment.NewLine);
			CodecsGifImageInfo gif6 = this._gif;
			stringBuilder.AppendFormat("   HasAnimationPalette:    {0}{1}", gif6.HasAnimationPalette, Environment.NewLine);
			CodecsGifImageInfo gif7 = this._gif;
			stringBuilder.AppendFormat("   AnimationPalette:       {0} colors{1}", gif7.GetAnimationPalette().Length, Environment.NewLine);
			CodecsGifImageInfo gif8 = this._gif;
			stringBuilder.AppendFormat("   IsInterlaced:           {0}{1}", gif8.IsInterlaced, Environment.NewLine);
			stringBuilder.AppendLine("Fax");
			CodecsFaxImageInfo fax = this._fax;
			stringBuilder.AppendFormat("   IsCompressed: {0}{1}", fax.IsCompressed, Environment.NewLine);
			stringBuilder.AppendLine("Tiff");
			CodecsTiffImageInfo tiff = this._tiff;
			stringBuilder.AppendFormat("   HasNoPalette:                    {0}{1}", tiff.HasNoPalette, Environment.NewLine);
			CodecsTiffImageInfo tiff2 = this._tiff;
			stringBuilder.AppendFormat("   IsImageFileDirectoryOffsetValid: {0}{1}", tiff2.IsImageFileDirectoryOffsetValid, Environment.NewLine);
			CodecsTiffImageInfo tiff3 = this._tiff;
			stringBuilder.AppendFormat("   ImageFileDirectoryOffset:        {0}{1}", tiff3.ImageFileDirectoryOffset, Environment.NewLine);
			stringBuilder.AppendLine("Jpeg");
			CodecsJpegImageInfo jpeg = this._jpeg;
			stringBuilder.AppendFormat("   IsProgressive: {0}{1}", jpeg.IsProgressive, Environment.NewLine);
			CodecsJpegImageInfo jpeg2 = this._jpeg;
			stringBuilder.AppendFormat("   IsLossless:    {0}{1}", jpeg2.IsLossless, Environment.NewLine);
			CodecsJpegImageInfo jpeg3 = this._jpeg;
			stringBuilder.AppendFormat("   HasStamp:      {0}{1}", jpeg3.HasStamp, Environment.NewLine);
			stringBuilder.AppendLine("Psd");
			CodecsPsdImageInfo psd = this._psd;
			stringBuilder.AppendFormat("   Layers: {0}{1}", psd.Layers, Environment.NewLine);
			CodecsPsdImageInfo psd2 = this._psd;
			stringBuilder.AppendFormat("   Channels: {0}{1}", psd2.Channels, Environment.NewLine);
			stringBuilder.AppendLine("Document");
			CodecsDocumentImageInfo document = this._document;
			stringBuilder.AppendFormat("   IsDocumentFile: {0}{1}", document.IsDocumentFile, Environment.NewLine);
			CodecsDocumentImageInfo document2 = this._document;
			stringBuilder.AppendFormat("   PageWidth: {0}{1}", document2.PageWidth, Environment.NewLine);
			CodecsDocumentImageInfo document3 = this._document;
			stringBuilder.AppendFormat("   PageHeight: {0}{1}", document3.PageHeight, Environment.NewLine);
			CodecsDocumentImageInfo document4 = this._document;
			stringBuilder.AppendFormat("   Unit: {0}{1}", document4.Unit, Environment.NewLine);
			stringBuilder.AppendLine("Vector");
			CodecsVectorImageInfo vector = this._vector;
			stringBuilder.AppendFormat("   IsVectorFile: {0}{1}", vector.IsVectorFile, Environment.NewLine);
			CodecsVectorImageInfo vector2 = this._vector;
			stringBuilder.AppendFormat("   Unit: {0}{1}", vector2.Unit, Environment.NewLine);
			stringBuilder.AppendFormat("   ParallelogramMinX: {0}{1}", this.Vector.ParallelogramMinX, Environment.NewLine);
			stringBuilder.AppendFormat("   ParallelogramMinY: {0}{1}", this.Vector.ParallelogramMinY, Environment.NewLine);
			stringBuilder.AppendFormat("   ParallelogramMinZ: {0}{1}", this.Vector.ParallelogramMinZ, Environment.NewLine);
			stringBuilder.AppendFormat("   ParallelogramMaxX: {0}{1}", this.Vector.ParallelogramMaxX, Environment.NewLine);
			stringBuilder.AppendFormat("   ParallelogramMaxY: {0}{1}", this.Vector.ParallelogramMaxY, Environment.NewLine);
			stringBuilder.AppendFormat("   ParallelogramMaxZ: {0}{1}", this.Vector.ParallelogramMaxZ, Environment.NewLine);
			stringBuilder.AppendLine("Pst");
			stringBuilder.AppendFormat("   MessageCount: {0}{1}", this.Pst.MessageCount, Environment.NewLine);
			return stringBuilder.ToString();
		}

		/// <summary>Gets a value that determines whether this <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> object is still loading. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image is still loading, false otherwise.</value>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.Codecs.RasterCodecs" /> class supports getting information on image files asynchronously using the
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> methods. When calling any of these methods, the caller thread
		///       will not be blocked and the method will return instantly with an instance <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> that is in a loading status
		///       (<see cref="P:Leadtools.Codecs.CodecsImageInfo.IsLoading">CodecsImageInfo.IsLoading</see> set to <strong>true</strong>). You should not use the other properties of this
		///       object while the object is in loading status.</para>
		///   <para>When the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object finishes getting the information on the file, the various properties of the
		///       <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> will be populated with the image file information and the <see cref="P:Leadtools.Codecs.CodecsImageInfo.IsLoading">CodecsImageInfo.IsLoading</see>
		///       property will be set to <strong>false</strong>.</para>
		///   <para>It is recommended that you do not poll for the <see cref="P:Leadtools.Codecs.CodecsImageInfo.IsLoading">CodecsImageInfo.IsLoading</see> property to check when the
		///       image information has been collected, instead, subscribe to the <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see>
		///       event to get notification on when the <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)" /> operation is completed and if any errors occurred.</para>
		///   <para>The <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> event data will also contain the same
		///       object returned from <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> so you do not have to keep the original
		///       object in your application.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see>.</example>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00003BD8 File Offset: 0x00002FD8
		public bool IsLoading
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._isLoading;
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00003BEC File Offset: 0x00002FEC
		internal void FinishLoading()
		{
			this._isLoading = false;
		}

		/// <summary>Releases all the resources used by this <see cref="T:Leadtools.Codecs.CodecsImageInfo" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x06000426 RID: 1062 RVA: 0x00003C1C File Offset: 0x0000301C
		protected unsafe virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
		{
			if (A_1)
			{
				_FILEINFO* fileInfo = this._fileInfo;
				if (fileInfo != null)
				{
					_FILEINFO* ptr = fileInfo;
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr, 68, (char*)(&<Module>.??_C@_1CO@IEPKGLPL@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAI?$AAm?$AAa?$AAg?$AAe?$AAI?$AAn?$AAf?$AAo?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					<Module>.delete((void*)ptr);
					this._fileInfo = null;
				}
			}
			else
			{
				try
				{
					this.!CodecsImageInfo();
				}
				finally
				{
					base.Finalize();
				}
			}
		}

		/// <summary>Releases all resources used by this <see cref="T:Leadtools.Codecs.CodecsImageInfo" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <seealso cref="T:System.IDisposable" />
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x06000427 RID: 1063 RVA: 0x00003C00 File Offset: 0x00003000
		public sealed void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>This member overrides <see cref="M:System.Object.Finalize" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <seealso cref="T:System.IDisposable" />
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x06000428 RID: 1064 RVA: 0x00003C84 File Offset: 0x00003084
		protected override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x04000620 RID: 1568
		private unsafe _FILEINFO* _fileInfo;

		// Token: 0x04000621 RID: 1569
		private RasterColor[] _palette;

		// Token: 0x04000622 RID: 1570
		private CodecsGifImageInfo _gif;

		// Token: 0x04000623 RID: 1571
		private CodecsFaxImageInfo _fax;

		// Token: 0x04000624 RID: 1572
		private CodecsJpegImageInfo _jpeg;

		// Token: 0x04000625 RID: 1573
		private CodecsTiffImageInfo _tiff;

		// Token: 0x04000626 RID: 1574
		private CodecsPsdImageInfo _psd;

		// Token: 0x04000627 RID: 1575
		private CodecsDocumentImageInfo _document;

		// Token: 0x04000628 RID: 1576
		private CodecsVectorImageInfo _vector;

		// Token: 0x04000629 RID: 1577
		private CodecsPstImageInfo _pst;

		// Token: 0x0400062A RID: 1578
		private bool _isLoading;
	}
}
