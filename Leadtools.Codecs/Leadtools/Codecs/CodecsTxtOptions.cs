using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading TEXT files as raster images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsTxtOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.txt")
	///
	///    ' Setting new options.
	///    codecs.Options.RasterizeDocument.Load.LeftMargin = 1.0
	///    codecs.Options.RasterizeDocument.Load.TopMargin = 1.25
	///    codecs.Options.RasterizeDocument.Load.PageWidth = 8.5
	///    codecs.Options.RasterizeDocument.Load.PageHeight = 11.0
	///    codecs.Options.RasterizeDocument.Load.BottomMargin = 1.0
	///    codecs.Options.RasterizeDocument.Load.RightMargin = 1.25
	///    codecs.Options.Txt.Load.FontColor = New RasterColor(255, 0, 0)
	///    codecs.Options.Txt.Load.FontSize = 12
	///    codecs.Options.Txt.Load.Bold = True
	///    codecs.Options.Txt.Load.Enabled = True
	///
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "txt.bmp"), RasterImageFormat.Bmp, image.BitsPerPixel)
	///
	///    ' Clean up
	///    image.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsTxtOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.txt");
	///
	///    // Setting new options.
	///    codecs.Options.RasterizeDocument.Load.LeftMargin = 1.00;
	///    codecs.Options.RasterizeDocument.Load.TopMargin = 1.25;
	///    codecs.Options.RasterizeDocument.Load.PageWidth = 8.50;
	///    codecs.Options.RasterizeDocument.Load.PageHeight = 11.00;
	///    codecs.Options.RasterizeDocument.Load.BottomMargin = 1.00;
	///    codecs.Options.RasterizeDocument.Load.RightMargin = 1.25;
	///
	///    codecs.Options.Txt.Load.FontColor = new RasterColor(255, 0, 0);
	///    codecs.Options.Txt.Load.FontSize = 12;
	///    codecs.Options.Txt.Load.Bold = true;
	///    codecs.Options.Txt.Load.Enabled = true;
	///
	///    RasterImage image = codecs.Load(srcFileName);
	///    codecs.Save(image,  Path.Combine(LEAD_VARS.ImagesDir, "txt.bmp"), RasterImageFormat.Bmp, image.BitsPerPixel);
	///
	///    // Clean up
	///    image.Dispose();
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x0200026E RID: 622
	public class CodecsTxtOptions
	{
		// Token: 0x060009E6 RID: 2534 RVA: 0x00025878 File Offset: 0x00024C78
		internal CodecsTxtOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsTxtLoadOptions(owner);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsTxtOptions()
		{
		}

		/// <summary>Gets the options for loading TEXT files as raster images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The TEXT load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x0001BC04 File Offset: 0x0001B004
		public CodecsTxtLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000887 RID: 2183
		private CodecsOptions _owner;

		// Token: 0x04000888 RID: 2184
		private CodecsTxtLoadOptions _load;
	}
}
