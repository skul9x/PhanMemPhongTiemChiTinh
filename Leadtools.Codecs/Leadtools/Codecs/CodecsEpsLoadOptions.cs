using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading EPS images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEpsOptions" />.</example>
	// Token: 0x02000246 RID: 582
	public class CodecsEpsLoadOptions
	{
		// Token: 0x060007EE RID: 2030 RVA: 0x0001F1C0 File Offset: 0x0001E5C0
		internal CodecsEpsLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsEpsLoadOptions()
		{
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0001F10C File Offset: 0x0001E50C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 131072) == 131072) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Eps.Load.ForceThumbnail", (byte)num != 0);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0001F148 File Offset: 0x0001E548
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 131072) == 131072) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Eps.Load.ForceThumbnail", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag)
			{
				num2 |= 131072U;
			}
			else
			{
				num2 &= 4294836223U;
			}
			*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num2;
		}

		/// <summary>Enables or disables the loading of thumbnails from EPS files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to force the loading of thumbnails (if present) in EPS files, false to load the actual EPS data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsEpsOptions" />.</example>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0001779C File Offset: 0x00016B9C
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x000177CC File Offset: 0x00016BCC
		public unsafe bool ForceThumbnail
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 131072) == 131072) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 131072U;
				}
				else
				{
					num &= 4294836223U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x04000849 RID: 2121
		private CodecsOptions _owner;
	}
}
