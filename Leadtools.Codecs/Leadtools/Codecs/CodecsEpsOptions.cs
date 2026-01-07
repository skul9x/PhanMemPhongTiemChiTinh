using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving EPS images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsEpsOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    ' Load the image
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "test.eps"), RasterImageFormat.Eps, 8)
	///    srcImage.Dispose()
	///    codecs.Options.Eps.Load.ForceThumbnail = True
	///    srcImage = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "test.eps"))
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "eps.bmp"), RasterImageFormat.Bmp, 8)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsEpsOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    // Load the image
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "test.eps"), RasterImageFormat.Eps, 8);
	///    srcImage.Dispose();
	///    codecs.Options.Eps.Load.ForceThumbnail = true;
	///    srcImage = codecs.Load( Path.Combine(LEAD_VARS.ImagesDir,"test.eps"));
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "eps.bmp"), RasterImageFormat.Bmp, 8);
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
	// Token: 0x02000247 RID: 583
	public class CodecsEpsOptions
	{
		// Token: 0x060007F4 RID: 2036 RVA: 0x0001F1DC File Offset: 0x0001E5DC
		internal CodecsEpsOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsEpsLoadOptions(owner);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsEpsOptions()
		{
		}

		/// <summary>Gets the options for loading EPS images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The EPS load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEpsOptions" />.</example>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x00017814 File Offset: 0x00016C14
		public CodecsEpsLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x0400084A RID: 2122
		private CodecsOptions _owner;

		// Token: 0x0400084B RID: 2123
		private CodecsEpsLoadOptions _load;
	}
}
