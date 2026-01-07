using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving GIF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
	/// <noremarks />
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsGifOptionsExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "eye.gif")
	///
	///    ' Get all Information about the Gif file that you want to load.
	///    Dim imageInfo As CodecsImageInfo = codecs.GetInformation(srcFileName, True)
	///
	///    ' set the animation loop value. 
	///    If imageInfo.Gif.HasAnimationLoop Then
	///       codecs.Options.Gif.Load.AnimationLoop = imageInfo.Gif.AnimationLoop
	///       If imageInfo.Gif.AnimationLoop &gt; 10 Then
	///          codecs.Options.Gif.Save.AnimationLoop = 10
	///       End If
	///    End If
	///
	///    ' if this image that you want to load uses the Animation loop then use it in the save options.
	///    codecs.Options.Gif.Save.UseAnimationLoop = imageInfo.Gif.HasAnimationLoop
	///
	///    ' if this image that you want to load uses the Animation Background then use it in the save options.
	///    If imageInfo.Gif.HasAnimationBackground Then
	///       codecs.Options.Gif.Save.AnimationBackground = imageInfo.Gif.AnimationBackground
	///    End If
	///
	///    ' if this image that you want to load uses the Animation Palette then use it in the save options.
	///    If imageInfo.Gif.HasAnimationPalette Then
	///       codecs.Options.Gif.Save.SetAnimationPalette(imageInfo.Gif.GetAnimationPalette())
	///    End If
	///
	///    codecs.Options.Gif.Save.UseAnimationPalette = imageInfo.Gif.HasAnimationPalette
	///
	///    ' if this image that you want to load uses the Intrlaced option, then use it otherwise don't use it.
	///    codecs.Options.Gif.Save.Interlaced = imageInfo.Gif.IsInterlaced
	///
	///    codecs.Options.Gif.Save.AnimationWidth = imageInfo.Gif.AnimationWidth
	///    codecs.Options.Gif.Save.AnimationHeight = imageInfo.Gif.AnimationHeight
	///
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "gif1.gif"), RasterImageFormat.Gif, srcImage.BitsPerPixel, 1, srcImage.PageCount, 1, CodecsSavePageMode.Overwrite)
	///
	///    'change some save options and save the image in a new file.
	///    codecs.Options.Gif.Save.UseAnimationLoop = True
	///    codecs.Options.Gif.Save.AnimationLoop = 1
	///    codecs.Options.Gif.Save.AnimationWidth = imageInfo.Gif.AnimationWidth + 100
	///    codecs.Options.Gif.Save.AnimationHeight = imageInfo.Gif.AnimationHeight + 100
	///
	///    'Saving the image after the Gif setting.
	///    codecs.Save(srcImage, Path.Combine(LEAD_VARS.ImagesDir, "gif2.gif"), RasterImageFormat.Gif, srcImage.BitsPerPixel, 1, srcImage.PageCount, 1, CodecsSavePageMode.Overwrite)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsGifOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "eye.gif");
	///
	///    // Get all Information about the Gif file that you want to load.
	///    CodecsImageInfo imageInfo = codecs.GetInformation(srcFileName, true);
	///
	///    // set the animation loop value. 
	///    if (imageInfo.Gif.HasAnimationLoop)
	///    {
	///       codecs.Options.Gif.Load.AnimationLoop = imageInfo.Gif.AnimationLoop;
	///       if (imageInfo.Gif.AnimationLoop &gt; 10)
	///          codecs.Options.Gif.Save.AnimationLoop = 10;
	///    }
	///
	///    // if this image that you want to load uses the Animation loop then use it in the save options.
	///    codecs.Options.Gif.Save.UseAnimationLoop = imageInfo.Gif.HasAnimationLoop;
	///
	///    // if this image that you want to load uses the Animation Background then use it in the save options.
	///    if (imageInfo.Gif.HasAnimationBackground)
	///       codecs.Options.Gif.Save.AnimationBackground = imageInfo.Gif.AnimationBackground;
	///
	///    // if this image that you want to load uses the Animation Palette then use it in the save options.
	///    if (imageInfo.Gif.HasAnimationPalette)
	///       codecs.Options.Gif.Save.SetAnimationPalette(imageInfo.Gif.GetAnimationPalette());
	///
	///    codecs.Options.Gif.Save.UseAnimationPalette = imageInfo.Gif.HasAnimationPalette;
	///
	///    // if this image that you want to load uses the Intrlaced option, then use it otherwise don't use it.
	///    codecs.Options.Gif.Save.Interlaced = imageInfo.Gif.IsInterlaced;
	///
	///    codecs.Options.Gif.Save.AnimationWidth = imageInfo.Gif.AnimationWidth;
	///    codecs.Options.Gif.Save.AnimationHeight = imageInfo.Gif.AnimationHeight;
	///
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "gif1.gif"), RasterImageFormat.Gif, srcImage.BitsPerPixel, 1, srcImage.PageCount, 1, CodecsSavePageMode.Overwrite);
	///
	///    //change some save options and save the image in a new file.
	///    codecs.Options.Gif.Save.UseAnimationLoop = true;
	///    codecs.Options.Gif.Save.AnimationLoop = 1;
	///    codecs.Options.Gif.Save.AnimationWidth = imageInfo.Gif.AnimationWidth + 100;
	///    codecs.Options.Gif.Save.AnimationHeight = imageInfo.Gif.AnimationHeight + 100;
	///
	///    //Saving the image after the Gif setting.
	///    codecs.Save(srcImage,  Path.Combine(LEAD_VARS.ImagesDir, "gif2.gif"), RasterImageFormat.Gif, srcImage.BitsPerPixel, 1, srcImage.PageCount, 1, CodecsSavePageMode.Overwrite);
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
	///   <code lang="SilverlightCSharp">      public void CodecsGifOptionsExample(Stream inStreamGif, Stream outStreamGif1, Stream outStreamGif2)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Get all Information about the Gif file that you want to load.
	///    CodecsImageInfo imageInfo = codecs.GetInformation(inStreamGif, true);
	///
	///    // set the animation loop value. 
	///    if (imageInfo.Gif.HasAnimationLoop)
	///    {
	///       codecs.Options.Gif.Load.AnimationLoop = imageInfo.Gif.AnimationLoop;
	///       if (imageInfo.Gif.AnimationLoop &gt; 10)
	///          codecs.Options.Gif.Save.AnimationLoop = 10;
	///    }
	///
	///    // if this image that you want to load uses the Animation loop then use it in the save options.
	///    codecs.Options.Gif.Save.UseAnimationLoop = imageInfo.Gif.HasAnimationLoop;
	///
	///    // if this image that you want to load uses the Animation Background then use it in the save options.
	///    if (imageInfo.Gif.HasAnimationBackground)
	///       codecs.Options.Gif.Save.AnimationBackground = imageInfo.Gif.AnimationBackground;
	///
	///    // if this image that you want to load uses the Animation Palette then use it in the save options.
	///    if (imageInfo.Gif.HasAnimationPalette)
	///       codecs.Options.Gif.Save.SetAnimationPalette(imageInfo.Gif.GetAnimationPalette());
	///
	///    codecs.Options.Gif.Save.UseAnimationPalette = imageInfo.Gif.HasAnimationPalette;
	///
	///    // if this image that you want to load uses the Intrlaced option, then use it otherwise don't use it.
	///    codecs.Options.Gif.Save.Interlaced = imageInfo.Gif.IsInterlaced;
	///
	///    codecs.Options.Gif.Save.AnimationWidth = imageInfo.Gif.AnimationWidth;
	///    codecs.Options.Gif.Save.AnimationHeight = imageInfo.Gif.AnimationHeight;
	///
	///    RasterImage srcImage = codecs.Load(inStreamGif);
	///
	///    codecs.Save(srcImage, outStreamGif1, RasterImageFormat.Gif, srcImage.BitsPerPixel, 1, srcImage.PageCount, 1, CodecsSavePageMode.Overwrite);
	///
	///    //change some save options and save the image in a new file.
	///    codecs.Options.Gif.Save.UseAnimationLoop = true;
	///    codecs.Options.Gif.Save.AnimationLoop = 1;
	///    codecs.Options.Gif.Save.AnimationWidth = imageInfo.Gif.AnimationWidth + 100;
	///    codecs.Options.Gif.Save.AnimationHeight = imageInfo.Gif.AnimationHeight + 100;
	///
	///    //Saving the image after the Gif setting.
	///    codecs.Save(srcImage, outStreamGif2, RasterImageFormat.Gif, srcImage.BitsPerPixel, 1, srcImage.PageCount, 1, CodecsSavePageMode.Overwrite);
	///
	///    // Clean up
	///    srcImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CodecsGifOptionsExample(ByVal inStreamGif As Stream, ByVal outStreamGif1 As Stream, ByVal outStreamGif2 As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Get all Information about the Gif file that you want to load.
	///    Dim imageInfo As CodecsImageInfo = codecs.GetInformation(inStreamGif, True)
	///
	///    ' set the animation loop value. 
	///    If imageInfo.Gif.HasAnimationLoop Then
	///       codecs.Options.Gif.Load.AnimationLoop = imageInfo.Gif.AnimationLoop
	///       If imageInfo.Gif.AnimationLoop &gt; 10 Then
	///          codecs.Options.Gif.Save.AnimationLoop = 10
	///       End If
	///    End If
	///
	///    ' if this image that you want to load uses the Animation loop then use it in the save options.
	///    codecs.Options.Gif.Save.UseAnimationLoop = imageInfo.Gif.HasAnimationLoop
	///
	///    ' if this image that you want to load uses the Animation Background then use it in the save options.
	///    If imageInfo.Gif.HasAnimationBackground Then
	///       codecs.Options.Gif.Save.AnimationBackground = imageInfo.Gif.AnimationBackground
	///    End If
	///
	///    ' if this image that you want to load uses the Animation Palette then use it in the save options.
	///    If imageInfo.Gif.HasAnimationPalette Then
	///       codecs.Options.Gif.Save.SetAnimationPalette(imageInfo.Gif.GetAnimationPalette())
	///    End If
	///
	///    codecs.Options.Gif.Save.UseAnimationPalette = imageInfo.Gif.HasAnimationPalette
	///
	///    ' if this image that you want to load uses the Intrlaced option, then use it otherwise don't use it.
	///    codecs.Options.Gif.Save.Interlaced = imageInfo.Gif.IsInterlaced
	///
	///    codecs.Options.Gif.Save.AnimationWidth = imageInfo.Gif.AnimationWidth
	///    codecs.Options.Gif.Save.AnimationHeight = imageInfo.Gif.AnimationHeight
	///
	///    Dim srcImage As RasterImage = codecs.Load(inStreamGif)
	///
	///    codecs.Save(srcImage, outStreamGif1, RasterImageFormat.Gif, srcImage.BitsPerPixel, 1, srcImage.PageCount, 1, CodecsSavePageMode.Overwrite)
	///
	///    'change some save options and save the image in a new file.
	///    codecs.Options.Gif.Save.UseAnimationLoop = True
	///    codecs.Options.Gif.Save.AnimationLoop = 1
	///    codecs.Options.Gif.Save.AnimationWidth = imageInfo.Gif.AnimationWidth + 100
	///    codecs.Options.Gif.Save.AnimationHeight = imageInfo.Gif.AnimationHeight + 100
	///
	///    'Saving the image after the Gif setting.
	///    codecs.Save(srcImage, outStreamGif2, RasterImageFormat.Gif, srcImage.BitsPerPixel, 1, srcImage.PageCount, 1, CodecsSavePageMode.Overwrite)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x0200024C RID: 588
	public class CodecsGifOptions
	{
		// Token: 0x0600081A RID: 2074 RVA: 0x0001F5E8 File Offset: 0x0001E9E8
		internal CodecsGifOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsGifLoadOptions(owner);
			this._save = new CodecsGifSaveOptions(this._owner);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsGifOptions()
		{
		}

		/// <summary>Gets the options for loading GIF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The GIF load options.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00017C04 File Offset: 0x00017004
		public CodecsGifLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		/// <summary>Gets the options for saving GIF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The GIF save options.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsGifOptions" />.</example>
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x00017C18 File Offset: 0x00017018
		public CodecsGifSaveOptions Save
		{
			get
			{
				return this._save;
			}
		}

		// Token: 0x04000851 RID: 2129
		private CodecsOptions _owner;

		// Token: 0x04000852 RID: 2130
		private CodecsGifLoadOptions _load;

		// Token: 0x04000853 RID: 2131
		private CodecsGifSaveOptions _save;
	}
}
