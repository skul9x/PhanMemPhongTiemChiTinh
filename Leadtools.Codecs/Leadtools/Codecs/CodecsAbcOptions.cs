using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving images using LEAD Advanced Bitonal Compression (ABC). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsAbcOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "OCR1.TIF")
	///    ' Load the image
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' save with maximum quality
	///    codecs.Options.Abc.Save.QualityFactor = CodecsAbcQualityFactor.Lossless
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "quality.abc"), RasterImageFormat.Abc, srcImage.BitsPerPixel)
	///
	///    ' save with maximum compression
	///    codecs.Options.Abc.Save.QualityFactor = CodecsAbcQualityFactor.Modified2
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "compression.abc"), RasterImageFormat.Abc, srcImage.BitsPerPixel)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsAbcOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "OCR1.TIF");
	///    // Load the image
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // save with maximum quality
	///    codecs.Options.Abc.Save.QualityFactor = CodecsAbcQualityFactor.Lossless;
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "quality.abc"), RasterImageFormat.Abc, srcImage.BitsPerPixel);
	///
	///    // save with maximum compression
	///    codecs.Options.Abc.Save.QualityFactor = CodecsAbcQualityFactor.Modified2;
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "compression.abc"), RasterImageFormat.Abc, srcImage.BitsPerPixel);
	///
	///    // Clean up
	///    srcImage.Dispose();
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x0200023E RID: 574
	public class CodecsAbcOptions
	{
		// Token: 0x060007D1 RID: 2001 RVA: 0x00017584 File Offset: 0x00016984
		internal CodecsAbcOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsAbcLoadOptions(owner);
			this._save = new CodecsAbcSaveOptions(this._owner);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsAbcOptions()
		{
		}

		/// <summary>Gets the options for loading images using LEAD Advanced Bitonal Compression (ABC). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The LEAD Advanced Bitonal Compression load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAbcOptions" />.</example>
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00017414 File Offset: 0x00016814
		public CodecsAbcLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Gets the options for saving images using LEAD Advanced Bitonal Compression (ABC). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The LEAD Advanced Bitonal Compression save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAbcOptions" />.</example>
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x00017428 File Offset: 0x00016828
		public CodecsAbcSaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		// Token: 0x0400082D RID: 2093
		private CodecsOptions _owner;

		// Token: 0x0400082E RID: 2094
		private CodecsAbcLoadOptions _load;

		// Token: 0x0400082F RID: 2095
		private CodecsAbcSaveOptions _save;
	}
}
