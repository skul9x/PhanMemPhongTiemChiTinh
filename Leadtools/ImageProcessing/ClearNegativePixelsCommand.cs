using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Sets all pixels with negative color values to 0. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Signed images|Colors|Negative values</keywords>
	/// <remarks>
	///   <para>If <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Signed">CodecsLoadOptions.Signed</see> is true when a file is loaded, the
	///       image may contain negative pixel values and LEADTOOLS will paint/process the image incorrectly.  In order to use this image correctly, 
	///       you must user <see cref="T:Leadtools.ImageProcessing.ClearNegativePixelsCommand" />.  If the <see cref="P:Leadtools.Codecs.CodecsLoadOptions.Signed">CodecsLoadOptions.Signed</see>
	///       property is false, all negative pixels are cleared internally, during the load process.</para>
	///   <para>Since some TIFF files are saved with negative values for pixel colors, you should use <see cref="T:Leadtools.ImageProcessing.ClearNegativePixelsCommand" /> if,
	///       after loading an image, <see cref="P:Leadtools.RasterImage.Signed">RasterImage.Signed</see> is true. <see cref="T:Leadtools.ImageProcessing.ClearNegativePixelsCommand" /> does
	///       nothing if <see cref="P:Leadtools.RasterImage.Signed">RasterImage.IsSigned</see> is false.</para>
	///   <para>Programming tip: use <see cref="T:Leadtools.ImageProcessing.ClearNegativePixelsCommand" /> right after loading the image from file.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example sets the Signed flag in the load options, loads a tif file and clears the negative pixels.</para>
	///   <code lang="VB">        Public Sub ClearNegativePixelsCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "CleanNegativePixelsCommand.tif")
	///
	///    ' Load the CMP file and convert it to TIF
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///    image.Signed = True
	///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 24)
	///    image.Dispose()
	///
	///    ' Load this image as signed
	///    codecs.Options.Load.Signed = True
	///
	///    ' Load the source image from disk
	///    image = codecs.Load(destFileName)
	///    Debug.Assert(image.Signed)
	///
	///    ' Clear the negative pixels and save it it back
	///    Dim command As ClearNegativePixelsCommand = New ClearNegativePixelsCommand()
	///    command.Run(image)
	///    Debug.Assert((Not image.Signed))
	///
	///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 24)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void ClearNegativePixelsCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "CleanNegativePixelsCommand.tif");
	///
	///    // Load the CMP file and convert it to TIF
	///    RasterImage image = codecs.Load(srcFileName);
	///    image.Signed = true;
	///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 24);
	///    image.Dispose();
	///
	///    // Load this image as signed
	///    codecs.Options.Load.Signed = true;
	///
	///    // Load the source image from disk
	///    image = codecs.Load(destFileName);
	///    Debug.Assert(image.Signed);
	///
	///    // Clear the negative pixels and save it it back
	///    ClearNegativePixelsCommand command = new ClearNegativePixelsCommand();
	///    command.Run(image);
	///    Debug.Assert(!image.Signed);
	///
	///    codecs.Save(image, destFileName, RasterImageFormat.Tif, 24);
	///
	///    // Clean up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void ClearNegativePixelsCommandExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // convert it to TIF
	///    image.Signed = true;
	///    codecs.Save(image, destStream, RasterImageFormat.Tif, 24);
	///    image.Dispose();
	///
	///    // Load this image as signed
	///    codecs.Options.Load.Signed = true;
	///
	///    // Load the source image
	///    image = codecs.Load(destStream);
	///    Debug.Assert(image.Signed);
	///
	///    // Clear the negative pixels and save it it back
	///    ClearNegativePixelsCommand command = new ClearNegativePixelsCommand();
	///    command.Run(image);
	///    Debug.Assert(!image.Signed);
	///
	///    codecs.Save(image, destStream, RasterImageFormat.Tif, 24);
	///
	///    // Clean up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub ClearNegativePixelsCommandExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' convert it to TIF
	///    image.Signed = True
	///    codecs.Save(image, destStream, RasterImageFormat.Tif, 24)
	///    image.Dispose()
	///
	///    ' Load this image as signed
	///    codecs.Options.Load.Signed = True
	///
	///    ' Load the source image
	///    image = codecs.Load(destStream)
	///    Debug.Assert(image.Signed)
	///
	///    ' Clear the negative pixels and save it it back
	///    Dim command As ClearNegativePixelsCommand = New ClearNegativePixelsCommand()
	///    command.Run(image)
	///    Debug.Assert((Not image.Signed))
	///
	///    codecs.Save(image, destStream, RasterImageFormat.Tif, 24)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002B5 RID: 693
	public class ClearNegativePixelsCommand : RasterCommand
	{
		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009B7 RID: 2487 RVA: 0x00018B30 File Offset: 0x00017F30
		public override string ToString()
		{
			return "Clear Negative Pixels";
		}

		/// <exclude />
		// Token: 0x060009B8 RID: 2488 RVA: 0x00018B44 File Offset: 0x00017F44
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ClearNegativePixels((_BITMAPHANDLE*)bitmap.ToPointer());
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}
	}
}
