using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving ECW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsEcwOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "OCR1.TIF")
	///    ' Load the image
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' save with maximum quality
	///    codecs.Options.Ecw.Save.QualityFactor = 1
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "quality.ecw"), RasterImageFormat.Ecw, srcImage.BitsPerPixel)
	///
	///    ' save with maximum compression
	///    codecs.Options.Ecw.Save.QualityFactor = 100
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "compression.ecw"), RasterImageFormat.Ecw, srcImage.BitsPerPixel)
	///
	///    ' load a small resolution
	///    codecs.Options.Ecw.Load.Resolution = New LeadSize(200, 200)
	///    Dim smallImage As RasterImage = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "quality.ecw"))
	///
	///    ' Clean up
	///    smallImage.Dispose()
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsEcwOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "OCR1.TIF");
	///    // Load the image
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // save with maximum quality
	///    codecs.Options.Ecw.Save.QualityFactor = 1;
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "quality.ecw"), RasterImageFormat.Ecw, srcImage.BitsPerPixel);
	///
	///    // save with maximum compression
	///    codecs.Options.Ecw.Save.QualityFactor = 100;
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "compression.ecw"), RasterImageFormat.Ecw, srcImage.BitsPerPixel);
	///
	///    // load a small resolution
	///    codecs.Options.Ecw.Load.Resolution = new LeadSize(200, 200);
	///    RasterImage smallImage = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "quality.ecw"));
	///
	///    // Clean up
	///    srcImage.Dispose();
	///    smallImage.Dispose();
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x02000245 RID: 581
	public class CodecsEcwOptions
	{
		// Token: 0x060007EA RID: 2026 RVA: 0x0001F0D4 File Offset: 0x0001E4D4
		internal CodecsEcwOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._save = new CodecsEcwSaveOptions(owner);
			this._load = new CodecsEcwLoadOptions(this._owner);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsEcwOptions()
		{
		}

		/// <summary>Gets the options for saving ECW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The ECW save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEcwOptions" />.</example>
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x00017774 File Offset: 0x00016B74
		public CodecsEcwSaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		/// <summary>Gets the options for loading ECW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The ECW load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEcwOptions" />.</example>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00017788 File Offset: 0x00016B88
		public CodecsEcwLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000846 RID: 2118
		private CodecsOptions _owner;

		// Token: 0x04000847 RID: 2119
		private CodecsEcwSaveOptions _save;

		// Token: 0x04000848 RID: 2120
		private CodecsEcwLoadOptions _load;
	}
}
