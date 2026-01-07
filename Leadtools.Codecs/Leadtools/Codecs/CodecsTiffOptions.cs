using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving TIFF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsTiffOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "OCR1.TIF")
	///
	///    ' Get all Information about the Tiff file that you want to load.
	///    Dim imageInfo As CodecsImageInfo = codecs.GetInformation(srcFileName, True)
	///
	///    If imageInfo.Tiff.IsImageFileDirectoryOffsetValid Then
	///       codecs.Options.Tiff.Load.ImageFileDirectoryOffset = imageInfo.Tiff.ImageFileDirectoryOffset
	///       codecs.Options.Tiff.Save.ImageFileDirectoryOffset = imageInfo.Tiff.ImageFileDirectoryOffset
	///    End If
	///
	///    codecs.Options.Tiff.Load.UseImageFileDirectoryOffset = imageInfo.Tiff.IsImageFileDirectoryOffsetValid
	///    codecs.Options.Tiff.Save.UseImageFileDirectoryOffset = imageInfo.Tiff.IsImageFileDirectoryOffsetValid
	///
	///    codecs.Options.Tiff.Load.IgnorePhotometricInterpretation = True
	///
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    codecs.Options.Tiff.Save.NoPalette = imageInfo.Tiff.HasNoPalette
	///    codecs.Options.Tiff.Save.PreservePalette = imageInfo.Tiff.HasNoPalette
	///
	///    'Set the tiffSave options
	///    codecs.Options.Tiff.Save.NoPageNumber = False
	///    codecs.Options.Tiff.Save.NoSubFileType = False
	///    codecs.Options.Tiff.Save.UsePhotometricInterpretation = True
	///    codecs.Options.Tiff.Save.PhotometricInterpretation = CodecsTiffPhotometricInterpretation.YcbCr
	///    codecs.Options.Tiff.Save.UseTileSize = True
	///    codecs.Options.Tiff.Save.TileHeight = 200
	///    codecs.Options.Tiff.Save.TileWidth = 200
	///
	///    'saving the image
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "testtiff1.TIF"), RasterImageFormat.Tif, image.BitsPerPixel, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite)
	///
	///    'change some tiffsave options.
	///    codecs.Options.Tiff.Save.NoPageNumber = True
	///    codecs.Options.Tiff.Save.NoSubFileType = True
	///    codecs.Options.Tiff.Save.UsePhotometricInterpretation = False
	///    codecs.Options.Tiff.Save.UseTileSize = False
	///    codecs.Options.Tiff.Save.NoPalette = False
	///    codecs.Options.Tiff.Save.PreservePalette = True
	///    codecs.Options.Tiff.Save.PhotometricInterpretation = CodecsTiffPhotometricInterpretation.Palette
	///
	///    'save the image with different name.
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "testtiff2.TIF"), RasterImageFormat.CcittGroup4, image.BitsPerPixel, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite)
	///
	///    ' Clean up
	///    image.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsTiffOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "OCR1.TIF");
	///
	///    // Get all Information about the Tiff file that you want to load.
	///    CodecsImageInfo imageInfo = codecs.GetInformation(srcFileName, true);
	///
	///    if (imageInfo.Tiff.IsImageFileDirectoryOffsetValid)
	///    {
	///       codecs.Options.Tiff.Load.ImageFileDirectoryOffset = imageInfo.Tiff.ImageFileDirectoryOffset;
	///       codecs.Options.Tiff.Save.ImageFileDirectoryOffset = imageInfo.Tiff.ImageFileDirectoryOffset;
	///    }
	///
	///    codecs.Options.Tiff.Load.UseImageFileDirectoryOffset = imageInfo.Tiff.IsImageFileDirectoryOffsetValid;
	///    codecs.Options.Tiff.Save.UseImageFileDirectoryOffset = imageInfo.Tiff.IsImageFileDirectoryOffsetValid;
	///
	///    codecs.Options.Tiff.Load.IgnorePhotometricInterpretation = true;
	///
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    codecs.Options.Tiff.Save.NoPalette = imageInfo.Tiff.HasNoPalette;
	///    codecs.Options.Tiff.Save.PreservePalette = imageInfo.Tiff.HasNoPalette;
	///
	///    //Set the tiffSave options
	///    codecs.Options.Tiff.Save.NoPageNumber = false;
	///    codecs.Options.Tiff.Save.NoSubFileType = false;
	///    codecs.Options.Tiff.Save.UsePhotometricInterpretation = true;
	///    codecs.Options.Tiff.Save.PhotometricInterpretation = CodecsTiffPhotometricInterpretation.YcbCr;
	///    codecs.Options.Tiff.Save.UseTileSize = true;
	///    codecs.Options.Tiff.Save.TileHeight = 200;
	///    codecs.Options.Tiff.Save.TileWidth = 200;
	///
	///    //saving the image
	///    codecs.Save(image,  Path.Combine(LEAD_VARS.ImagesDir, "testtiff1.TIF"), RasterImageFormat.Tif, image.BitsPerPixel, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite);
	///
	///    //change some tiffsave options.
	///    codecs.Options.Tiff.Save.NoPageNumber = true;
	///    codecs.Options.Tiff.Save.NoSubFileType = true;
	///    codecs.Options.Tiff.Save.UsePhotometricInterpretation = false;
	///    codecs.Options.Tiff.Save.UseTileSize = false;
	///    codecs.Options.Tiff.Save.NoPalette = false;
	///    codecs.Options.Tiff.Save.PreservePalette = true;
	///    codecs.Options.Tiff.Save.PhotometricInterpretation = CodecsTiffPhotometricInterpretation.Palette;
	///
	///    //save the image with different name.
	///    codecs.Save(image, Path.Combine(LEAD_VARS.ImagesDir, "testtiff2.TIF"), RasterImageFormat.CcittGroup4, image.BitsPerPixel, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite);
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
	///   <code lang="SilverlightCSharp">      public void CodecsTiffOptionsExample(Stream inStreamTif, Stream outStreamTif, Stream outStreamCcittG4)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Get all Information about the Tiff file that you want to load.
	///    CodecsImageInfo imageInfo = codecs.GetInformation(inStreamTif, true);
	///
	///    if (imageInfo.Tiff.IsImageFileDirectoryOffsetValid)
	///    {
	///       codecs.Options.Tiff.Load.ImageFileDirectoryOffset = imageInfo.Tiff.ImageFileDirectoryOffset;
	///       codecs.Options.Tiff.Save.ImageFileDirectoryOffset = imageInfo.Tiff.ImageFileDirectoryOffset;
	///    }
	///
	///    codecs.Options.Tiff.Load.UseImageFileDirectoryOffset = imageInfo.Tiff.IsImageFileDirectoryOffsetValid;
	///    codecs.Options.Tiff.Save.UseImageFileDirectoryOffset = imageInfo.Tiff.IsImageFileDirectoryOffsetValid;
	///
	///    codecs.Options.Tiff.Load.IgnorePhotometricInterpretation = true;
	///
	///    RasterImage image = codecs.Load(inStreamTif);
	///
	///    codecs.Options.Tiff.Save.NoPalette = imageInfo.Tiff.HasNoPalette;
	///    codecs.Options.Tiff.Save.PreservePalette = imageInfo.Tiff.HasNoPalette;
	///
	///    //Set the tiffSave options
	///    codecs.Options.Tiff.Save.NoPageNumber = false;
	///    codecs.Options.Tiff.Save.NoSubFileType = false;
	///    codecs.Options.Tiff.Save.UsePhotometricInterpretation = true;
	///    codecs.Options.Tiff.Save.PhotometricInterpretation = CodecsTiffPhotometricInterpretation.YcbCr;
	///    codecs.Options.Tiff.Save.UseTileSize = true;
	///    codecs.Options.Tiff.Save.TileHeight = 200;
	///    codecs.Options.Tiff.Save.TileWidth = 200;
	///
	///    //saving the image
	///    codecs.Save(image, outStreamTif, RasterImageFormat.Tif, image.BitsPerPixel, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite);
	///
	///    //change some tiffsave options.
	///    codecs.Options.Tiff.Save.NoPageNumber = true;
	///    codecs.Options.Tiff.Save.NoSubFileType = true;
	///    codecs.Options.Tiff.Save.UsePhotometricInterpretation = false;
	///    codecs.Options.Tiff.Save.UseTileSize = false;
	///    codecs.Options.Tiff.Save.NoPalette = false;
	///    codecs.Options.Tiff.Save.PreservePalette = true;
	///    codecs.Options.Tiff.Save.PhotometricInterpretation = CodecsTiffPhotometricInterpretation.Palette;
	///
	///    //save the image with different name.
	///    codecs.Save(image, outStreamCcittG4, RasterImageFormat.CcittGroup4, image.BitsPerPixel, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite);
	///
	///    // Clean up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CodecsTiffOptionsExample(ByVal inStreamTif As Stream, ByVal outStreamTif As Stream, ByVal outStreamCcittG4 As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Get all Information about the Tiff file that you want to load.
	///    Dim imageInfo As CodecsImageInfo = codecs.GetInformation(inStreamTif, True)
	///
	///    If imageInfo.Tiff.IsImageFileDirectoryOffsetValid Then
	///       codecs.Options.Tiff.Load.ImageFileDirectoryOffset = imageInfo.Tiff.ImageFileDirectoryOffset
	///       codecs.Options.Tiff.Save.ImageFileDirectoryOffset = imageInfo.Tiff.ImageFileDirectoryOffset
	///    End If
	///
	///    codecs.Options.Tiff.Load.UseImageFileDirectoryOffset = imageInfo.Tiff.IsImageFileDirectoryOffsetValid
	///    codecs.Options.Tiff.Save.UseImageFileDirectoryOffset = imageInfo.Tiff.IsImageFileDirectoryOffsetValid
	///
	///    codecs.Options.Tiff.Load.IgnorePhotometricInterpretation = True
	///
	///    Dim image As RasterImage = codecs.Load(inStreamTif)
	///
	///    codecs.Options.Tiff.Save.NoPalette = imageInfo.Tiff.HasNoPalette
	///    codecs.Options.Tiff.Save.PreservePalette = imageInfo.Tiff.HasNoPalette
	///
	///    'Set the tiffSave options
	///    codecs.Options.Tiff.Save.NoPageNumber = False
	///    codecs.Options.Tiff.Save.NoSubFileType = False
	///    codecs.Options.Tiff.Save.UsePhotometricInterpretation = True
	///    codecs.Options.Tiff.Save.PhotometricInterpretation = CodecsTiffPhotometricInterpretation.YcbCr
	///    codecs.Options.Tiff.Save.UseTileSize = True
	///    codecs.Options.Tiff.Save.TileHeight = 200
	///    codecs.Options.Tiff.Save.TileWidth = 200
	///
	///    'saving the image
	///    codecs.Save(image, outStreamTif, RasterImageFormat.Tif, image.BitsPerPixel, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite)
	///
	///    'change some tiffsave options.
	///    codecs.Options.Tiff.Save.NoPageNumber = True
	///    codecs.Options.Tiff.Save.NoSubFileType = True
	///    codecs.Options.Tiff.Save.UsePhotometricInterpretation = False
	///    codecs.Options.Tiff.Save.UseTileSize = False
	///    codecs.Options.Tiff.Save.NoPalette = False
	///    codecs.Options.Tiff.Save.PreservePalette = True
	///    codecs.Options.Tiff.Save.PhotometricInterpretation = CodecsTiffPhotometricInterpretation.Palette
	///
	///    'save the image with different name.
	///    codecs.Save(image, outStreamCcittG4, RasterImageFormat.CcittGroup4, image.BitsPerPixel, 1, image.PageCount, 1, CodecsSavePageMode.Overwrite)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x0200026A RID: 618
	public class CodecsTiffOptions
	{
		// Token: 0x060009BB RID: 2491 RVA: 0x00025218 File Offset: 0x00024618
		internal CodecsTiffOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsTiffLoadOptions(owner);
			this._save = new CodecsTiffSaveOptions(this._owner);
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsTiffOptions()
		{
		}

		/// <summary>Gets the options for loading TIFF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The TIFF load options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x0001B6A0 File Offset: 0x0001AAA0
		public CodecsTiffLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Gets the options for saving TIFF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The TIFF save options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTiffOptions" />.</example>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0001B6B4 File Offset: 0x0001AAB4
		public CodecsTiffSaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		// Token: 0x04000880 RID: 2176
		private CodecsOptions _owner;

		// Token: 0x04000881 RID: 2177
		private CodecsTiffLoadOptions _load;

		// Token: 0x04000882 RID: 2178
		private CodecsTiffSaveOptions _save;
	}
}
