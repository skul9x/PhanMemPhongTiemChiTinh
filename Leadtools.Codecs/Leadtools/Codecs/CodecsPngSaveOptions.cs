using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving PNG images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
	/// <remarks>
	///       For information about compression quality factors, refer to <see cref="T:Leadtools.Topics.CompressionQualityFactors">Compression Quality Factors</see>.
	///       </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPngOptions" />.</example>
	// Token: 0x02000260 RID: 608
	public class CodecsPngSaveOptions
	{
		// Token: 0x06000963 RID: 2403 RVA: 0x00023980 File Offset: 0x00022D80
		internal CodecsPngSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPngSaveOptions()
		{
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00023928 File Offset: 0x00022D28
		internal void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Png.Save.QualityFactor", this._owner.PngQualityFactor);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0002394C File Offset: 0x00022D4C
		internal void ReadXml(Dictionary<string, string> dic)
		{
			int pngQualityFactor = this._owner.PngQualityFactor;
			int pngQualityFactor2 = CodecsOptionsSerializer.ReadOption(dic, "Png.Save.QualityFactor", pngQualityFactor);
			this._owner.PngQualityFactor = pngQualityFactor2;
		}

		/// <summary>Gets and sets the Quality Factor for saving PNG files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Any value between 0 and 9. 0 = (default compression), 1 (fastest compression) ... 9 (highest compression ratio).</value>
		/// <seealso cref="T:L.Topics.PNGFilesAndTransparency">PNG Files and Transparency</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPngOptions" />.</example>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x0001ACB0 File Offset: 0x0001A0B0
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x0001ACC8 File Offset: 0x0001A0C8
		public int QualityFactor
		{
			get
			{
				return this._owner.PngQualityFactor;
			}
			set
			{
				this._owner.PngQualityFactor = value;
			}
		}

		// Token: 0x04000871 RID: 2161
		private CodecsOptions _owner;
	}
}
