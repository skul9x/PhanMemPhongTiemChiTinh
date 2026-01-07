using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving ABC images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///       For information about compression quality factors, refer to <see cref="T:Leadtools.Topics.CompressionQualityFactors">Compression Quality Factors</see>.
	///       </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAbcOptions" />.</example>
	// Token: 0x0200023D RID: 573
	public class CodecsAbcSaveOptions
	{
		// Token: 0x060007CB RID: 1995 RVA: 0x00017568 File Offset: 0x00016968
		internal CodecsAbcSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsAbcSaveOptions()
		{
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0001750C File Offset: 0x0001690C
		internal void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Abc.Save.QualityFactor", this._owner.AbcQualityFactor);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00017530 File Offset: 0x00016930
		internal void ReadXml(Dictionary<string, string> dic)
		{
			CodecsAbcQualityFactor abcQualityFactor = (CodecsAbcQualityFactor)this._owner.AbcQualityFactor;
			CodecsAbcQualityFactor abcQualityFactor2 = (CodecsAbcQualityFactor)CodecsOptionsSerializer.ReadOption(dic, "Abc.Save.QualityFactor", (int)abcQualityFactor);
			this._owner.AbcQualityFactor = (int)abcQualityFactor2;
		}

		/// <summary>Gets or sets the quality factor for saving ABC files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       An <see cref="T:Leadtools.Codecs.CodecsAbcQualityFactor" /> enumeration value that specifies the quality factor used when saving ABC files.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsAbcOptions" />.</example>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x000173E0 File Offset: 0x000167E0
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x000173F8 File Offset: 0x000167F8
		public CodecsAbcQualityFactor QualityFactor
		{
			get
			{
				return (CodecsAbcQualityFactor)this._owner.AbcQualityFactor;
			}
			set
			{
				this._owner.AbcQualityFactor = (int)value;
			}
		}

		// Token: 0x0400082C RID: 2092
		private CodecsOptions _owner;
	}
}
