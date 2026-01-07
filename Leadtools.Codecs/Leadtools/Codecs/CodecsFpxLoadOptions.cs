using System;

namespace Leadtools.Codecs
{
	/// <summary>Gets the options for loading FPX images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <value>The FPX load options.</value>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsFpxOptions" />.</example>
	// Token: 0x02000248 RID: 584
	public class CodecsFpxLoadOptions
	{
		// Token: 0x060007F7 RID: 2039 RVA: 0x0001F204 File Offset: 0x0001E604
		internal CodecsFpxLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsFpxLoadOptions()
		{
		}

		/// <summary>Gets or sets the resolution to load. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The resolution to load.</value>
		/// <remarks>
		///   <para>Specify 0 for both dimensions to load the default resolution, which is the highest resolution layer, 
		///       which corresponds to the image with its FULL DIMENSIONS.</para>
		///   <para>Ex: If the file contains the image at the following dimensions: 800X600, 400X300 and 200X150, then 
		///       in the default case the codec will load the image at 800X600.</para>
		///   <para>Specify either the desired width or desired height to load, and use 0 to get the default for the other 
		///       dimension. The load procedure will determine the closest resolution layer, which best fits the user's 
		///       request.</para>
		///   <para>Ex: If the file contains the image at the following dimensions: 800X600, 400X300 and 200X150 and the 
		///       user requests an image with width equal to 780 for example, then LEADTOOLS will automatically know that 
		///       the proper width is 800 and load the image at the (800X600) resolution.</para>
		///   <para>Specify one of the exact sets of dimensions in the file.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsFpxOptions" />.</example>
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00017828 File Offset: 0x00016C28
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x00017844 File Offset: 0x00016C44
		public LeadSize Resolution
		{
			get
			{
				return this._owner.GetLoadResolution(RasterImageFormat.Fpx);
			}
			set
			{
				this._owner.SetLoadResolution(RasterImageFormat.Fpx, value);
			}
		}

		// Token: 0x0400084C RID: 2124
		private CodecsOptions _owner;
	}
}
