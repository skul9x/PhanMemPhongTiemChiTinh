using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for saving RAW Data images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRawOptions" />.</example>
	// Token: 0x02000264 RID: 612
	public class CodecsRawSaveOptions
	{
		// Token: 0x06000976 RID: 2422 RVA: 0x000245D8 File Offset: 0x000239D8
		internal CodecsRawSaveOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsRawSaveOptions()
		{
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0002449C File Offset: 0x0002389C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 1) == 1) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Raw.Save.ReverseBits", (byte)num != 0);
			int num2 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4194304) == 4194304) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Raw.Save.Pad4", (byte)num2 != 0);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00024500 File Offset: 0x00023900
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int num = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 1) == 1) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Raw.Save.ReverseBits", (byte)num != 0);
			CodecsOptions owner = this._owner;
			uint num2 = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag)
			{
				num2 |= 1U;
			}
			else
			{
				num2 &= 4294967294U;
			}
			*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num2;
			int num3 = ((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4194304) == 4194304) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Raw.Save.Pad4", (byte)num3 != 0);
			CodecsOptions owner2 = this._owner;
			uint num4 = (uint)(*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
			if (flag2)
			{
				num4 |= 4194304U;
			}
			else
			{
				num4 &= 4290772991U;
			}
			*(int*)(owner2.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num4;
		}

		/// <summary>Enables or disables reversing the bits. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to reverse the bit order when writing CCITT Group 3 and 4 files and RAW uncompressed data, so that the least
		///       significant bit (LSB) is first.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRawOptions" />.</example>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0001AD78 File Offset: 0x0001A178
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0001ADA0 File Offset: 0x0001A1A0
		public unsafe bool ReverseBits
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 1) == 1) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 1U;
				}
				else
				{
					num &= 4294967294U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		/// <summary>Enables or disables padding the data to a multiple of 4. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to save each line padded to a multiple of 4 bytes.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRawOptions" />.</example>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0001ADE0 File Offset: 0x0001A1E0
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x0001AE10 File Offset: 0x0001A210
		public unsafe bool Pad4
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) & 4194304) == 4194304) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)));
				if (value)
				{
					num |= 4194304U;
				}
				else
				{
					num &= 4290772991U;
				}
				*(int*)(owner.SaveFileOption + 12L / (long)sizeof(_SAVEFILEOPTION)) = (int)num;
			}
		}

		// Token: 0x04000878 RID: 2168
		private CodecsOptions _owner;
	}
}
