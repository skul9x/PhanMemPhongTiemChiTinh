using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading JBIG2 images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJbig2Options" />.</example>
	// Token: 0x0200024F RID: 591
	public class CodecsJbig2LoadOptions
	{
		// Token: 0x06000827 RID: 2087 RVA: 0x0001F6D4 File Offset: 0x0001EAD4
		internal CodecsJbig2LoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJbig2LoadOptions()
		{
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0001F620 File Offset: 0x0001EA20
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 536870912) == 536870912) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Jbig2.Load.LoadOldFiles", (byte)num != 0);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0001F65C File Offset: 0x0001EA5C
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 536870912) == 536870912) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "jbig2.Load.LoadOldFiles", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
			if (flag)
			{
				num2 |= 536870912U;
			}
			else
			{
				num2 &= 3758096383U;
			}
			*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num2;
		}

		/// <summary>Gets or sets a value that indicates whether to load old JBIG2 files <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to load old JBIG2 files, otherwise; <strong>false</strong>. Default value is <strong>false</strong>.</value>
		/// <remarks>
		///   <para>Older versions of LEADTOOLS had a problem when some JBIG2 files were saved incorrectly. As of version 17, LEADTOOLS saves these files correctly. If you have files
		///       saved with an older version of LEADTOOLS and you are encountering an error when loading these files, you can set the value of <see cref="P:Leadtools.Codecs.CodecsJbig2LoadOptions.LoadOldFiles" /> to
		///       <strong>true</strong> and try again.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00017C78 File Offset: 0x00017078
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x00017CA8 File Offset: 0x000170A8
		public unsafe bool LoadOldFiles
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) & 536870912) == 536870912) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)));
				if (value)
				{
					num |= 536870912U;
				}
				else
				{
					num &= 3758096383U;
				}
				*(int*)(owner.LoadFileOption + 12L / (long)sizeof(_LOADFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x04000857 RID: 2135
		private CodecsOptions _owner;
	}
}
