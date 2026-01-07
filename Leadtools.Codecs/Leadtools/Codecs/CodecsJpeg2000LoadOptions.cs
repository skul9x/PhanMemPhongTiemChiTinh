using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading JPEG 2000 and LEAD CMW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
	// Token: 0x02000255 RID: 597
	public class CodecsJpeg2000LoadOptions
	{
		// Token: 0x060008B7 RID: 2231 RVA: 0x00020460 File Offset: 0x0001F860
		internal CodecsJpeg2000LoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJpeg2000LoadOptions()
		{
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002035C File Offset: 0x0001F75C
		internal void WriteXml(Dictionary<string, string> dic)
		{
			LeadSize loadResolution = this._owner.GetLoadResolution(RasterImageFormat.Jp2);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Load.Jp2Resolution", loadResolution);
			LeadSize loadResolution2 = this._owner.GetLoadResolution(RasterImageFormat.J2k);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Load.J2kResolution", loadResolution2);
			LeadSize loadResolution3 = this._owner.GetLoadResolution(RasterImageFormat.Cmw);
			CodecsOptionsSerializer.WriteOption(dic, "Jpeg2000.Load.CmwResolution", loadResolution3);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x000203C0 File Offset: 0x0001F7C0
		internal void ReadXml(Dictionary<string, string> dic)
		{
			LeadSize loadResolution = this._owner.GetLoadResolution(RasterImageFormat.Jp2);
			LeadSize value = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Load.Jp2Resolution", loadResolution);
			this._owner.SetLoadResolution(RasterImageFormat.Jp2, value);
			LeadSize loadResolution2 = this._owner.GetLoadResolution(RasterImageFormat.J2k);
			LeadSize value2 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Load.J2kResolution", loadResolution2);
			this._owner.SetLoadResolution(RasterImageFormat.J2k, value2);
			LeadSize loadResolution3 = this._owner.GetLoadResolution(RasterImageFormat.Cmw);
			LeadSize value3 = CodecsOptionsSerializer.ReadOption(dic, "Jpeg2000.Load.CmwResolution", loadResolution3);
			this._owner.SetLoadResolution(RasterImageFormat.Cmw, value3);
		}

		/// <summary>Gets or sets the resolution to load when loading JP2 files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resolution to load.</value>
		/// <remarks>
		///       Specifies the resolution of the image to load. You can specify 0 to get the default.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <example>Refer to <see cref="P:Leadtools.Codecs.CodecsJpeg2000Options.Load" />.</example>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00019474 File Offset: 0x00018874
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x00019494 File Offset: 0x00018894
		public LeadSize Jp2Resolution
		{
			get
			{
				return this._owner.GetLoadResolution(RasterImageFormat.Jp2);
			}
			set
			{
				this._owner.SetLoadResolution(RasterImageFormat.Jp2, value);
			}
		}

		/// <summary>Gets or sets the resolution to load when loading J2K streams. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resolution to load.</value>
		/// <remarks>
		///       Specifies the resolution of the image to load. You can specify 0 to get the default.
		///       </remarks>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x000194B4 File Offset: 0x000188B4
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x000194D4 File Offset: 0x000188D4
		public LeadSize J2kResolution
		{
			get
			{
				return this._owner.GetLoadResolution(RasterImageFormat.J2k);
			}
			set
			{
				this._owner.SetLoadResolution(RasterImageFormat.J2k, value);
			}
		}

		/// <summary>Gets or sets the resolution to use when loading LEAD CMW files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resolution to load.</value>
		/// <remarks>
		///       Specifies the resolution of the image to use when loading. You can specify 0 to get the default. 
		///       </remarks>
		/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x000194F4 File Offset: 0x000188F4
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x00019514 File Offset: 0x00018914
		public LeadSize CmwResolution
		{
			get
			{
				return this._owner.GetLoadResolution(RasterImageFormat.Cmw);
			}
			set
			{
				this._owner.SetLoadResolution(RasterImageFormat.Cmw, value);
			}
		}

		// Token: 0x04000861 RID: 2145
		private CodecsOptions _owner;
	}
}
