using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving JBIG images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing JBIG Features</seealso>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsJbigOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Ex: If the file contains the image 
	///    ' at the following dimensions: 800X600, 
	///    ' 400X 300 and 200X150 and the user requests 
	///    ' an image with width equal to 180 for example, 
	///    ' then LEADTOOLS will automatically know that the 
	///    ' proper width is 200 and load the image at the (200X150) resolution.         
	///    codecs.Options.Jbig.Load.Resolution = New LeadSize(180, 0)
	///    Dim sizes As LeadSize() = New LeadSize(2) {}
	///    sizes(0) = New LeadSize(800, 600)
	///    sizes(1) = New LeadSize(400, 300)
	///    sizes(2) = New LeadSize(200, 150)
	///    codecs.Options.Save.SetResolutions(sizes)
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "Image1_test.jbg"), RasterImageFormat.Jbig, 8)
	///    srcImage = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "Image1_test.jbg"))
	///
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "jbg.bmp"), RasterImageFormat.Bmp, 1)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsJbigOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // Ex: If the file contains the image 
	///    // at the following dimensions: 800X600, 
	///    // 400X 300 and 200X150 and the user requests 
	///    // an image with width equal to 180 for example, 
	///    // then LEADTOOLS will automatically know that the 
	///    // proper width is 200 and load the image at the (200X150) resolution.         
	///    codecs.Options.Jbig.Load.Resolution = new LeadSize(180, 0);
	///    LeadSize[] sizes = new LeadSize[3];
	///    sizes[0] = new LeadSize(800,600);
	///    sizes[1] = new LeadSize(400, 300);
	///    sizes[2] = new LeadSize(200, 150);
	///    codecs.Options.Save.SetResolutions(sizes);
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "Image1_test.jbg"), RasterImageFormat.Jbig, 8);
	///    srcImage = codecs.Load(Path.Combine(LEAD_VARS.ImagesDir, "Image1_test.jbg"));
	///
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir,"jbg.bmp"), RasterImageFormat.Bmp, 1);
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
	///   <code lang="SilverlightCSharp">      public void CodecsJbigOptionsExample(Stream inStream, Stream outStreamJbig, Stream outStreamBmp)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    RasterImage srcImage = codecs.Load(inStream);
	///
	///    // Ex: If the file contains the image 
	///    // at the following dimensions: 800X600, 
	///    // 400X 300 and 200X150 and the user requests 
	///    // an image with width equal to 180 for example, 
	///    // then LEADTOOLS will automatically know that the 
	///    // proper width is 200 and load the image at the (200X150) resolution.         
	///    codecs.Options.Jbig.Load.Resolution = new LeadSize(180, 0);
	///    LeadSize[] sizes = new LeadSize[3];
	///    sizes[0] = new LeadSize(800, 600);
	///    sizes[1] = new LeadSize(400, 300);
	///    sizes[2] = new LeadSize(200, 150);
	///    codecs.Options.Save.SetResolutions(sizes);
	///    codecs.Save(srcImage, outStreamJbig, RasterImageFormat.Jbig, 8);
	///
	///    srcImage = codecs.Load(outStreamJbig);
	///    codecs.Save(srcImage, outStreamBmp, RasterImageFormat.Bmp, 1);
	///
	///    // Clean up
	///    srcImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CodecsJbigOptionsExample(ByVal inStream As Stream, ByVal outStreamJbig As Stream, ByVal outStreamBmp As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    Dim srcImage As RasterImage = codecs.Load(inStream)
	///
	///    ' Ex: If the file contains the image 
	///    ' at the following dimensions: 800X600, 
	///    ' 400X 300 and 200X150 and the user requests 
	///    ' an image with width equal to 180 for example, 
	///    ' then LEADTOOLS will automatically know that the 
	///    ' proper width is 200 and load the image at the (200X150) resolution.         
	///    codecs.Options.Jbig.Load.Resolution = New LeadSize(180, 0)
	///    Dim sizes As LeadSize() = New LeadSize(2){}
	///    sizes(0) = New LeadSize(800, 600)
	///    sizes(1) = New LeadSize(400, 300)
	///    sizes(2) = New LeadSize(200, 150)
	///    codecs.Options.Save.SetResolutions(sizes)
	///    codecs.Save(srcImage, outStreamJbig, RasterImageFormat.Jbig, 8)
	///
	///    srcImage = codecs.Load(outStreamJbig)
	///    codecs.Save(srcImage, outStreamBmp, RasterImageFormat.Bmp, 1)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x0200024E RID: 590
	public class CodecsJbigOptions
	{
		// Token: 0x06000824 RID: 2084 RVA: 0x00020334 File Offset: 0x0001F734
		internal CodecsJbigOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsJbigLoadOptions(owner);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJbigOptions()
		{
		}

		/// <summary>Gets the options for loading JBIG images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The JBIG load options.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing JBIG Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbigOptions" />.</example>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00017C64 File Offset: 0x00017064
		public CodecsJbigLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000855 RID: 2133
		private CodecsOptions _owner;

		// Token: 0x04000856 RID: 2134
		private CodecsJbigLoadOptions _load;
	}
}
