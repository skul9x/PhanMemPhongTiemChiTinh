using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading PCD images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPcdOptions" />.</example>
	// Token: 0x02000259 RID: 601
	public class CodecsPcdLoadOptions
	{
		// Token: 0x06000900 RID: 2304 RVA: 0x000221F8 File Offset: 0x000215F8
		internal CodecsPcdLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPcdLoadOptions()
		{
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00022198 File Offset: 0x00021598
		internal void WriteXml(Dictionary<string, string> dic)
		{
			LeadSize loadResolution = this._owner.GetLoadResolution(RasterImageFormat.Pcd);
			CodecsOptionsSerializer.WriteOption(dic, "Pcd.Load.Resolution", loadResolution);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x000221C0 File Offset: 0x000215C0
		internal void ReadXml(Dictionary<string, string> dic)
		{
			LeadSize loadResolution = this._owner.GetLoadResolution(RasterImageFormat.Pcd);
			LeadSize value = CodecsOptionsSerializer.ReadOption(dic, "Pcd.Load.Resolution", loadResolution);
			this._owner.SetLoadResolution(RasterImageFormat.Pcd, value);
		}

		/// <summary>Gets or sets the resolution to load when loading PCD files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The resolution to load.</value>
		/// <remarks>
		///       Specifies the resolution of the image to load. You can specify 0 to get the default.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPcdOptions" />.</example>
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x00019CBC File Offset: 0x000190BC
		// (set) Token: 0x06000905 RID: 2309 RVA: 0x00019CD8 File Offset: 0x000190D8
		public LeadSize Resolution
		{
			get
			{
				return this._owner.GetLoadResolution(RasterImageFormat.Pcd);
			}
			set
			{
				this._owner.SetLoadResolution(RasterImageFormat.Pcd, value);
			}
		}

		// Token: 0x04000866 RID: 2150
		private CodecsOptions _owner;
	}
}
