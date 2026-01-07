using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving VFF (Sun TAAC Bitmap) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsVffLoadOptions" />.</example>
	// Token: 0x02000279 RID: 633
	public class CodecsVffOptions
	{
		// Token: 0x06000A2C RID: 2604 RVA: 0x00025CB4 File Offset: 0x000250B4
		internal CodecsVffOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsVffLoadOptions(owner);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsVffOptions()
		{
		}

		/// <summary>Gets the options for loading VFF (Sun TAAC Bitmap) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The options to use when loading VFF (Sun TAAC Bitmap) images.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsVffLoadOptions" />.</example>
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x0001C0C0 File Offset: 0x0001B4C0
		public CodecsVffLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000898 RID: 2200
		private CodecsOptions _owner;

		// Token: 0x04000899 RID: 2201
		private CodecsVffLoadOptions _load;
	}
}
