using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving ECW images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEcwOptions" />.</example>
	// Token: 0x02000244 RID: 580
	public class CodecsEcwSaveOptions
	{
		// Token: 0x060007E4 RID: 2020 RVA: 0x0001F0B8 File Offset: 0x0001E4B8
		internal CodecsEcwSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsEcwSaveOptions()
		{
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0001F060 File Offset: 0x0001E460
		internal void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Ecw.Save.QualityFactor", this._owner.EcwQualityFactor);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0001F084 File Offset: 0x0001E484
		internal void ReadXml(Dictionary<string, string> dic)
		{
			int ecwQualityFactor = this._owner.EcwQualityFactor;
			int ecwQualityFactor2 = CodecsOptionsSerializer.ReadOption(dic, "Ecw.Save.QualityFactor", ecwQualityFactor);
			this._owner.EcwQualityFactor = ecwQualityFactor2;
		}

		/// <summary>Gets or sets the quality factor for saving ECW files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///       An integer value between 1 and 100 that specifies the quality factor used when saving ECW files where
		///       1 is maximum quality and 100 is maximum compression.  Default value is 1.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEcwOptions" />.</example>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x00017740 File Offset: 0x00016B40
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x00017758 File Offset: 0x00016B58
		public int QualityFactor
		{
			get
			{
				return this._owner.EcwQualityFactor;
			}
			set
			{
				this._owner.EcwQualityFactor = value;
			}
		}

		// Token: 0x04000845 RID: 2117
		private CodecsOptions _owner;
	}
}
