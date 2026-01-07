using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	// Token: 0x0200027C RID: 636
	public class CodecsPstLoadOptions
	{
		// Token: 0x06000A42 RID: 2626 RVA: 0x00023B14 File Offset: 0x00022F14
		internal CodecsPstLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPstLoadOptions()
		{
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x000239D4 File Offset: 0x00022DD4
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			CodecsOptionsSerializer.WriteOption(dic, "Pst.Load.MessageNumber", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1672L));
			int num = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1676L) & 1) == 1) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pst.Load.PlainText", (byte)num != 0);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00023A3C File Offset: 0x00022E3C
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			int defaultValue = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1672L);
			int num = CodecsOptionsSerializer.ReadOption(dic, "Pst.Load.MessageNumber", defaultValue);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1672L) = num;
			int num2 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1676L) & 1) == 1) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Pst.Load.PlainText", (byte)num2 != 0);
			CodecsOptions owner = this._owner;
			uint num3 = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1676L));
			if (flag)
			{
				num3 |= 1U;
			}
			else
			{
				num3 &= 4294967294U;
			}
			*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1676L) = (int)num3;
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0001C324 File Offset: 0x0001B724
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0001C350 File Offset: 0x0001B750
		public unsafe int MessageNumber
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1672L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1672L) = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0001C37C File Offset: 0x0001B77C
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0001C3B0 File Offset: 0x0001B7B0
		public unsafe bool PlainText
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1676L) & 1) == 1) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1676L));
				if (value)
				{
					num |= 1U;
				}
				else
				{
					num &= 4294967294U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 1676L) = (int)num;
			}
		}

		// Token: 0x0400089D RID: 2205
		private CodecsOptions _owner;
	}
}
