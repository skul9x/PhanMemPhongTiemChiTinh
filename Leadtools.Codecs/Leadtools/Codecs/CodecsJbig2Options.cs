using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving JBIG2 images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsJbig2OptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.fpx")
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Save as JBIG2 with Template #3
	///    codecs.Options.Jbig2.Save.RemoveMarker = True
	///    codecs.Options.Jbig2.Save.RemoveHeaderSegment = True
	///    codecs.Options.Jbig2.Save.RemoveEopSegment = True
	///    codecs.Options.Jbig2.Save.RemoveEofSegment = True
	///    codecs.Options.Jbig2.Save.ImageTypicalPredictionOn = True
	///    codecs.Options.Jbig2.Save.ImageTemplateType = 3
	///
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "jbig2.jb2"), RasterImageFormat.Jbig2, 1)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsJbig2OptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.fpx");
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // Save as JBIG2 with Template #3
	///    codecs.Options.Jbig2.Save.RemoveMarker = true;
	///    codecs.Options.Jbig2.Save.RemoveHeaderSegment = true;
	///    codecs.Options.Jbig2.Save.RemoveEopSegment = true;
	///    codecs.Options.Jbig2.Save.RemoveEofSegment = true;
	///    codecs.Options.Jbig2.Save.ImageTypicalPredictionOn = true;
	///    codecs.Options.Jbig2.Save.ImageTemplateType = 3;
	///
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "jbig2.jb2"), RasterImageFormat.Jbig2, 1);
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
	///   <code lang="SilverlightCSharp">      public void CodecsJbig2OptionsExample(Stream inStream, Stream outStreamJbig2)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    RasterImage srcImage = codecs.Load(inStream);
	///
	///    // Save as JBIG2 with Template #3
	///    codecs.Options.Jbig2.Save.RemoveMarker = true;
	///    codecs.Options.Jbig2.Save.RemoveHeaderSegment = true;
	///    codecs.Options.Jbig2.Save.RemoveEopSegment = true;
	///    codecs.Options.Jbig2.Save.RemoveEofSegment = true;
	///    codecs.Options.Jbig2.Save.ImageTypicalPredictionOn = true;
	///    codecs.Options.Jbig2.Save.ImageTemplateType = 3;
	///
	///    codecs.Save(srcImage, outStreamJbig2, RasterImageFormat.Jbig2, 1);
	///
	///    // Clean up
	///    srcImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CodecsJbig2OptionsExample(ByVal inStream As Stream, ByVal outStreamJbig2 As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    Dim srcImage As RasterImage = codecs.Load(inStream)
	///
	///    ' Save as JBIG2 with Template #3
	///    codecs.Options.Jbig2.Save.RemoveMarker = True
	///    codecs.Options.Jbig2.Save.RemoveHeaderSegment = True
	///    codecs.Options.Jbig2.Save.RemoveEopSegment = True
	///    codecs.Options.Jbig2.Save.RemoveEofSegment = True
	///    codecs.Options.Jbig2.Save.ImageTypicalPredictionOn = True
	///    codecs.Options.Jbig2.Save.ImageTemplateType = 3
	///
	///    codecs.Save(srcImage, outStreamJbig2, RasterImageFormat.Jbig2, 1)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000251 RID: 593
	public class CodecsJbig2Options
	{
		// Token: 0x0600087B RID: 2171 RVA: 0x00020280 File Offset: 0x0001F680
		internal CodecsJbig2Options(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsJbig2LoadOptions(owner);
			this._save = new CodecsJbig2SaveOptions(this._owner);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJbig2Options()
		{
		}

		/// <summary>Gets the options for loading JBIG2 images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsJbig2LoadOptions" /> class that contains the options to be used when loading JBIG2 images.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00018B30 File Offset: 0x00017F30
		public CodecsJbig2LoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Gets the options for saving JBIG2 images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsJbig2SaveOptions" /> class that contains the options to be used when saving JBIG2 images.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x00018B44 File Offset: 0x00017F44
		public CodecsJbig2SaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		// Token: 0x04000859 RID: 2137
		private CodecsOptions _owner;

		// Token: 0x0400085A RID: 2138
		private CodecsJbig2LoadOptions _load;

		// Token: 0x0400085B RID: 2139
		private CodecsJbig2SaveOptions _save;
	}
}
