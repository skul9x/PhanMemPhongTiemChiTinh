using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options for loading VFF (Sun TAAC Bitmap) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>For more information, refer to 
	///       <see cref="T:L.Topics.FileFormatsVff">File Formats - VFF Format</see>.</para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsVffLoadOptionsExample()
	///    Dim codecs As New RasterCodecs()
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.vff")
	///    Dim dstFileName1 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_Vff_UpToDown.bmp")
	///    Dim dstFileName2 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_Vff_LeftToRight.bmp")
	///
	///    ' Set the load options to use up to down along the X-Axis
	///    codecs.Options.Vff.Load.View = CodecsVffView.UpToDown
	///
	///    ' Load the source file
	///    Using image As RasterImage = codecs.Load(srcFileName)
	///       ' Save the image as BMP
	///       codecs.Save(image, dstFileName1, RasterImageFormat.Bmp, 24)
	///    End Using
	///
	///    ' Now, set the load options to use left to right along the Y-Axis
	///    codecs.Options.Vff.Load.View = CodecsVffView.LeftToRight
	///
	///    ' Re-load the source file
	///    Using image As RasterImage = codecs.Load(srcFileName)
	///       ' Save the image as BMP
	///       codecs.Save(image, dstFileName2, RasterImageFormat.Bmp, 24)
	///    End Using
	///
	///    ' Clean up
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsVffLoadOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.vff");
	///    string dstFileName1 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_Vff_UpToDown.bmp");
	///    string dstFileName2 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_Vff_LeftToRight.bmp");
	///
	///    // Set the load options to use up to down along the X-Axis
	///    codecs.Options.Vff.Load.View = CodecsVffView.UpToDown;
	///
	///    // Load the source file
	///    using(RasterImage image = codecs.Load(srcFileName))
	///    {
	///       // Save the image as BMP
	///       codecs.Save(image, dstFileName1, RasterImageFormat.Bmp, 24);
	///    }
	///
	///    // Now, set the load options to use left to right along the Y-Axis
	///    codecs.Options.Vff.Load.View = CodecsVffView.LeftToRight;
	///
	///    // Re-load the source file
	///    using(RasterImage image = codecs.Load(srcFileName))
	///    {
	///       // Save the image as BMP
	///       codecs.Save(image, dstFileName2, RasterImageFormat.Bmp, 24);
	///    }
	///
	///    // Clean up
	///    codecs.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	/// </example>
	// Token: 0x02000278 RID: 632
	public class CodecsVffLoadOptions
	{
		// Token: 0x06000A26 RID: 2598 RVA: 0x00025C98 File Offset: 0x00025098
		internal CodecsVffLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsVffLoadOptions()
		{
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00025C04 File Offset: 0x00025004
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Vff.Load.View", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1628L));
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00025C3C File Offset: 0x0002503C
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			CodecsVffView defaultValue = (CodecsVffView)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1628L));
			CodecsVffView codecsVffView = (CodecsVffView)CodecsOptionsSerializer.ReadOption(dic, "Vff.Load.View", (int)defaultValue);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1628L) = (int)codecsVffView;
		}

		/// <summary>Gets or sets the view to use when loading VFF (Sun TAAC Bitmap) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The view to use when loading VFF (Sun TAAC Bitmap) images.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsVffLoadOptions" />.</example>
		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0001C068 File Offset: 0x0001B468
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x0001C094 File Offset: 0x0001B494
		public unsafe CodecsVffView View
		{
			get
			{
				return (CodecsVffView)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1628L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1628L) = (int)value;
			}
		}

		// Token: 0x04000897 RID: 2199
		private CodecsOptions _owner;
	}
}
