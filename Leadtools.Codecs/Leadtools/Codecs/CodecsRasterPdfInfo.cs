using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Contains information for a raster PDF file created with the LEADTOOLS Raster PDF plug in. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The various <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformation(System.String,System.Boolean)">RasterCodecs.GetInformation</see> methods are used to return information
	///       about a raster image file on disk or stream. The information such as the format, size, dimension, bits per pixel are returned as member
	///       of the <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> object returned from <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformation(System.String,System.Boolean)">RasterCodecs.GetInformation</see>.</para>
	///   <para>Raster Adobe PDF saved with the various <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)" /> methods (using any of the
	///       <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RasPdfXyz</see> flavors), contain extra information that can be obtained using
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetRasterPdfInfo(System.String,System.Int32)">RasterCodecs.GetRasterPdfInfo</see>. This method return an instance of
	///       <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" /> filled with these extra information as follows:</para>
	///   <para>
	///     <list type="table">
	///       <listheader>
	///         <term>Member</term>
	///         <description>Description</description>
	///       </listheader>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.IsLeadPdf" />
	///         </term>
	///         <description>
	///           <para>
	///             <strong>true</strong> if the source file was created with the LEADTOOLS Raster PDF plug in, <strong>false</strong>; otherwise.
	///         If the value of this property is <strong>true</strong>, then other members of this structure are guarranteed to contain accurate information. If the
	///         value of this property is <strong>false</strong> and <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Format" /> is one of the PDF flavors
	///         (<see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RasPdfXyz</see>, then the source file is a PDF not created with LEADTOOLS, and the other members of
	///         this structure may not be guarranteed to contain accurate information (except for <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Width" />, <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Height" />,
	///         <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.XResolution" /> and <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.YResolution" />). If this property is <strong>true</strong>, then calling
	///         <see cref="M:Leadtools.Codecs.RasterCodecs.DeletePage(System.String,System.Int32)">RasterCodecs.DeletePage</see> is guarranteed to work on this file.</para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.BitsPerPixel" />
	///         </term>
	///         <description>
	///           <para>The bits per pixel value of the raster PDF page. This is the same value used as the <i>bitsPerPixel</i> parameter value to the
	///         <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file. You can set the value of
	///         <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.DisplayDepth">CodecsPdfLoadOptions.DisplayDepth</see> to this value to load a PDF page in the original
	///         bits per pixel value it was saved at.</para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Format" />
	///         </term>
	///         <description>
	///           <para>The format (compression type) of the raster PDF page, one of <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RasPdfXyz</see>. This
	///         is the same value used as the <i>format</i> parameter value to the <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this
	///         file.</para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Width" />
	///         </term>
	///         <description>
	///           <para>The width of the page in pixels. This is the same width of the <see cref="T:Leadtools.RasterImage" /> object to the
	///         <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file.</para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Height" />
	///         </term>
	///         <description>
	///           <para>The height of the page in pixels. This is the same height of the <see cref="T:Leadtools.RasterImage" /> object to the
	///         <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file.</para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.XResolution" />
	///         </term>
	///         <description>
	///           <para>The horizontal resolution of the page in dots per inch. This is the same horizontal resolution of the
	///         <see cref="T:Leadtools.RasterImage" /> object to the <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file if
	///         <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.UseImageResolution">CodecsPdfSaveOptions.UseImageResolution</see> was set to <strong>true</strong>.</para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.YResolution" />
	///         </term>
	///         <description>
	///           <para>The vertical resolution of the page in dots per inch. This is the same vertical resolution of the
	///         <see cref="T:Leadtools.RasterImage" /> object to the <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file. if
	///         <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.UseImageResolution">CodecsPdfSaveOptions.UseImageResolution</see> was set to <strong>true</strong>.</para>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Version" />
	///         </term>
	///         <description>
	///           <para>The version of the PDF file. This is the same value as <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version">CodecsPdfSaveOptions.Version</see> used
	///         when saving this file with the <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method.</para>
	///         </description>
	///       </item>
	///     </list>
	///   </para>
	/// </remarks>
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <example>
	///   <para>
	///     <para>This example will create a multi-page raster PDF file with each page having its own size, compression and bits/pixel, then
	///       use <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" /> to split this file into several pages with each page saved with the original compression, size,
	///       dimension obtained from the file directly.</para>
	///   </para>
	///   <code lang="VB">      Private Shared Sub CodecsRasterPdfInfoExample()
	///    Dim multiPageRasterPdfFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "MultiPageRasterPdf.pdf")
	///    Dim pagesPdfFileNames As String = Path.Combine(LEAD_VARS.ImagesDir, "Page{0}.pdf")
	///    ' Create a 4 pages PDF file
	///    CreateMultiPageRasterPdfFile(multiPageRasterPdfFileName)
	///
	///    ' Without prior information, we will split this multi-page PDF file into
	///    ' multiple single page PDF files with original size, resolution, bit-depth and compression
	///    Using codecs As New RasterCodecs()
	///       Dim pagesSaved As Integer = 0
	///
	///       ' Get the file information
	///       Using imageInfo As CodecsImageInfo = codecs.GetInformation(multiPageRasterPdfFileName, True)
	///          Console.WriteLine( _
	///             "Information: Format:\n Format: {0}\n Pages: {1}\n Bits/Pixel: {2}\n Size: {3} by {4}\n Resolution: {5} by {6}", _
	///             imageInfo.Format, imageInfo.TotalPages, imageInfo.BitsPerPixel, imageInfo.Width, imageInfo.Height, imageInfo.XResolution, imageInfo.YResolution)
	///          Console.WriteLine("-----------------------")
	///
	///          ' Now show the PDF specific information
	///          ' Notice: GetInformation will return RasPdf as the format for all PDF files
	///          ' regardless of the actual compression
	///          If imageInfo.Format = RasterImageFormat.RasPdf Then
	///             Console.WriteLine("Image is PDF, getting the specific info for each page")
	///
	///             For i As Integer = 0 To imageInfo.TotalPages - 1
	///                Dim pageNumber As Integer = i + 1
	///
	///                Dim pdfInfo As CodecsRasterPdfInfo = codecs.GetRasterPdfInfo(multiPageRasterPdfFileName, i + 1)
	///                If pageNumber = 1 Then
	///                   Console.WriteLine(" LEAD PDF?: {0}", pdfInfo.IsLeadPdf)
	///                   Console.WriteLine(" Version: {0}", pdfInfo.Version)
	///                End If
	///
	///                If pdfInfo.IsLeadPdf Then
	///                   Console.WriteLine( _
	///                      "Page {0} of {1} info:\n Bits/Pixel: {2}\n Size: {3} by {4}\n Resolution: {5} by {6}\n Format: {7}", _
	///                      pageNumber, imageInfo.TotalPages, pdfInfo.BitsPerPixel, pdfInfo.Width, pdfInfo.Height, pdfInfo.XResolution, pdfInfo.YResolution, pdfInfo.Format)
	///                   Console.WriteLine("-----------------------")
	///
	///                   ' Load this page with its original parameters
	///                   codecs.Options.RasterizeDocument.Load.XResolution = pdfInfo.XResolution
	///                   codecs.Options.RasterizeDocument.Load.YResolution = pdfInfo.YResolution
	///                   codecs.Options.Pdf.Load.DisplayDepth = pdfInfo.BitsPerPixel
	///
	///                   Using pageImage As RasterImage = codecs.Load(multiPageRasterPdfFileName, 0, CodecsLoadByteOrder.BgrOrGray, pageNumber, pageNumber)
	///                      Console.WriteLine( _
	///                         "Page {0} of {1} loaded:\n Bits/Pixel: {2}\n Size: {3} by {4}\n Resolution: {5} by {6}", _
	///                         pageNumber, imageInfo.TotalPages, pageImage.BitsPerPixel, pageImage.Width, pageImage.Height, pageImage.XResolution, pageImage.YResolution)
	///                      Console.WriteLine("-----------------------")
	///
	///                      ' Setup the PDF save options
	///                      codecs.Options.Pdf.Save.UseImageResolution = True
	///                      codecs.Options.Pdf.Save.Version = pdfInfo.Version
	///
	///                      ' Save this page to a separate file
	///                      Dim pagePdfFileName As String = String.Format(pagesPdfFileNames, pageNumber)
	///                      codecs.Save(pageImage, pagePdfFileName, pdfInfo.Format, pdfInfo.BitsPerPixel)
	///                      pagesSaved = pagesSaved + 1
	///                   End Using
	///                End If
	///             Next
	///          End If
	///       End Using
	///
	///       ' We are done, now show the info of the generated files
	///       For i As Integer = 0 To pagesSaved - 1
	///          Dim pageNumber As Integer = i + 1
	///          Dim pagePdfFileName As String = String.Format(pagesPdfFileNames, pageNumber)
	///
	///          Dim pdfInfo As CodecsRasterPdfInfo = codecs.GetRasterPdfInfo(pagePdfFileName, 1)
	///          Console.WriteLine( _
	///             "Page {0} of {1} info:\n Bits/Pixel: {2}\n Size: {3} by {4}\n Resolution: {5} by {6}\n Format: {7}", _
	///             pageNumber, pagesSaved, pdfInfo.BitsPerPixel, pdfInfo.Width, pdfInfo.Height, pdfInfo.XResolution, pdfInfo.YResolution, pdfInfo.Format)
	///          Console.WriteLine("-----------------------")
	///       Next
	///    End Using
	/// End Sub
	///
	/// Private Shared Sub CreateMultiPageRasterPdfFile(ByVal pdfFileName As String)
	///    Dim sourceFile As String = Path.Combine(LEAD_VARS.ImagesDir, "Sample1.cmp")
	///
	///    ' Delete the destination PDF file if exists
	///    If System.IO.File.Exists(pdfFileName) Then
	///       System.IO.File.Delete(pdfFileName)
	///    End If
	///
	///    Using codecs As New RasterCodecs()
	///       ' Save to PDF v1.4
	///       codecs.Options.Pdf.Save.Version = CodecsRasterPdfVersion.V14
	///       ' Save using image resolution
	///       codecs.Options.Pdf.Save.UseImageResolution = True
	///
	///       ' Load the source file to use for each page
	///       Using pageImage As RasterImage = codecs.Load(sourceFile, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
	///          Console.WriteLine( _
	///             "Original image dimension:\n Size: {0} by {1}\n Resolution: {2} by {3}", _
	///             pageImage.Width, pageImage.Height, pageImage.XResolution, pageImage.YResolution)
	///
	///          ' Array of bits/pixel and compression to use when saving the pages
	///          Dim bitsPerPixel() As Integer = _
	///          { _
	///             1, _
	///             8, _
	///             24 _
	///          }
	///          Dim formats() As RasterImageFormat = _
	///          { _
	///             RasterImageFormat.RasPdfG4, _
	///             RasterImageFormat.RasPdfLzw, _
	///             RasterImageFormat.RasPdfJpeg422 _
	///          }
	///
	///          Dim pageCount As Integer = bitsPerPixel.Length
	///          For i As Integer = 0 To pageCount - 1
	///             ' Append this page with given format
	///             Console.WriteLine("Saving page {0} of {1} using {2} at {3}", i + 1, pageCount, bitsPerPixel(i), formats(i))
	///             codecs.Save(pageImage, pdfFileName, formats(i), bitsPerPixel(i), 1, 1, -1, CodecsSavePageMode.Append)
	///          Next
	///       End Using
	///
	///       Console.WriteLine("-----------------------")
	///    End Using
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      private static void CodecsRasterPdfInfoExample()
	/// {
	///    string multiPageRasterPdfFileName = Path.Combine(LEAD_VARS.ImagesDir,"MultiPageRasterPdf.pdf");
	///    string pagesPdfFileNames = Path.Combine(LEAD_VARS.ImagesDir,"Page{0}.pdf");
	///    // Create a 4 pages PDF file
	///    CreateMultiPageRasterPdfFile(multiPageRasterPdfFileName);
	///
	///    // Without prior information, we will split this multi-page PDF file into
	///    // multiple single page PDF files with original size, resolution, bit-depth and compression
	///    using(RasterCodecs codecs = new RasterCodecs())
	///    {
	///       int pagesSaved = 0;
	///
	///       // Get the file information
	///       using(CodecsImageInfo imageInfo = codecs.GetInformation(multiPageRasterPdfFileName, true))
	///       {
	///          Console.WriteLine(
	///             "Information: Format:\n Format: {0}\n Pages: {1}\n Bits/Pixel: {2}\n Size: {3} by {4}\n Resolution: {5} by {6}",
	///             imageInfo.Format, imageInfo.TotalPages, imageInfo.BitsPerPixel, imageInfo.Width, imageInfo.Height, imageInfo.XResolution, imageInfo.YResolution);
	///          Console.WriteLine("-----------------------");
	///
	///          // Now show the PDF specific information
	///          // Notice: GetInformation will return RasPdf as the format for all PDF files
	///          // regardless of the actual compression
	///          if(imageInfo.Format == RasterImageFormat.RasPdf)
	///          {
	///             Console.WriteLine("Image is PDF, getting the specific info for each page");
	///
	///             for(int i = 0; i &lt; imageInfo.TotalPages; i++)
	///             {
	///                int pageNumber = i + 1;
	///
	///                CodecsRasterPdfInfo pdfInfo = codecs.GetRasterPdfInfo(multiPageRasterPdfFileName, i + 1);
	///                if(pageNumber == 1)
	///                {
	///                   Console.WriteLine(" LEAD PDF?: {0}", pdfInfo.IsLeadPdf);
	///                   Console.WriteLine(" Version: {0}", pdfInfo.Version);
	///                }
	///
	///                if(pdfInfo.IsLeadPdf)
	///                {
	///                   Console.WriteLine(
	///                      "Page {0} of {1} info:\n Bits/Pixel: {2}\n Size: {3} by {4}\n Resolution: {5} by {6}\n Format: {7}",
	///                      pageNumber, imageInfo.TotalPages, pdfInfo.BitsPerPixel, pdfInfo.Width, pdfInfo.Height, pdfInfo.XResolution, pdfInfo.YResolution, pdfInfo.Format);
	///                   Console.WriteLine("-----------------------");
	///
	///                   // Load this page with its original parameters
	///                   codecs.Options.RasterizeDocument.Load.XResolution = pdfInfo.XResolution;
	///                   codecs.Options.RasterizeDocument.Load.YResolution = pdfInfo.YResolution;
	///                   codecs.Options.Pdf.Load.DisplayDepth = pdfInfo.BitsPerPixel;
	///
	///                   using(RasterImage pageImage = codecs.Load(multiPageRasterPdfFileName, 0, CodecsLoadByteOrder.BgrOrGray, pageNumber, pageNumber))
	///                   {
	///                      Console.WriteLine(
	///                         "Page {0} of {1} loaded:\n Bits/Pixel: {2}\n Size: {3} by {4}\n Resolution: {5} by {6}",
	///                         pageNumber, imageInfo.TotalPages, pageImage.BitsPerPixel, pageImage.Width, pageImage.Height, pageImage.XResolution, pageImage.YResolution);
	///                      Console.WriteLine("-----------------------");
	///
	///                      // Setup the PDF save options
	///                      codecs.Options.Pdf.Save.UseImageResolution = true;
	///                      codecs.Options.Pdf.Save.Version = pdfInfo.Version;
	///
	///                      // Save this page to a separate file
	///                      string pagePdfFileName = string.Format(pagesPdfFileNames, pageNumber);
	///                      codecs.Save(pageImage, pagePdfFileName, pdfInfo.Format, pdfInfo.BitsPerPixel);
	///                      pagesSaved++;
	///                   }
	///                }
	///             }
	///          }
	///       }
	///
	///       // We are done, now show the info of the generated files
	///       for(int i = 0; i &lt; pagesSaved; i++)
	///       {
	///          int pageNumber = i + 1;
	///          string pagePdfFileName = string.Format(pagesPdfFileNames, pageNumber);
	///
	///          CodecsRasterPdfInfo pdfInfo = codecs.GetRasterPdfInfo(pagePdfFileName, 1);
	///          Console.WriteLine(
	///             "Page {0} of {1} info:\n Bits/Pixel: {2}\n Size: {3} by {4}\n Resolution: {5} by {6}\n Format: {7}",
	///             pageNumber, pagesSaved, pdfInfo.BitsPerPixel, pdfInfo.Width, pdfInfo.Height, pdfInfo.XResolution, pdfInfo.YResolution, pdfInfo.Format);
	///          Console.WriteLine("-----------------------");
	///       }
	///    }
	/// }
	///
	/// private static void CreateMultiPageRasterPdfFile(string pdfFileName)
	/// {
	///    string sourceFile = Path.Combine(LEAD_VARS.ImagesDir,"Sample1.cmp");
	///
	///    // Delete the destination PDF file if exists
	///    if(System.IO.File.Exists(pdfFileName))
	///    {
	///       System.IO.File.Delete(pdfFileName);
	///    }
	///
	///    using(RasterCodecs codecs = new RasterCodecs())
	///    {
	///       // Save to PDF v1.4
	///       codecs.Options.Pdf.Save.Version = CodecsRasterPdfVersion.V14;
	///       // Save using image resolution
	///       codecs.Options.Pdf.Save.UseImageResolution = true;
	///
	///       // Load the source file to use for each page
	///       using(RasterImage pageImage = codecs.Load(sourceFile, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
	///       {
	///          Console.WriteLine(
	///             "Original image dimension:\n Size: {0} by {1}\n Resolution: {2} by {3}",
	///             pageImage.Width, pageImage.Height, pageImage.XResolution, pageImage.YResolution);
	///
	///          // Array of bits/pixel and compression to use when saving the pages
	///          int[] bitsPerPixel =
	///          {
	///             1,
	///             8,
	///             24
	///          };
	///          RasterImageFormat[] formats =
	///          {
	///             RasterImageFormat.RasPdfG4,
	///             RasterImageFormat.RasPdfLzw,
	///             RasterImageFormat.RasPdfJpeg422
	///          };
	///
	///          int pageCount = bitsPerPixel.Length;
	///          for(int i = 0; i &lt; pageCount; i++)
	///          {
	///             // Append this page with given format
	///             Console.WriteLine("Saving page {0} of {1} using {2} at {3}", i + 1, pageCount, bitsPerPixel[i], formats[i]);
	///             codecs.Save(pageImage, pdfFileName, formats[i], bitsPerPixel[i], 1, 1, -1, CodecsSavePageMode.Append);
	///          }
	///       }
	///
	///       Console.WriteLine("-----------------------");
	///    }
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x020001F0 RID: 496
	public struct CodecsRasterPdfInfo
	{
		// Token: 0x06000455 RID: 1109 RVA: 0x00004604 File Offset: 0x00003A04
		internal unsafe CodecsRasterPdfInfo(_RASTERPDFINFO* pdfInfo)
		{
			this._bIsLeadPdf = *(int*)(pdfInfo + 4L / (long)sizeof(_RASTERPDFINFO));
			this._nBitsPerPixel = *(int*)(pdfInfo + 8L / (long)sizeof(_RASTERPDFINFO));
			this._Format = *(int*)(pdfInfo + 12L / (long)sizeof(_RASTERPDFINFO));
			this._nWidth = *(int*)(pdfInfo + 16L / (long)sizeof(_RASTERPDFINFO));
			this._nHeight = *(int*)(pdfInfo + 20L / (long)sizeof(_RASTERPDFINFO));
			this._XResolution = *(int*)(pdfInfo + 24L / (long)sizeof(_RASTERPDFINFO));
			this._YResolution = *(int*)(pdfInfo + 28L / (long)sizeof(_RASTERPDFINFO));
			this._Version = (RASTERPDFVERSION)(*(int*)(pdfInfo + 32L / (long)sizeof(_RASTERPDFINFO)));
		}

		/// <summary>Gets or sets a value indicating whether the PDF file was created with the LEADTOOLS Raster PDF plug in. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> if the PDF file was created with the LEADTOOLS Raster PDF plug in, <strong>false</strong>; otherwise.</value>
		/// <remarks>
		///   <para>If the value of this property is <strong>true</strong>, then other members of this structure are guarranteed to contain accurate information.
		///       If the value of this property is <strong>false</strong> and <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.Format" /> is one of the PDF flavors
		///       (<see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RasPdfXyz</see>, then the source file is a PDF not created with LEADTOOLS, and the other members of
		///       this structure may not be guarranteed to contain accurate information. If this property is <strong>true</strong>, then calling
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.DeletePage(System.String,System.Int32)">RasterCodecs.DeletePage</see> is guarranteed to work on this file.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</example>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00004470 File Offset: 0x00003870
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0000448C File Offset: 0x0000388C
		public bool IsLeadPdf
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._bIsLeadPdf != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int bIsLeadPdf = value ? 1 : 0;
				this._bIsLeadPdf = bIsLeadPdf;
			}
		}

		/// <summary>Gets or sets a value indicating the bits per pixel value of the raster PDF page. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer that indicates the bits per pixel value of the raster PDF page.</value>
		/// <remarks>
		///   <para>The bits per pixel value of the raster PDF page. This is the same value used as the <i>bitsPerPixel</i> parameter value to the
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file. You can set the value of
		///       <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.DisplayDepth">CodecsPdfLoadOptions.DisplayDepth</see> to this value to load a PDF page in the original
		///       bits per pixel value it was saved at.</para>
		///   <para>This property is guarranteed to contain accurate information only if the value of <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.IsLeadPdf" /> is <strong>true</strong>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</example>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x000044AC File Offset: 0x000038AC
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x000044C0 File Offset: 0x000038C0
		public int BitsPerPixel
		{
			get
			{
				return this._nBitsPerPixel;
			}
			set
			{
				this._nBitsPerPixel = value;
			}
		}

		/// <summary>Gets or sets the format (compression) type of the raster PDF page. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>One of <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.RasPdfXyz</see> that indicates the format (compression) type of the raster PDF page. If the
		///       source file is not a raster PDF, the value of this property will be <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.Unknown</see>.</value>
		/// <remarks>
		///   <para>This is the same value used as the <i>format</i> parameter value to the <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to
		///       create this file.</para>
		///   <para>This property is guarranteed to contain accurate information only if the value of <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.IsLeadPdf" /> is <strong>true</strong>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</example>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x000044D4 File Offset: 0x000038D4
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x000044E8 File Offset: 0x000038E8
		public RasterImageFormat Format
		{
			get
			{
				return (RasterImageFormat)this._Format;
			}
			set
			{
				this._Format = (int)value;
			}
		}

		/// <summary>Gets or sets the width of the PDF page in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The width of the PDF page in pixels.</value>
		/// <remarks>
		///   <para>The width of the page in pixels. This is the same width of the <see cref="T:Leadtools.RasterImage" /> object to the
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</example>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x000044FC File Offset: 0x000038FC
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00004510 File Offset: 0x00003910
		public int Width
		{
			get
			{
				return this._nWidth;
			}
			set
			{
				this._nWidth = value;
			}
		}

		/// <summary>Gets or sets the height of the PDF page in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The height of the PDF page in pixels.</value>
		/// <remarks>
		///   <para>The height of the page in pixels. This is the same height of the <see cref="T:Leadtools.RasterImage" /> object to the
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</example>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00004524 File Offset: 0x00003924
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x00004538 File Offset: 0x00003938
		public int Height
		{
			get
			{
				return this._nHeight;
			}
			set
			{
				this._nHeight = value;
			}
		}

		/// <summary>Gets or sets the horizontal resolution of the PDF page in dots per inch. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The horizontal resolution of the PDF page in dots per inch.</value>
		/// <remarks>
		///   <para>This is the same horizontal resolution of the <see cref="T:Leadtools.RasterImage" /> object to the
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file if
		///       <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.UseImageResolution">CodecsPdfSaveOptions.UseImageResolution</see> was set to
		///       <strong>true</strong>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</example>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0000454C File Offset: 0x0000394C
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00004560 File Offset: 0x00003960
		public int XResolution
		{
			get
			{
				return this._XResolution;
			}
			set
			{
				this._XResolution = value;
			}
		}

		/// <summary>Gets or sets the vertical resolution of the PDF page in dots per inch. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The vertical resolution of the PDF page in dots per inch.</value>
		/// <remarks>
		///   <para>This is the same vertical resolution of the <see cref="T:Leadtools.RasterImage" /> object to the
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method used to create this file if
		///       <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.UseImageResolution">CodecsPdfSaveOptions.UseImageResolution</see> was set to
		///       <strong>true</strong>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</example>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00004574 File Offset: 0x00003974
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00004588 File Offset: 0x00003988
		public int YResolution
		{
			get
			{
				return this._YResolution;
			}
			set
			{
				this._YResolution = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0000459C File Offset: 0x0000399C
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x000045C0 File Offset: 0x000039C0
		public int Resolution
		{
			get
			{
				int xresolution = this._XResolution;
				int yresolution = this._YResolution;
				return (xresolution > yresolution) ? xresolution : yresolution;
			}
			set
			{
				this._XResolution = value;
				this._YResolution = value;
			}
		}

		/// <summary>Gets or sets the version of PDF file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>One of the <see cref="T:Leadtools.Codecs.CodecsRasterPdfVersion" /> enumeration members that indicate the version of the PDF file.</value>
		/// <remarks>
		///   <para>This is the same value as <see cref="P:Leadtools.Codecs.CodecsPdfSaveOptions.Version">CodecsPdfSaveOptions.Version</see> used
		///       when saving this file with the <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> method.</para>
		///   <para>This property is guarranteed to contain accurate information only if the value of <see cref="P:Leadtools.Codecs.CodecsRasterPdfInfo.IsLeadPdf" /> is <strong>true</strong>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</example>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x000045DC File Offset: 0x000039DC
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x000045F0 File Offset: 0x000039F0
		public CodecsRasterPdfVersion Version
		{
			get
			{
				return (CodecsRasterPdfVersion)this._Version;
			}
			set
			{
				this._Version = (RASTERPDFVERSION)value;
			}
		}

		// Token: 0x04000679 RID: 1657
		private int _bIsLeadPdf;

		// Token: 0x0400067A RID: 1658
		private int _nBitsPerPixel;

		// Token: 0x0400067B RID: 1659
		private int _Format;

		// Token: 0x0400067C RID: 1660
		private int _nWidth;

		// Token: 0x0400067D RID: 1661
		private int _nHeight;

		// Token: 0x0400067E RID: 1662
		private int _XResolution;

		// Token: 0x0400067F RID: 1663
		private int _YResolution;

		// Token: 0x04000680 RID: 1664
		private RASTERPDFVERSION _Version;
	}
}
