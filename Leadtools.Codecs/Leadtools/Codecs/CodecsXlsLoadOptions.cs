using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides the options for loading Microsoft Excel 2003 (XLS) documents as a raster image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>XLS|Excel</keywords>
	/// <remarks>
	///   <para>Microsoft Excel 2003 (XLS) files have no physical width or height in pixels. You can use
	///       the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentOptions" /> to control
	///       how the final document is rendered as a raster image. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	///   <para>For more information, refer to 
	///       <see cref="T:L.Topics.FileFormatsXLS">File Formats - XLS Format</see>.</para>
	///   <para>Important note: The XLS file format only supports the following rasterization size modes:
	///       <list type="bullet"><item><description><see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.None</see></description></item><item><description><see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.Fit</see></description></item></list></para>
	///   <para>All other size modes will be treated as <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentSizeMode">CodecsRasterizeDocumentSizeMode.Fit</see></para>
	///   <para>XLS also does not support loading a document using different horizontal or vertical resolution. So if the value of
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.XResolution">CodecsRasterizeDocumentLoadOptions.XResolution</see> and
	///       <see cref="P:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions.YResolution">CodecsRasterizeDocumentLoadOptions.YResolution</see> are different,
	///       the XLS codecs will use the larger of the two values as the resolution to use when rasterizing.</para>
	/// </remarks>
	/// <example>
	///   <para>
	///     <para>This example will load the given Excel 2003 file and render it as a raster image</para>
	///   </para>
	///   <code lang="VB">      Public Sub CodecsXlsOptionsExample()
	///    Dim codecs As New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.Xls")
	///
	///    ' Enable using the RasterizeDocumentOptions
	///    Dim rasterizeDocumentLoadOptions As CodecsRasterizeDocumentLoadOptions = codecs.Options.RasterizeDocument.Load
	///    ' Fit the document at 8.5 by 11 inches at 96 DPI keeping the aspect ratio
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit
	///    rasterizeDocumentLoadOptions.PageWidth = 8.5
	///    rasterizeDocumentLoadOptions.PageHeight = 11
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch
	///    rasterizeDocumentLoadOptions.XResolution = 300
	///    rasterizeDocumentLoadOptions.YResolution = 300
	///
	///    ' Load each sheet in a separate page
	///    codecs.Options.Xls.Load.MultiPageSheet = False
	///
	///    ' Load the source file
	///    Using image As RasterImage = codecs.Load(srcFileName)
	///       ' Show the image information
	///       Console.WriteLine("Image has {0} pages", image.PageCount)
	///       Console.WriteLine("Image size: {0} by {1} pixels at {2} by {3} DPI", _
	///          image.ImageWidth, image.ImageHeight, image.XResolution, image.YResolution)
	///    End Using
	///
	///    ' Clean up
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsXlsOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.Xls");
	///
	///    // Enable using the RasterizeDocumentOptions
	///    CodecsRasterizeDocumentLoadOptions rasterizeDocumentLoadOptions = codecs.Options.RasterizeDocument.Load;
	///    // Fit the document at 8.5 by 11 inches at 96 DPI keeping the aspect ratio
	///    rasterizeDocumentLoadOptions.SizeMode = CodecsRasterizeDocumentSizeMode.Fit;
	///    rasterizeDocumentLoadOptions.PageWidth = 8.5;
	///    rasterizeDocumentLoadOptions.PageHeight = 11;
	///    rasterizeDocumentLoadOptions.Unit = CodecsRasterizeDocumentUnit.Inch;
	///    rasterizeDocumentLoadOptions.XResolution = 300;
	///    rasterizeDocumentLoadOptions.YResolution = 300;
	///
	///    // Load each sheet in a separate page
	///    codecs.Options.Xls.Load.MultiPageSheet = false;
	///
	///    // Load the source file
	///    using(RasterImage image = codecs.Load(srcFileName))
	///    {
	///       // Show the image information
	///       Console.WriteLine("Image has {0} pages", image.PageCount);
	///       Console.WriteLine("Image size: {0} by {1} pixels at {2} by {3} DPI",
	///          image.ImageWidth, image.ImageHeight, image.XResolution, image.YResolution);
	///    }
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
	// Token: 0x02000272 RID: 626
	public class CodecsXlsLoadOptions
	{
		// Token: 0x060009F7 RID: 2551 RVA: 0x00025FE0 File Offset: 0x000253E0
		internal CodecsXlsLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsXlsLoadOptions()
		{
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00025F18 File Offset: 0x00025318
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1528L) & 1) == 1) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Xls.Load.MultiPageSheet", (byte)num != 0);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00025F58 File Offset: 0x00025358
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1528L) & 1) == 1) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Xls.Load.MultiPageSheet", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1528L));
			if (flag)
			{
				num2 |= 1U;
			}
			else
			{
				num2 &= 4294967294U;
			}
			*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1528L) = (int)num2;
		}

		/// <summary>Gets or sets a value that indicates whether to draw multiple sheets per page. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to draw multiple sheets per page if the final page size is greater than the sheet size,
		///       <strong>false</strong> to always draw one sheet per page.</value>
		/// <remarks>
		///   <para>Depending on the current rasterization options set with <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />, the resulting
		///       physical render size of the page can hold more than one sheet. If the value of <see cref="P:Leadtools.Codecs.CodecsXlsLoadOptions.MultiPageSheet" /> is set to
		///       <strong>true</strong>, then as many sheets as possible will be rendered on the same page if the size permits. Otherwise,
		///       exactly one sheet per page will be used.</para>
		///   <para>Notice that if the sheet size is larger than the page size specified by the user, the sheet will be cropped
		///       regardless of the setting of this property.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXlsLoadOptions" />.</example>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0001BCA8 File Offset: 0x0001B0A8
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x0001BCDC File Offset: 0x0001B0DC
		public unsafe bool MultiPageSheet
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1528L) & 1) == 1) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1528L));
				if (value)
				{
					num |= 1U;
				}
				else
				{
					num &= 4294967294U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1528L) = (int)num;
			}
		}

		// Token: 0x0400088E RID: 2190
		private CodecsOptions _owner;
	}
}
