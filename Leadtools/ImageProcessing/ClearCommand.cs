using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Sets all bits to 0 in the specified image, making it a black image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Black|Clearing|Setting all bits to 0</keywords>
	/// <remarks>
	///   <para>Sets all bits to 0, in the specified image.  If the image has a palette, all pixels will be the color of the first palette entry.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will clear an image before saving it back to disk.</para>
	///   <code lang="VB">      Public Sub ClearCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_clear.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Clear the image
	///    Dim cmd As ClearCommand = New ClearCommand()
	///    cmd.Run(image)
	///
	///    ' Save the image to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void ClearCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir,"Image1_clear.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Clear the image
	///    ClearCommand cmd = new ClearCommand();
	///    cmd.Run(image);
	///
	///    // Save the image to disk
	///    codecs.Save(
	///       image,
	///       destFileName,
	///       RasterImageFormat.Bmp,
	///       24);
	///
	///    // Clean up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void ClearCommandExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Clear the image
	///    ClearCommand cmd = new ClearCommand();
	///    cmd.Run(image);
	///
	///    // Save the image to disk
	///    codecs.Save(
	///       image,
	///       destStream,
	///       RasterImageFormat.Bmp,
	///       24);
	///
	///    // Clean up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub ClearCommandExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Clear the image
	///    Dim cmd As ClearCommand = New ClearCommand()
	///    cmd.Run(image)
	///
	///    ' Save the image to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002B4 RID: 692
	public class ClearCommand : RasterCommand
	{
		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009B4 RID: 2484 RVA: 0x00018AD8 File Offset: 0x00017ED8
		public override string ToString()
		{
			return "Clear";
		}

		/// <exclude />
		// Token: 0x060009B5 RID: 2485 RVA: 0x00018AEC File Offset: 0x00017EEC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ClearBitmap((_BITMAPHANDLE*)bitmap.ToPointer());
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}
	}
}
