using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading JBIG images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing JBIG Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbigOptions" />.</example>
	// Token: 0x0200024D RID: 589
	public class CodecsJbigLoadOptions
	{
		// Token: 0x0600081E RID: 2078 RVA: 0x00020318 File Offset: 0x0001F718
		internal CodecsJbigLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJbigLoadOptions()
		{
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x000202B8 File Offset: 0x0001F6B8
		internal void WriteXml(Dictionary<string, string> dic)
		{
			LeadSize loadResolution = this._owner.GetLoadResolution(RasterImageFormat.Jbig);
			CodecsOptionsSerializer.WriteOption(dic, "Jbig.Load.Resolution", loadResolution);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x000202E0 File Offset: 0x0001F6E0
		internal void ReadXml(Dictionary<string, string> dic)
		{
			LeadSize loadResolution = this._owner.GetLoadResolution(RasterImageFormat.Jbig);
			LeadSize value = CodecsOptionsSerializer.ReadOption(dic, "Jbig.Load.Resolution", loadResolution);
			this._owner.SetLoadResolution(RasterImageFormat.Jbig, value);
		}

		/// <summary>Gets or sets the resolution to load. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resolution to load.</value>
		/// <remarks>
		///   <para>Specify 0 for both dimensions to load the default resolution, which is the highest resolution layer,
		///       which corresponds to the image with its FULL DIMENSIONS.</para>
		///   <para>Ex: If the file contains the image at the following dimensions: 800X600, 400X 300 and 200X150, then
		///       in the default case the codec will load the image at 800X600.</para>
		///   <para>Specify either the desired width or desired height to load, and use 0 to get the default for the other
		///       dimension. The load procedure will determine the closest resolution layer, which best fits the user's
		///       request.</para>
		///   <para>Ex: If the file contains the image at the following dimensions: 800X600, 400X 300 and 200X150 and the
		///       user requests an image with width equal to 780 for example, then LEADTOOLS will automatically know that
		///       the proper width is 800 and load the image at the (800X600) resolution.</para>
		///   <para>Specify one of the exact sets of dimensions in the file.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing JBIG Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbigOptions" />.</example>
		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00017C2C File Offset: 0x0001702C
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00017C48 File Offset: 0x00017048
		public LeadSize Resolution
		{
			get
			{
				return this._owner.GetLoadResolution(RasterImageFormat.Jbig);
			}
			set
			{
				this._owner.SetLoadResolution(RasterImageFormat.Jbig, value);
			}
		}

		// Token: 0x04000854 RID: 2132
		private CodecsOptions _owner;
	}
}
