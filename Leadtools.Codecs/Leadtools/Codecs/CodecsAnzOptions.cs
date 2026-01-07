using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving ANZ (Analyze) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAnzLoadOptions" />.</example>
	// Token: 0x02000241 RID: 577
	public class CodecsAnzOptions
	{
		// Token: 0x060007DB RID: 2011 RVA: 0x000176D8 File Offset: 0x00016AD8
		internal CodecsAnzOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsAnzLoadOptions(owner);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsAnzOptions()
		{
		}

		/// <summary>Gets the options for loading ANZ (Analyze) images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The options to use when loading ANZ (Analyze) images.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAnzLoadOptions" />.</example>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x00017614 File Offset: 0x00016A14
		public CodecsAnzLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x0400083E RID: 2110
		private CodecsOptions _owner;

		// Token: 0x0400083F RID: 2111
		private CodecsAnzLoadOptions _load;
	}
}
