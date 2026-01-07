using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides extra options for loading and saving Microsoft Word 2003 (DOC) files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocLoadOptions" />.</example>
	// Token: 0x02000275 RID: 629
	public class CodecsDocOptions
	{
		// Token: 0x06000A06 RID: 2566 RVA: 0x0001EFB4 File Offset: 0x0001E3B4
		internal CodecsDocOptions(CodecsOptions owner)
		{
			this._owner = owner;
			this._load = new CodecsDocLoadOptions(owner);
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsDocOptions()
		{
		}

		/// <summary>Gets the options for loading Microsoft Word 2003 (DOC) files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The options to use when loading Microsoft Word 2003 (DOC) files.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsDocLoadOptions" />.</example>
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0001BDB4 File Offset: 0x0001B1B4
		public CodecsDocLoadOptions Load
		{
			get
			{
				return this._load;
			}
		}

		// Token: 0x04000892 RID: 2194
		private CodecsOptions _owner;

		// Token: 0x04000893 RID: 2195
		private CodecsDocLoadOptions _load;
	}
}
