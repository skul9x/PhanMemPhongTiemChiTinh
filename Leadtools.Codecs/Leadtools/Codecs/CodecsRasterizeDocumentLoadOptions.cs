using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Contains set options for loading a document file as a raster image (rasterization). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>LEADTOOLS provides support for loading a document as a raster image. Documents formats such as PDF, XPS, DOC/DOCX, PPT/PPTX, XLS/XLSX, RTF and Text
	///        do not contain physical width, height or resolution. It is up to the loader (in this case, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object) to
	///        specify the transformation from logical coordinates to physical pixels through a process called rasterization.</para>
	///   <para>Rasterization is the process of converting a document to a raster image. To check if a certain file on disk (or in a .NET stream)
	///        contains a document file rather than a regular raster image, call the <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformation(System.String,System.Boolean)">RasterCodecs.GetInformation</see> o
	///        <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> method and
	///        check the <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.IsDocumentFile">CodecsDocumentImageInfo.IsDocumentFile</see> property. Here is a code
	///        snippet:</para>
	///   <para>
	///     <pre>
	///       <code>
	///        CodecsImageInfo imageInfo = rasterCodecsInstance.GetInformation(fileName, true);
	///        if(imageInfo.Document.IsDocumentFile)
	///        {
	///           // A document file (PDF, XPS, DOC/DOCX, PPT/PPTX, XLS/XLSX, etc), show the original document size:
	///           Console.WriteLine("Document file, original size is {0} by {1} {2}",
	///              imageInfo.Document.PageWidth, imageInfo.Document.PageHeight, imageInfo.Document.Unit);
	///
	///           // Your code specific to rasterization based on the original document size goes here
	///        }
	///        </code>
	///     </pre>
	///   </para>
	///   <para>To rasterize a document file, set the properties of the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" /> to the required value.
	///        For example, the following code snippet will instruct LEADTOOLS to fit any document files into 8.5 by 11 inches at 300 paper size.
	///        Every document file loaded with the <see cref="M:Leadtools.Codecs.RasterCodecs.Load(System.String)">RasterCodecs.Load</see> or <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see> methods will have width/height of no more
	///        than 2550 by 3300 pixels with a resolution of 300 by 300:</para>
	///   <para>
	///     <pre>
	///       <code>
	///        CodecsRasterizeDocumentLoadOptions rasterDocumentLoadOptions = rasterCodecsInstance.Options.RasterizeDocument.Load;
	///        // Set the size mode, we want to fit
	///        rasterDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit;
	///        // Set the page size
	///        rasterDocumentLoadOptions.PageWidth = 8.5;
	///        rasterDocumentLoadOptions.PageHeight = 11;
	///        rasterDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch;
	///        // And the resolution
	///        rasterDocumentLoadOptions.XResolution = 300;
	///        rasterDocumentLoadOptions.YResolution = 300;
	///
	///        // Load the image
	///        RasterImage image = rasterCodecsInstance.Load(fileName);
	///
	///        // Show its pixel size, it should be less than or equal to
	///        // 2550 by 3300 pixels (8.5 * 300 by 11 * 300)
	///        Console.WriteLine("Loaded image size: {0} by {1} pixels at {2} by {3}",
	///        image.ImageWidth, image.ImageHeight, image.XResolution, image.YResolution);
	///        </code>
	///     </pre>
	///   </para>
	///   <para>The <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" /> class contains the following properties:</para>
	///   <list type="table">
	///     <listheader>
	///       <term>Property</term>
	///       <description>Description</description>
	///     </listheader>
	///     <item>
	///       <term>
	///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /></term>
	///       <description>
	///         <para>The result page width and height (in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />). The value of the result raster image width and height
	///        in pixels depends on the current resolution and size mode values.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>
	///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /></term>
	///       <description>
	///         <para>The size of the margins to leave from the left, top, right and bottom in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />. Currently, only
	///        <see cref="T:Leadtools.Codecs.CodecsRtfLoadOptions">RTF</see> and <see cref="T:Leadtools.Codecs.CodecsTxtLoadOptions">TXT</see> documents support margins.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>
	///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />
	///       </term>
	///       <description>
	///         <para>The units to use for the <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" />,
	///        <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /> values.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>
	///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution" /></term>
	///       <description>
	///         <para>The resolution to use when rasterization the document files. A value of 0 means using the current screen resolution
	///        (usually 96). The resolution controls the pixel density of the result raster image. For example, if you specify 8.5 by 11 inches
	///        page width and height and a resolution of 96, the result image will have a pixel width and height of (8.5 * 96 = 816) and
	///        (11 * 96 = 1056) pixels. This is suitable for viewing at a 100 percent zoom but when you start zooming in, the image
	///        will get pixelated. Pixelation may also occur if you send the raster image to a printer, since printers usually have
	///        much higher resolution than a screen.</para>
	///         <para>If zooming in or high quality printing is a requirement in your code, then a higher resolution value must be specified, for
	///        example 300 by 300. For an 8.5 by 11 inch document, this results in a raster image size if (8.5 * 300 = 2550) and
	///        (11 * 300 = 3300) pixels. More than suitable for printing or zooming in. Keep in mind that increasing the resolution will increase
	///        the memory used to hold the image data. Finding the right balance between pixel density and memory consumption depends on your
	///        application needs.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>
	///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.SizeMode" />
	///       </term>
	///       <description>
	///         <para>Controls the transformation used when converting the logical size specified in page width and height to the physical raster image
	///        size. Refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode" /> for more information.</para>
	///       </description>
	///     </item>
	///   </list>
	///   <para>Refer to the C# and VB Rasterize Document Demo that ships with your version of LEADTOOLS for an interactive demonstration of
	///        <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	/// </remarks>
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
	/// <keywords>PDFv14|PDFv15|PDFA|PDF/A|PDF v1.4|PDF v1.5|DOC|Word</keywords>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
	/// <example>
	///   <para>
	///     <para>This example will load a PDF document using different rasterize document options and show its effect on the result raster image
	///        width, height and resolution.</para>
	///   </para>
	///   <code lang="VB">      Public Sub RasterizeDocumentExample()
	///    ' Initialize the RasterCodecs object to use
	///    Dim codecs As New RasterCodecs()
	///    ' Enable using the RasterizeDocumentOptions
	///    Dim rasterizeDocumentLoadOptions As CodecsRasterizeDocumentLoadOptions = codecs.Options.RasterizeDocument.Load
	///
	///    ' No margins (only used with RTF and TXT files)
	///    rasterizeDocumentLoadOptions.LeftMargin = 0
	///    rasterizeDocumentLoadOptions.TopMargin = 0
	///    rasterizeDocumentLoadOptions.RightMargin = 0
	///    rasterizeDocumentLoadOptions.BottomMargin = 0
	///
	///    ' The PDF file we are testing. This could be an XPS, RTF, TXT or XLS file as well
	///    Dim imageFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Leadtools.pdf")
	///
	///    ' Show the file information
	///    Using imageInfo As CodecsImageInfo = codecs.GetInformation(imageFileName, True)
	///       Dim documentImageInfo As CodecsDocumentImageInfo = imageInfo.Document
	///
	///       ' If this is a document file, show the document information
	///       If documentImageInfo.IsDocumentFile Then
	///          Console.WriteLine("Document file")
	///          Console.WriteLine("  Original size is: {0} by {1} {2}", _
	///             documentImageInfo.PageWidth, documentImageInfo.PageHeight, documentImageInfo.Unit)
	///
	///          Console.WriteLine("  Using current rasterization, load size will be: {0} by {1} pixels at {2} by {3}", _
	///             imageInfo.Width, imageInfo.Height, imageInfo.XResolution, imageInfo.YResolution)
	///       Else
	///          ' Regular raster image, show the image information
	///          Console.WriteLine("Raster file")
	///          Console.WriteLine("  Original size is: {0} by {1} pixels at {2} by {3}", _
	///             imageInfo.Width, imageInfo.Height, imageInfo.XResolution, imageInfo.YResolution)
	///       End If
	///    End Using
	///
	///    ' Example 1. Load at original document size at 300 DPI
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.None
	///    rasterizeDocumentLoadOptions.XResolution = 300
	///    rasterizeDocumentLoadOptions.YResolution = 300
	///
	///    Using image As RasterImage = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
	///       ShowResult(codecs, image)
	///    End Using
	///
	///    ' Example 2. Fit the document at 640 by 480 pixels at 96 DPI keeping the aspect ratio
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit
	///    rasterizeDocumentLoadOptions.PageWidth = 640
	///    rasterizeDocumentLoadOptions.PageHeight = 480
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Pixel
	///    rasterizeDocumentLoadOptions.XResolution = 96
	///    rasterizeDocumentLoadOptions.YResolution = 96
	///
	///    Using image As RasterImage = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
	///       ShowResult(codecs, image)
	///    End Using
	///
	///    ' Example 3. Fit the document at 8.5 by 11 inches at 96 DPI keeping the aspect ratio
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit
	///    rasterizeDocumentLoadOptions.PageWidth = 8.5
	///    rasterizeDocumentLoadOptions.PageHeight = 11
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch
	///    rasterizeDocumentLoadOptions.XResolution = 300
	///    rasterizeDocumentLoadOptions.YResolution = 300
	///
	///    Using image As RasterImage = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
	///       ShowResult(codecs, image)
	///    End Using
	///
	///    ' Example 4. Stretch the image to always be 4 by 4 inches at 150 DPI. Aspect ratio may differ
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Stretch
	///    rasterizeDocumentLoadOptions.PageWidth = 4
	///    rasterizeDocumentLoadOptions.PageHeight = 4
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch
	///    rasterizeDocumentLoadOptions.XResolution = 150
	///    rasterizeDocumentLoadOptions.YResolution = 150
	///
	///    Using image As RasterImage = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1)
	///       ShowResult(codecs, image)
	///    End Using
	///
	///    codecs.Dispose()
	/// End Sub
	///
	/// Private Shared Sub ShowResult(ByVal codecs As RasterCodecs, ByVal image As RasterImage)
	///    Dim rasterizeDocumentLoadOptions As CodecsRasterizeDocumentLoadOptions = codecs.Options.RasterizeDocument.Load
	///
	///    Console.WriteLine("Showing result..")
	///    Console.WriteLine("  Current rasterization options:")
	///    Console.WriteLine("    Size mode is: {0}", rasterizeDocumentLoadOptions.SizeMode)
	///    Console.WriteLine("    Page size is {0} by {1} {2}", _
	///       rasterizeDocumentLoadOptions.PageWidth, rasterizeDocumentLoadOptions.PageHeight, rasterizeDocumentLoadOptions.Unit)
	///    Console.WriteLine("    Resolution is {0} by {1}", _
	///       rasterizeDocumentLoadOptions.XResolution, rasterizeDocumentLoadOptions.YResolution)
	///
	///    Console.WriteLine("  Loaded raster image size is: {0} by {1} at {2} by {3}", _
	///       image.ImageWidth, image.ImageHeight, image.XResolution, image.YResolution)
	///
	///    ' Code to verify our results
	///
	///    ' Get the suggested page width and height in pixels
	///    Dim pageWidthInPixels As Double
	///    Dim pageHeightInPixels As Double
	///
	///    Select Case rasterizeDocumentLoadOptions.Unit
	///       Case CodecsRasterizeDocumentUnit.Inch
	///          pageWidthInPixels = rasterizeDocumentLoadOptions.PageWidth * rasterizeDocumentLoadOptions.XResolution
	///          pageHeightInPixels = rasterizeDocumentLoadOptions.PageHeight * rasterizeDocumentLoadOptions.YResolution
	///
	///       Case CodecsRasterizeDocumentUnit.Millimeter
	///          pageWidthInPixels = rasterizeDocumentLoadOptions.PageWidth * rasterizeDocumentLoadOptions.XResolution * 25.400000025908
	///          pageHeightInPixels = rasterizeDocumentLoadOptions.PageHeight * rasterizeDocumentLoadOptions.YResolution * 25.400000025908
	///
	///       Case CodecsRasterizeDocumentUnit.Pixel
	///          pageWidthInPixels = rasterizeDocumentLoadOptions.PageWidth
	///          pageHeightInPixels = rasterizeDocumentLoadOptions.PageHeight
	///    End Select
	///
	///    ' Verify
	///    Select Case rasterizeDocumentLoadOptions.SizeMode
	///       Case CodecsRasterizeDocumentSizeMode.Fit, CodecsRasterizeDocumentSizeMode.FitAlways
	///          ' The image width/height must not be greater than suggested page width/height
	///          Console.WriteLine("Image width/height must be less than or equal to page width/height")
	///          System.Diagnostics.Debug.Assert(image.ImageWidth &lt;= pageWidthInPixels)
	///          System.Diagnostics.Debug.Assert(image.ImageHeight &lt;= pageHeightInPixels)
	///
	///       Case CodecsRasterizeDocumentSizeMode.FitWidth
	///          ' The image width must be equal to the suggested page width
	///          Console.WriteLine("Image width must be equal to page width")
	///          System.Diagnostics.Debug.Assert(image.ImageWidth = pageWidthInPixels)
	///
	///       Case CodecsRasterizeDocumentSizeMode.Stretch
	///          ' The image width/height must be equal to the suggested page width/height
	///          Console.WriteLine("Image width/height must be equal to suggested page width/height")
	///          System.Diagnostics.Debug.Assert(image.ImageWidth = pageWidthInPixels)
	///          System.Diagnostics.Debug.Assert(image.ImageHeight = pageHeightInPixels)
	///
	///       Case CodecsRasterizeDocumentSizeMode.None
	///          Console.WriteLine("Loading at original document page size")
	///          ' No checking
	///    End Select
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterizeDocumentExample()
	/// {
	///    // Initialize the RasterCodecs object to use
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Enable using the RasterizeDocumentOptions
	///    CodecsRasterizeDocumentLoadOptions rasterizeDocumentLoadOptions = codecs.Options.RasterizeDocument.Load;
	///
	///    // No margins (only used with RTF and TXT files)
	///    rasterizeDocumentLoadOptions.LeftMargin = 0;
	///    rasterizeDocumentLoadOptions.TopMargin = 0;
	///    rasterizeDocumentLoadOptions.RightMargin = 0;
	///    rasterizeDocumentLoadOptions.BottomMargin = 0;
	///
	///    // The PDF file we are testing. This could be an XPS, RTF, TXT or XLS file as well
	///    string imageFileName = Path.Combine(LEAD_VARS.ImagesDir,"Leadtools.pdf");
	///
	///    // Show the file information
	///    using(CodecsImageInfo imageInfo = codecs.GetInformation(imageFileName, true))
	///    {
	///       CodecsDocumentImageInfo documentImageInfo = imageInfo.Document;
	///
	///       // If this is a document file, show the document information
	///       if(documentImageInfo.IsDocumentFile)
	///       {
	///          Console.WriteLine("Document file");
	///          Console.WriteLine("  Original size is: {0} by {1} {2}",
	///             documentImageInfo.PageWidth, documentImageInfo.PageHeight, documentImageInfo.Unit);
	///
	///          Console.WriteLine("  Using current rasterization, load size will be: {0} by {1} pixels at {2} by {3}",
	///             imageInfo.Width, imageInfo.Height, imageInfo.XResolution, imageInfo.YResolution);
	///       }
	///       else
	///       {
	///          // Regular raster image, show the image information
	///          Console.WriteLine("Raster file");
	///          Console.WriteLine("  Original size is: {0} by {1} pixels at {2} by {3}",
	///             imageInfo.Width, imageInfo.Height, imageInfo.XResolution, imageInfo.YResolution);
	///       }
	///    }
	///
	///    // Example 1. Load at original document size at 300 DPI
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.None;
	///    rasterizeDocumentLoadOptions.XResolution = 300;
	///    rasterizeDocumentLoadOptions.YResolution = 300;
	///
	///    using(RasterImage image = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
	///    {
	///       ShowResult(codecs, image);
	///    }
	///
	///    // Example 2. Fit the document at 640 by 480 pixels at 96 DPI keeping the aspect ratio
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit;
	///    rasterizeDocumentLoadOptions.PageWidth = 640;
	///    rasterizeDocumentLoadOptions.PageHeight = 480;
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Pixel;
	///    rasterizeDocumentLoadOptions.XResolution = 96;
	///    rasterizeDocumentLoadOptions.YResolution = 96;
	///
	///    using(RasterImage image = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
	///    {
	///       ShowResult(codecs, image);
	///    }
	///
	///    // Example 3. Fit the document at 8.5 by 11 inches at 96 DPI keeping the aspect ratio
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit;
	///    rasterizeDocumentLoadOptions.PageWidth = 8.5;
	///    rasterizeDocumentLoadOptions.PageHeight = 11;
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch;
	///    rasterizeDocumentLoadOptions.XResolution = 300;
	///    rasterizeDocumentLoadOptions.YResolution = 300;
	///
	///    using(RasterImage image = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
	///    {
	///       ShowResult(codecs, image);
	///    }
	///
	///    // Example 4. Stretch the image to always be 4 by 4 inches at 150 DPI. Aspect ratio may differ
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Stretch;
	///    rasterizeDocumentLoadOptions.PageWidth = 4;
	///    rasterizeDocumentLoadOptions.PageHeight = 4;
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch;
	///    rasterizeDocumentLoadOptions.XResolution = 150;
	///    rasterizeDocumentLoadOptions.YResolution = 150;
	///
	///    using(RasterImage image = codecs.Load(imageFileName, 0, CodecsLoadByteOrder.BgrOrGray, 1, 1))
	///    {
	///       ShowResult(codecs, image);
	///    }
	///
	///    codecs.Dispose();
	/// }
	///
	/// private static void ShowResult(RasterCodecs codecs, RasterImage image)
	/// {
	///    CodecsRasterizeDocumentLoadOptions rasterizeDocumentLoadOptions = codecs.Options.RasterizeDocument.Load;
	///
	///    Console.WriteLine("Showing result..");
	///    Console.WriteLine("  Current rasterization options:");
	///    Console.WriteLine("    Size mode is: {0}", rasterizeDocumentLoadOptions.SizeMode);
	///    Console.WriteLine("    Page size is {0} by {1} {2}",
	///       rasterizeDocumentLoadOptions.PageWidth, rasterizeDocumentLoadOptions.PageHeight, rasterizeDocumentLoadOptions.Unit);
	///    Console.WriteLine("    Resolution is {0} by {1}",
	///       rasterizeDocumentLoadOptions.XResolution, rasterizeDocumentLoadOptions.YResolution);
	///
	///    Console.WriteLine("  Loaded raster image size is: {0} by {1} at {2} by {3}",
	///       image.ImageWidth, image.ImageHeight, image.XResolution, image.YResolution);
	///
	///    // Code to verify our results
	///
	///    // Get the suggested page width and height in pixels
	///    double pageWidthInPixels;
	///    double pageHeightInPixels;
	///
	///    switch(rasterizeDocumentLoadOptions.Unit)
	///    {
	///       case CodecsRasterizeDocumentUnit.Inch:
	///          pageWidthInPixels = rasterizeDocumentLoadOptions.PageWidth * rasterizeDocumentLoadOptions.XResolution;
	///          pageHeightInPixels = rasterizeDocumentLoadOptions.PageHeight * rasterizeDocumentLoadOptions.YResolution;
	///          break;
	///
	///       case CodecsRasterizeDocumentUnit.Millimeter:
	///          pageWidthInPixels = rasterizeDocumentLoadOptions.PageWidth * rasterizeDocumentLoadOptions.XResolution * 25.400000025908000026426160026955;
	///          pageHeightInPixels = rasterizeDocumentLoadOptions.PageHeight * rasterizeDocumentLoadOptions.YResolution * 25.400000025908000026426160026955;
	///          break;
	///
	///       case CodecsRasterizeDocumentUnit.Pixel:
	///       default:
	///          pageWidthInPixels = rasterizeDocumentLoadOptions.PageWidth;
	///          pageHeightInPixels = rasterizeDocumentLoadOptions.PageHeight;
	///          break;
	///    }
	///
	///    // Verify
	///    switch(rasterizeDocumentLoadOptions.SizeMode)
	///    {
	///       case CodecsRasterizeDocumentSizeMode.Fit:
	///       case CodecsRasterizeDocumentSizeMode.FitAlways:
	///          // The image width/height must not be greater than suggested page width/height
	///          Console.WriteLine("Image width/height must be less than or equal to page width/height");
	///          System.Diagnostics.Debug.Assert(image.ImageWidth &lt;= pageWidthInPixels);
	///          System.Diagnostics.Debug.Assert(image.ImageHeight &lt;= pageHeightInPixels);
	///          break;
	///
	///       case CodecsRasterizeDocumentSizeMode.FitWidth:
	///          // The image width must be equal to the suggested page width
	///          Console.WriteLine("Image width must be equal to page width");
	///          System.Diagnostics.Debug.Assert(image.ImageWidth == pageWidthInPixels);
	///          break;
	///
	///       case CodecsRasterizeDocumentSizeMode.Stretch:
	///          // The image width/height must be equal to the suggested page width/height
	///          Console.WriteLine("Image width/height must be equal to suggested page width/height");
	///          System.Diagnostics.Debug.Assert(image.ImageWidth == pageWidthInPixels);
	///          System.Diagnostics.Debug.Assert(image.ImageHeight == pageHeightInPixels);
	///          break;
	///
	///       case CodecsRasterizeDocumentSizeMode.None:
	///       default:
	///          Console.WriteLine("Loading at original document page size");
	///          // No checking
	///          break;
	///    }
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x02000276 RID: 630
	public class CodecsRasterizeDocumentLoadOptions
	{
		// Token: 0x06000A09 RID: 2569 RVA: 0x000241C8 File Offset: 0x000235C8
		internal CodecsRasterizeDocumentLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsRasterizeDocumentLoadOptions()
		{
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00023C2C File Offset: 0x0002302C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.PageWidth", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1536L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.PageHeight", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1544L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.LeftMargin", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1552L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.TopMargin", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1560L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.RightMargin", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1568L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.BottomMargin", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1576L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.Unit", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1584L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.XResolution", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1588L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.YResolution", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1592L));
			CodecsOptionsSerializer.WriteOption(dic, "RasterizeDocument.Load.SizeMode", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1596L));
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00023DD4 File Offset: 0x000231D4
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			double defaultValue = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1536L);
			double num = CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.PageWidth", defaultValue);
			if (num <= 0.0)
			{
				throw new ArgumentOutOfRangeException("PageWidth", "Must be a value greater than 0");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1536L) = num;
			double defaultValue2 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1544L);
			double num2 = CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.PageHeight", defaultValue2);
			if (num2 <= 0.0)
			{
				throw new ArgumentOutOfRangeException("PageHeight", "Must be a value greater than 0");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1544L) = num2;
			double defaultValue3 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1552L);
			double num3 = CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.LeftMargin", defaultValue3);
			if (num3 < 0.0)
			{
				throw new ArgumentOutOfRangeException("LeftMargin", "Must be a value greater or equal to 0");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1552L) = num3;
			double defaultValue4 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1560L);
			double num4 = CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.TopMargin", defaultValue4);
			if (num4 < 0.0)
			{
				throw new ArgumentOutOfRangeException("TopMargin", "Must be a value greater or equal to 0");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1560L) = num4;
			double defaultValue5 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1568L);
			double num5 = CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.RightMargin", defaultValue5);
			if (num5 < 0.0)
			{
				throw new ArgumentOutOfRangeException("RightMargin", "Must be a value greater or equal to 0");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1568L) = num5;
			double defaultValue6 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1576L);
			double num6 = CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.BottomMargin", defaultValue6);
			if (num6 < 0.0)
			{
				throw new ArgumentOutOfRangeException("BottomMargin", "Must be a value greater or equal to 0");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1576L) = num6;
			CodecsRasterizeDocumentUnit defaultValue7 = (CodecsRasterizeDocumentUnit)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1584L));
			CodecsRasterizeDocumentUnit codecsRasterizeDocumentUnit = (CodecsRasterizeDocumentUnit)CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.Unit", (int)defaultValue7);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1584L) = (int)codecsRasterizeDocumentUnit;
			int defaultValue8 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1588L);
			int num7 = CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.XResolution", defaultValue8);
			if (num7 < 0)
			{
				throw new ArgumentOutOfRangeException("XResolution", "Must be a value greater or equal to 0");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1588L) = num7;
			int defaultValue9 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1592L);
			int num8 = CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.YResolution", defaultValue9);
			if (num8 < 0)
			{
				throw new ArgumentOutOfRangeException("YResolution", "Must be a value greater or equal to 0");
			}
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1592L) = num8;
			CodecsRasterizeDocumentSizeMode defaultValue10 = (CodecsRasterizeDocumentSizeMode)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1596L));
			CodecsRasterizeDocumentSizeMode codecsRasterizeDocumentSizeMode = (CodecsRasterizeDocumentSizeMode)CodecsOptionsSerializer.ReadOption(dic, "RasterizeDocument.Load.SizeMode", (int)defaultValue10);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1596L) = (int)codecsRasterizeDocumentSizeMode;
		}

		/// <summary>Gets or sets the resulting raster image suggested width in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Double" /> value that indicates the resulting <see cref="T:Leadtools.RasterImage" /> suggested width in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />.
		///       Default value is <strong>8.5</strong> inches. The value of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> must be greater than 0.</value>
		/// <remarks>
		///   <para>The value of the resulting raster image width and height in pixels depends on the current resolution and size mode values. For
		///       more information refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
		///   <para>Use <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> to set the result raster image suggested height. <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> are in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />.</para>
		///   <para>When the value of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.SizeMode" /> is set to
		///       <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.None</see>, the original document size
		///       is kept and hence <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> will not be used.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0001BDC8 File Offset: 0x0001B1C8
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x000241E4 File Offset: 0x000235E4
		public unsafe double PageWidth
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1536L);
			}
			set
			{
				if (value <= 0.0)
				{
					throw new ArgumentOutOfRangeException("PageWidth", "Must be a value greater than 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1536L) = value;
			}
		}

		/// <summary>Gets or sets the resulting raster image suggested height in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Double" /> value that indicate the resulting <see cref="T:Leadtools.RasterImage" /> suggested height in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />.
		///       Default value is <strong>11</strong> inches. The value of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> must be greater than 0.</value>
		/// <remarks>
		///   <para>The values of the resulting raster image width and height in pixels depends on the current resolution and size mode values. For
		///       more information refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
		///   <para>Use <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> to set the resulting raster image suggested height. <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> are in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" />.</para>
		///   <para>When the value of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.SizeMode" /> is set to
		///       <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.None</see>, the original document size
		///       is kept and hence <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> will not be used.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x0001BDF4 File Offset: 0x0001B1F4
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x0002422C File Offset: 0x0002362C
		public unsafe double PageHeight
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1544L);
			}
			set
			{
				if (value <= 0.0)
				{
					throw new ArgumentOutOfRangeException("PageHeight", "Must be a value greater than 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1544L) = value;
			}
		}

		/// <summary>Gets or sets the left margin value when rasterizing a document to a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Double" /> value that indicates the margin value in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" /> to use when rasterizing a document to
		///       a raster image. Default value is <strong>1.25</strong> inches. The value of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" /> must be greater than or
		///       equal to 0.</value>
		/// <remarks>
		///   <para>The values of the <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /> are only used when loading RTF and TXT documents. They are not used when loading
		///       other document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX and XLS/XLSX.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0001BE20 File Offset: 0x0001B220
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x00024274 File Offset: 0x00023674
		public unsafe double LeftMargin
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1552L);
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("LeftMargin", "Must be a value greater or equal to 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1552L) = value;
			}
		}

		/// <summary>Gets or sets the top margin value when rasterizing a document to a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Double" /> value that indicates the margin value in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" /> to use when rasterizing a document to
		///       a raster image. Default value is <strong>1.0</strong> inches. The value of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" /> must be greater than or
		///       equal to 0.</value>
		/// <remarks>
		///   <para>The values of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /> are only used when loading RTF and TXT documents. They are not used when loading
		///       other document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX and XLS/XLSX.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0001BE4C File Offset: 0x0001B24C
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x000242BC File Offset: 0x000236BC
		public unsafe double TopMargin
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1560L);
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("TopMargin", "Must be a value greater or equal to 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1560L) = value;
			}
		}

		/// <summary>Gets or sets the right margin value when rasterizing a document to a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Double" /> value that indicates the margin value in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" /> to use when rasterizing a document to
		///       a raster image. Default value is <strong>1.25</strong> inches. The value of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> must be greater than or
		///       equal to 0.</value>
		/// <remarks>
		///   <para>The value of the <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /> are only used when loading RTF and TXT documents. They are not used when loading
		///       other document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX and XLS/XLSX.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0001BE78 File Offset: 0x0001B278
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x00024304 File Offset: 0x00023704
		public unsafe double RightMargin
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1568L);
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("RightMargin", "Must be a value greater or equal to 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1568L) = value;
			}
		}

		/// <summary>Gets or sets the bottom margin value when rasterizing a document to a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.Double" /> value that indicate the margin value in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.Unit" /> to use when rasterizing a document to
		///       a raster image. Default value is <strong>1.0</strong> inches. The value of <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /> must be greater than or
		///       equal to 0.</value>
		/// <remarks>
		///   <para>The value of the <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /> are only used when loading RTF and TXT documents. They are not used when loading
		///       other document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX and XLS/XLSX.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0001BEA4 File Offset: 0x0001B2A4
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x0002434C File Offset: 0x0002374C
		public unsafe double BottomMargin
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1576L);
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("BottomMargin", "Must be a value greater or equal to 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1576L) = value;
			}
		}

		/// <summary>Gets or sets the units to use for <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" />,
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /> values. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit" /> enumeration member that specify the unit to use for
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.LeftMargin" />,
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.TopMargin" />, <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.RightMargin" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.BottomMargin" /> values. Default value
		///       is <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit">CodecsRasterizeDocumentUnit.Inch</see></value>
		/// <remarks>
		///   <para>When using a pixel unit (<see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit">CodecsRasterizeDocumentUnit.Pixel</see>), the
		///       page width and height are multiplied by the current resolution(<see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution" />) to
		///       detemine the final physical page size).</para>
		///   <para>Possible values are:</para>
		///   <list type="table">
		///     <listheader>
		///       <term>Value</term>
		///       <description>Description</description>
		///     </listheader>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit">CodecsRasterizeDocumentUnit.Pixel</see>
		///       </term>
		///       <description>
		///         <para>The page width, height or margins are in pixels</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit">CodecsRasterizeDocumentUnit.Inch</see>
		///       </term>
		///       <description>
		///         <para>The page width, height or margins are in inches</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentUnit">CodecsRasterizeDocumentUnit.Millimeter</see>
		///       </term>
		///       <description>
		///         <para>The page width, height or margins are in millimeters</para>
		///       </description>
		///     </item>
		///   </list>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x0001BED0 File Offset: 0x0001B2D0
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x0001BEFC File Offset: 0x0001B2FC
		public unsafe CodecsRasterizeDocumentUnit Unit
		{
			get
			{
				return (CodecsRasterizeDocumentUnit)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1584L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1584L) = (int)value;
			}
		}

		/// <summary>Gets or sets the horizontal resolution to use when rasterization document files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An <see cref="T:System.Int32" /> value that indicates the horizontal resolution to use when rasterization occurs on document files such
		///       as PDF and XPS. A value of 0 means use the current screen resolution. The default value is 150.</value>
		/// <remarks>
		///   <para>The resolution controls the pixel density of the resulting raster image. For example, if you specify 8.5 by 11 inches
		///       page width and height and a resolution of 96, the resulting image will have a pixel width and height of (8.5 * 96 = 816) and
		///       (11 * 96 = 1056) pixels. This is suitable for viewing at a 100 percent zoom but when you start zooming in, the image
		///       will get pixelated. Pixelation may also occur if you send the raster image to a printer, since printers usually have
		///       much higher resolution than a screen.</para>
		///   <para>If zooming in or high quality printing is a requirement in your code, then a higher resolution value must be specified, for
		///       example 300 by 300. For an 8.5 by 11 inches document, this results in a raster image size if (8.5 * 300 = 2550) and
		///       (11 * 300 = 3300) pixels. More than suitable for printing or zooming in. Keep in mind that increasing the resolution will increase
		///       the memory used to hold the image data. Finding the right balance between pixel density and memory consumption depends on your
		///       application needs.</para>
		///   <para>After the <see cref="T:Leadtools.RasterImage" /> is loaded, the image resolution set in
		///       <see cref="P:Leadtools.RasterImage.XResolution">RasterImage.XResolution</see> and <see cref="P:Leadtools.RasterImage.YResolution">RasterImage.YResolution</see>
		///       will be the same as <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution" />.</para>
		///   <para>The vertical resolution is specified in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution" />. For most normal usage, the value of
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution" /> should be equal.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0001BF28 File Offset: 0x0001B328
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x00024394 File Offset: 0x00023794
		public unsafe int XResolution
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1588L);
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("XResolution", "Must be a value greater or equal to 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1588L) = value;
			}
		}

		/// <summary>Gets or sets the vertical resolution to use when rasterization document files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An <see cref="T:System.Int32" /> value that indicates the vertical resolution to use when rasterization document files such
		///       as PDF and XPS. A value of 0 means use the current screen resolution. The default value is 150.</value>
		/// <remarks>
		///   <para>The resolution controls the pixel density of the result raster image. For example, if you specify 8.5 by 11 inches
		///       page width and height and a resolution of 96, the result image will have a pixel width and height of (8.5 * 96 = 816) and
		///       (11 * 96 = 1056) pixels. This is suitable for viewing at a 100 percent zoom but when you start zooming in, the image
		///       will get pixelated. Pixelation may also occur if you send the raster image to a printer, since printers usually have
		///       much higher resolution than a screen.</para>
		///   <para>If zooming in or high quality printing is a requirement in your code, then a higher resolution value must be specified, for
		///       example 300 by 300. For an 8.5 by 11 inch document, this results in a raster image size if (8.5 * 300 = 2550) and
		///       (11 * 300 = 3300) pixels. More than suitable for printing or zooming in. Keep in mind that increasing the resolution will increase
		///       the memory used to hold the image data. Finding the right balance between pixel density and memory consumption depends on your
		///       application needs.</para>
		///   <para>After the <see cref="T:Leadtools.RasterImage" /> is loaded, the image resolution set in
		///       <see cref="P:Leadtools.RasterImage.XResolution">RasterImage.XResolution</see> and <see cref="P:Leadtools.RasterImage.YResolution">RasterImage.YResolution</see>
		///       will be the same as <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution" />.</para>
		///   <para>The horizontal resolution is specified in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution" />. For most normal usage, the value of
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution" /> should be equal.</para>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0001BF54 File Offset: 0x0001B354
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x000243D4 File Offset: 0x000237D4
		public unsafe int YResolution
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1592L);
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("YResolution", "Must be a value greater or equal to 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1592L) = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0001BF80 File Offset: 0x0001B380
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x00024414 File Offset: 0x00023814
		public unsafe int Resolution
		{
			get
			{
				CodecsOptions owner = this._owner;
				return (*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1588L) <= *(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1592L)) ? (*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1592L)) : (*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1588L));
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("Resolution", "Must be a value greater or equal to 0");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1588L) = value;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1592L) = value;
			}
		}

		/// <summary>Gets or sets a value that indicates the transformation to use when converting the logical size specified in
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> to the final physical raster image size. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode" /> enumeration member that indicates the transformation to use when
		///       converting the logical size specified in <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> and <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> to the final physical
		///       raster image size. Default value is <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.None</see>.
		///       </value>
		/// <remarks>
		///   <para>LEADTOOLS provides support for loading a document as a raster image. Document formats such as PDF, XPS, DOC/DOCX, PPT/PPTX, XLS/XLSX, RTF and Text
		///       do not contain physical width, height or resolution. It is up to the loader (in this case, the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object) to
		///       specify the transformation from logical coordinates to physical pixels through a process called rasterization.
		///       For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
		///   <para>You can use the <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.SizeMode" /> property to specifiy how to use <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth" /> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight" /> to control the final raster image size. LEADTOOLS will determine the original document size (a value
		///       that can be obtained in <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageWidth">CodecsDocumentImageInfo.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsDocumentImageInfo.PageHeight">CodecsDocumentImageInfo.PageHeight</see>) and then apply the transformation
		///       from this value to determine the final <see cref="T:Leadtools.RasterImage" /> width and height as follows:</para>
		///   <list type="table">
		///     <listheader>
		///       <term>
		///         <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.SizeMode">CodecsRasterizeDocumentLoadOptions.SizeMode</see>
		///       </term>
		///       <description>Description</description>
		///     </listheader>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.None</see>
		///       </term>
		///       <description>
		///         <para>Use the original document width and height. No transformation will be performed and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> are not used.</para>
		///         <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width or height value equals to the original document size.</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.Fit</see>
		///       </term>
		///       <description>
		///         <para>Fit the result raster image into
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> while
		///       maintaining the aspect ratio. If the original document size is smaller than the requested page size, no transformation is performed.</para>
		///         <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width or height equal to or less than the requested
		///       page width or height but not greater.</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.FitAlways</see>
		///       </term>
		///       <description>
		///         <para>Always fit the result raster image into
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> while
		///       maintaining the aspect ratio. If the original document size is smaller than the requested page size, then the resulting
		///       image is scaled up.</para>
		///         <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width or height equal to the requested
		///       page width or height. Not less and not greater.</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.FitWidth</see>
		///       </term>
		///       <description>
		///         <para>Fit the result raster image width into
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> while
		///       maintaining the aspect ratio. The image height will be calculated based on the transformation and 
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see> is not used.</para>
		///         <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width equal to the requested
		///       page width. The height depends on the original document height.</para>
		///       </description>
		///     </item>
		///     <item>
		///       <term>
		///         <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.Stretch</see>
		///       </term>
		///       <description>
		///         <para>The resulting raster image width and height will be exactly equal to
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageWidth">CodecsRasterizeDocumentLoadOptions.PageWidth</see> and
		///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.PageHeight">CodecsRasterizeDocumentLoadOptions.PageHeight</see>. Aspect ratio
		///       might be different than the original document.</para>
		///         <para>The final <see cref="T:Leadtools.RasterImage" /> will have a width and height equal to the requested
		///       page width and height.</para>
		///       </description>
		///     </item>
		///   </list>
		/// </remarks>
		/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <seealso cref="T:Leadtools.Codecs.CodecsDocumentImageInfo" />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</example>
		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x0001BFFC File Offset: 0x0001B3FC
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x0001C028 File Offset: 0x0001B428
		public unsafe CodecsRasterizeDocumentSizeMode SizeMode
		{
			get
			{
				return (CodecsRasterizeDocumentSizeMode)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1596L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1596L) = (int)value;
			}
		}

		// Token: 0x04000894 RID: 2196
		private CodecsOptions _owner;
	}
}
