using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving PCD images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsPcdOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.pcd")
	///
	///    ' get the current PCD load resolution
	///    Dim sz As LeadSize = codecs.Options.Pcd.Load.Resolution
	///    Console.WriteLine("Before set: {0}", sz)
	///
	///    ' change it to 100 by 100 pixels
	///    codecs.Options.Pcd.Load.Resolution = New LeadSize(96, 64)
	///    sz = codecs.Options.Pcd.Load.Resolution
	///    Console.WriteLine("After set: {0}", sz)
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "pcd.bmp"), RasterImageFormat.Bmp, srcImage.BitsPerPixel)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsPcdOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.pcd");
	///
	///    // get the current PCD load resolution
	///    LeadSize sz = codecs.Options.Pcd.Load.Resolution;
	///    Console.WriteLine("Before set: {0}", sz);
	///
	///    // change it to 100 by 100 pixels
	///    codecs.Options.Pcd.Load.Resolution = new LeadSize(96, 64);
	///    sz = codecs.Options.Pcd.Load.Resolution;
	///    Console.WriteLine("After set: {0}", sz);
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "pcd.bmp"), RasterImageFormat.Bmp, srcImage.BitsPerPixel);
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
	// Token: 0x0200025A RID: 602
	public class CodecsPcdOptions
	{
		// Token: 0x06000906 RID: 2310 RVA: 0x00022214 File Offset: 0x00021614
		internal CodecsPcdOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsPcdLoadOptions(owner);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPcdOptions()
		{
		}

		/// <summary>Gets the options for loading PCD images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The PCD load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPcdOptions" />.</example>
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x00019CF4 File Offset: 0x000190F4
		public CodecsPcdLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000867 RID: 2151
		private CodecsOptions _owner;

		// Token: 0x04000868 RID: 2152
		private CodecsPcdLoadOptions _load;
	}
}
