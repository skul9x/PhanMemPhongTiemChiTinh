using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options for loading ANZ (Analyze) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>For more information, refer to 
	///       <see cref="T:L.Topics.FileFormatsANZ">File Formats - ANZ Format</see>.</para>
	/// </remarks>
	/// <example>
	///   <para />
	///   <code lang="VB">      Public Sub CodecsAnzLoadOptionsExample()
	///    Dim codecs As New RasterCodecs()
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.Anz")
	///    Dim dstFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_AnzCoronal.bmp")
	///
	///    ' Set the load options to use
	///    ' "view is from front" ANZ viewing options
	///    codecs.Options.Anz.Load.View = CodecsAnzView.Coronal
	///
	///    ' Load the source file
	///    Using image As RasterImage = codecs.Load(srcFileName)
	///       ' Save the image as BMP
	///       codecs.Save(image, dstFileName, RasterImageFormat.Bmp, 24)
	///    End Using
	///
	///    ' Clean up
	///    codecs.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CodecsAnzLoadOptionsExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.Anz");
	///    string dstFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_AnzCoronal.bmp");
	///
	///    // Set the load options to use
	///    // "view is from front" ANZ viewing options
	///    codecs.Options.Anz.Load.View = CodecsAnzView.Coronal;
	///
	///    // Load the source file
	///    using(RasterImage image = codecs.Load(srcFileName))
	///    {
	///       // Save the image as BMP
	///       codecs.Save(image, dstFileName, RasterImageFormat.Bmp, 24);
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
	// Token: 0x02000240 RID: 576
	public class CodecsAnzLoadOptions
	{
		// Token: 0x060007D5 RID: 2005 RVA: 0x000176BC File Offset: 0x00016ABC
		internal CodecsAnzLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsAnzLoadOptions()
		{
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00017628 File Offset: 0x00016A28
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Anz.Load.View", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1616L));
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00017660 File Offset: 0x00016A60
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			CodecsAnzView defaultValue = (CodecsAnzView)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1616L));
			CodecsAnzView codecsAnzView = (CodecsAnzView)CodecsOptionsSerializer.ReadOption(dic, "Anz.Load.View", (int)defaultValue);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1616L) = (int)codecsAnzView;
		}

		/// <summary>Gets or sets the view to use when loading ANZ (Analyze) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The view to use when loading ANZ (Analyze) images.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAnzLoadOptions" />.</example>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x000175BC File Offset: 0x000169BC
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x000175E8 File Offset: 0x000169E8
		public unsafe CodecsAnzView View
		{
			get
			{
				return (CodecsAnzView)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1616L));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1616L) = (int)value;
			}
		}

		// Token: 0x0400083D RID: 2109
		private CodecsOptions _owner;
	}
}
