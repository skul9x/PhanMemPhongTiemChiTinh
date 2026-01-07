using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving WMF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsWmfOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///
	///    'Setting new options.
	///    codecs.Options.Wmf.Load.XResolution = 500
	///    codecs.Options.Wmf.Load.YResolution = 500
	///
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "WmfImage.wmf"), RasterImageFormat.Wmf, image.BitsPerPixel)
	///
	///    image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "WmfImage.wmf"))
	///
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "wmf.bmp"), RasterImageFormat.Bmp, image.BitsPerPixel)
	///
	///    ' Clean up
	///    image.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsWmfOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///
	///    //Setting new options.
	///    codecs.Options.Wmf.Load.XResolution = 500;
	///    codecs.Options.Wmf.Load.YResolution = 500;
	///
	///    RasterImage image = codecs.Load(srcFileName);
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "WmfImage.wmf"), RasterImageFormat.Wmf, image.BitsPerPixel);
	///
	///    image = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "WmfImage.wmf"));
	///
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "wmf.bmp"), RasterImageFormat.Bmp, image.BitsPerPixel);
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
	// Token: 0x0200026C RID: 620
	public class CodecsWmfOptions
	{
		// Token: 0x060009C9 RID: 2505 RVA: 0x00025EF0 File Offset: 0x000252F0
		internal CodecsWmfOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsWmfLoadOptions(owner);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsWmfOptions()
		{
		}

		/// <summary>Gets the options for loading WMF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The WMF load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsWmfOptions" />.</example>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0001B788 File Offset: 0x0001AB88
		public CodecsWmfLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000884 RID: 2180
		private CodecsOptions _owner;

		// Token: 0x04000885 RID: 2181
		private CodecsWmfLoadOptions _load;
	}
}
