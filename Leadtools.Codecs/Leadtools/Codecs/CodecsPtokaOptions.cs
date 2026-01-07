using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving PTOKA images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsPtokaOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.ptk")
	///
	///    ' Setting new options.
	///    codecs.Options.Ptoka.Load.Resolution = 500
	///
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Clean up
	///    image.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsPtokaOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.ptk");
	///
	///    // Setting new options.
	///    codecs.Options.Ptoka.Load.Resolution = 500;
	///
	///    RasterImage image = codecs.Load(srcFileName);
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
	// Token: 0x02000263 RID: 611
	public class CodecsPtokaOptions
	{
		// Token: 0x06000973 RID: 2419 RVA: 0x00023C04 File Offset: 0x00023004
		internal CodecsPtokaOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsPtokaLoadOptions(owner);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPtokaOptions()
		{
		}

		/// <summary>Gets the options for loading PTOKA images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The PTOKA load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPtokaOptions" />.</example>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x0001AD64 File Offset: 0x0001A164
		public CodecsPtokaLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000876 RID: 2166
		private CodecsOptions _owner;

		// Token: 0x04000877 RID: 2167
		private CodecsPtokaLoadOptions _load;
	}
}
