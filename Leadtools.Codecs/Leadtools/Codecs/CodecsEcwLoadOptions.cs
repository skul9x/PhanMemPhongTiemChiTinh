using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading ECW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEcwOptions" />.</example>
	// Token: 0x02000243 RID: 579
	public class CodecsEcwLoadOptions
	{
		// Token: 0x060007DE RID: 2014 RVA: 0x0001F044 File Offset: 0x0001E444
		internal CodecsEcwLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsEcwLoadOptions()
		{
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0001EFDC File Offset: 0x0001E3DC
		internal void WriteXml(Dictionary<string, string> dic)
		{
			LeadSize loadResolution = this._owner.GetLoadResolution(RasterImageFormat.Ecw);
			CodecsOptionsSerializer.WriteOption(dic, "Ecw.Load.Resolution", loadResolution);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0001F008 File Offset: 0x0001E408
		internal void ReadXml(Dictionary<string, string> dic)
		{
			LeadSize loadResolution = this._owner.GetLoadResolution(RasterImageFormat.Ecw);
			LeadSize value = CodecsOptionsSerializer.ReadOption(dic, "Ecw.Load.Resolution", loadResolution);
			this._owner.SetLoadResolution(RasterImageFormat.Ecw, value);
		}

		/// <summary>Gets or sets the resolution to load. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The resolution to load.</value>
		/// <remarks>
		///   <para>Specify 0 for both dimensions to load the default resolution, which is the highest resolution layer, 
		///       which corresponds to the image with its FULL DIMENSIONS.</para>
		///   <para>Scenario 1: If the file contains the image at the following dimensions: 800X600, 400X300 and 200X150, then 
		///       in the default case the codec will load the image at 800X600.</para>
		///   <para>Specify either the desired width or desired height to load, and use 0 to get the default for the other 
		///       dimension. The load procedure will determine the closest resolution layer, which best fits the user's 
		///       request.</para>
		///   <para>Scenario 2: If the file contains the image at the following dimensions: 800X600, 400X300 and 200X150 and the 
		///       user requests an image with width equal to 780 for example, then LEADTOOLS will automatically know that 
		///       the proper width is 800 and load the image at the (800X600) resolution.</para>
		///   <para>Specify one of the exact sets of dimensions in the file.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEcwOptions" />.</example>
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00017700 File Offset: 0x00016B00
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x00017720 File Offset: 0x00016B20
		public LeadSize Resolution
		{
			get
			{
				return this._owner.GetLoadResolution(RasterImageFormat.Ecw);
			}
			set
			{
				this._owner.SetLoadResolution(RasterImageFormat.Ecw, value);
			}
		}

		// Token: 0x04000844 RID: 2116
		private CodecsOptions _owner;
	}
}
