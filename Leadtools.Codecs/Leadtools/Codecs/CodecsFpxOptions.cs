using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving FPX images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsFpxOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.fpx")
	///
	///    codecs.Options.Fpx.Load.Resolution = New LeadSize(200, 200)
	///    ' Load the image
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "fpx.bmp"), RasterImageFormat.Bmp, 8)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsFpxOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.fpx");
	///
	///    codecs.Options.Fpx.Load.Resolution = new LeadSize(200, 200);
	///    // Load the image
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "fpx.bmp"), RasterImageFormat.Bmp, 8);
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
	// Token: 0x02000249 RID: 585
	public class CodecsFpxOptions
	{
		// Token: 0x060007FB RID: 2043 RVA: 0x0001F220 File Offset: 0x0001E620
		internal CodecsFpxOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsFpxLoadOptions(owner);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsFpxOptions()
		{
		}

		/// <summary>Gets the options for loading FPX images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       The options for loading FPX images.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsFpxOptions" />.</example>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00017860 File Offset: 0x00016C60
		public CodecsFpxLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x0400084D RID: 2125
		private CodecsOptions _owner;

		// Token: 0x0400084E RID: 2126
		private CodecsFpxLoadOptions _load;
	}
}
