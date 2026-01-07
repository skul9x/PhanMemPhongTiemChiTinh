using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading PTOKA images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPtokaOptions" />.</example>
	// Token: 0x02000262 RID: 610
	public class CodecsPtokaLoadOptions
	{
		// Token: 0x0600096D RID: 2413 RVA: 0x00023BE8 File Offset: 0x00022FE8
		internal CodecsPtokaLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPtokaLoadOptions()
		{
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00023B58 File Offset: 0x00022F58
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Ptoka.Load.Resolution", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 764L));
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00023B90 File Offset: 0x00022F90
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int defaultValue = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 764L);
			int num = CodecsOptionsSerializer.ReadOption(dic, "Ptoka.Load.Resolution", defaultValue);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 764L) = num;
		}

		/// <summary>Gets or sets the resolution (DPI) to load. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The resolution (DPI) to load.</value>
		/// <remarks>
		///   <para>A value of 0 means use current screen resolution (usually 96).</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPtokaOptions" />.</example>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0001AD0C File Offset: 0x0001A10C
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x0001AD38 File Offset: 0x0001A138
		public unsafe int Resolution
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 764L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 764L) = value;
			}
		}

		// Token: 0x04000875 RID: 2165
		private CodecsOptions _owner;
	}
}
