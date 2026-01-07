using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving PNG images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsPngOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' save with maximum quality
	///    codecs.Options.Png.Save.QualityFactor = 1
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "quality.png"), RasterImageFormat.Png, image.BitsPerPixel)
	///
	///    ' save with maximum compression
	///    codecs.Options.Png.Save.QualityFactor = 9
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "compression.png"), RasterImageFormat.Png, image.BitsPerPixel)
	///
	///    ' Clean up
	///    image.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsPngOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // save with maximum quality
	///    codecs.Options.Png.Save.QualityFactor = 1;
	///    codecs.Save(image,  Path.Combine(LEAD_VARS.ImagesDir, "quality.png"), RasterImageFormat.Png, image.BitsPerPixel);
	///
	///    // save with maximum compression
	///    codecs.Options.Png.Save.QualityFactor = 9;
	///    codecs.Save(image,  Path.Combine(LEAD_VARS.ImagesDir, "compression.png"), RasterImageFormat.Png, image.BitsPerPixel);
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
	///   <code lang="SilverlightCSharp">      public void CodecsPngOptionsExample(Stream inStream, Stream outStreamPng1, Stream outStreamPng2)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    RasterImage image = codecs.Load(inStream);
	///
	///    // save with maximum quality
	///    codecs.Options.Png.Save.QualityFactor = 1;
	///    codecs.Save(image, outStreamPng1, RasterImageFormat.Png, image.BitsPerPixel);
	///
	///    // save with maximum compression
	///    codecs.Options.Png.Save.QualityFactor = 9;
	///    codecs.Save(image, outStreamPng2, RasterImageFormat.Png, image.BitsPerPixel);
	///
	///    // Clean up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CodecsPngOptionsExample(ByVal inStream As Stream, ByVal outStreamPng1 As Stream, ByVal outStreamPng2 As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    Dim image As RasterImage = codecs.Load(inStream)
	///
	///    ' save with maximum quality
	///    codecs.Options.Png.Save.QualityFactor = 1
	///    codecs.Save(image, outStreamPng1, RasterImageFormat.Png, image.BitsPerPixel)
	///
	///    ' save with maximum compression
	///    codecs.Options.Png.Save.QualityFactor = 9
	///    codecs.Save(image, outStreamPng2, RasterImageFormat.Png, image.BitsPerPixel)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000261 RID: 609
	public class CodecsPngOptions
	{
		// Token: 0x06000969 RID: 2409 RVA: 0x0002399C File Offset: 0x00022D9C
		internal CodecsPngOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsPngLoadOptions(owner);
			this._save = new CodecsPngSaveOptions(this._owner);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPngOptions()
		{
		}

		/// <summary>Gets the options for loading PNG images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The PNG load options.</value>
		/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPngOptions" />.</example>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0001ACE4 File Offset: 0x0001A0E4
		public CodecsPngLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Gets the options for saving PNG images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The PNG save options.</value>
		/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPngOptions" />.</example>
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0001ACF8 File Offset: 0x0001A0F8
		public CodecsPngSaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		// Token: 0x04000872 RID: 2162
		private CodecsOptions _owner;

		// Token: 0x04000873 RID: 2163
		private CodecsPngLoadOptions _load;

		// Token: 0x04000874 RID: 2164
		private CodecsPngSaveOptions _save;
	}
}
