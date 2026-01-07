using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides the options for saving a raster image as an Open XML Paper Specification (XPS) document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <keywords>XML Paper Specification|XPS</keywords>
	/// <remarks>
	///   <para>The Open XML Paper Specification Format supports saving images with either PNG or JPEG Compression.</para>
	///   <para>The following table shows the quality factor used when an image is saved with a particular
	///       format:</para>
	///   <para>
	///     <list type="table">
	///       <listheader>
	///         <term>Format</term>
	///         <description>Property</description>
	///       </listheader>
	///       <item>
	///         <term>
	///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.Xps</see>
	///         </term>
	///         <description>
	///           <see cref="P:Leadtools.Codecs.CodecsXpsSaveOptions.PngQualityFactor">CodecsXpsSaveOptions.PngQualityFactor</see>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.XpsJpeg</see>
	///         </term>
	///         <description>
	///           <see cref="P:Leadtools.Codecs.CodecsXpsSaveOptions.PngQualityFactor">CodecsXpsSaveOptions.JpegQualityFactor</see>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.XpsJpeg422</see>
	///         </term>
	///         <description>
	///           <see cref="P:Leadtools.Codecs.CodecsXpsSaveOptions.PngQualityFactor">CodecsXpsSaveOptions.JpegQualityFactor</see>
	///         </description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.XpsJpeg411</see>
	///         </term>
	///         <description>
	///           <see cref="P:Leadtools.Codecs.CodecsXpsSaveOptions.PngQualityFactor">CodecsXpsSaveOptions.JpegQualityFactor</see>
	///         </description>
	///       </item>
	///     </list>
	///   </para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXpsOptions" />.</example>
	// Token: 0x02000270 RID: 624
	public class CodecsXpsSaveOptions
	{
		// Token: 0x060009EB RID: 2539 RVA: 0x000260D4 File Offset: 0x000254D4
		internal CodecsXpsSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsXpsSaveOptions()
		{
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00026040 File Offset: 0x00025440
		internal void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Xps.Save.PngQualityFactor", this._owner.XpsPngQualityFactor);
			CodecsOptionsSerializer.WriteOption(dic, "Xps.Save.JpegQualityFactor", this._owner.XpsJpegQualityFactor);
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0002607C File Offset: 0x0002547C
		internal void ReadXml(Dictionary<string, string> dic)
		{
			int xpsPngQualityFactor = this._owner.XpsPngQualityFactor;
			int xpsPngQualityFactor2 = CodecsOptionsSerializer.ReadOption(dic, "Xps.Save.PngQualityFactor", xpsPngQualityFactor);
			this._owner.XpsPngQualityFactor = xpsPngQualityFactor2;
			int xpsJpegQualityFactor = this._owner.XpsJpegQualityFactor;
			int xpsJpegQualityFactor2 = CodecsOptionsSerializer.ReadOption(dic, "Xps.Save.JpegQualityFactor", xpsJpegQualityFactor);
			this._owner.XpsJpegQualityFactor = xpsJpegQualityFactor2;
		}

		/// <summary>Gets or sets the PNG quality factor used saving a raster image as an Open XML Paper Specification (XPS) document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>XML Paper Specification|XPS</keywords>
		/// <value>
		///       Any value betwee 0 and 9. 0 = (default compression), 1 (fastest compression) ...
		///       9 (highest compression ratio). Default value is 3.
		///       </value>
		/// <remarks>
		///       The <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will use the <see cref="P:Leadtools.Codecs.CodecsXpsSaveOptions.PngQualityFactor" /> value when images are
		///       saved with the <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.Xps</see> format.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXpsOptions" />.</example>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x0001BC18 File Offset: 0x0001B018
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x0001BC30 File Offset: 0x0001B030
		public int PngQualityFactor
		{
			get
			{
				return this._owner.XpsPngQualityFactor;
			}
			set
			{
				this._owner.XpsPngQualityFactor = value;
			}
		}

		/// <summary>Gets or sets the JPEG quality factor used saving a raster image as an Open XML Paper Specification (XPS) document. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>XML Paper Specification|XPS</keywords>
		/// <value>
		///       A value from 2 to 255, where 2 is the highest quality and 255 is the most compression. You can also use
		///       a factor of 0 to produce lossless JPEG compressed images. Default value is 2 (Highest quality).
		///       </value>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will use the <see cref="P:Leadtools.Codecs.CodecsXpsSaveOptions.JpegQualityFactor" /> value when images are
		///       saved with the following formats:</para>
		///   <para>
		///     <list type="bullet">
		///       <item>
		///         <description>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.XpsJpeg</see>
		///         </description>
		///       </item>
		///       <item>
		///         <description>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.XpsJpeg422</see>
		///         </description>
		///       </item>
		///       <item>
		///         <description>
		///           <see cref="T:Leadtools.RasterImageFormat">RasterImageFormat.XpsJpeg411</see>
		///         </description>
		///       </item>
		///     </list>
		///   </para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsXpsOptions" />.</example>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x0001BC4C File Offset: 0x0001B04C
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x0001BC64 File Offset: 0x0001B064
		public int JpegQualityFactor
		{
			get
			{
				return this._owner.XpsJpegQualityFactor;
			}
			set
			{
				this._owner.XpsJpegQualityFactor = value;
			}
		}

		// Token: 0x0400088A RID: 2186
		private CodecsOptions _owner;
	}
}
