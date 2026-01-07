using System;
using System.Collections;
using System.IO;
using System.Reflection;

namespace Aspose.Words.NS011
{
	// Token: 0x020000FA RID: 250
	[DefaultMember("Item")]
	internal class c000036 : ArrayList
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00028D7C File Offset: 0x00026F7C
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x00028D8C File Offset: 0x00026F8C
		internal c000039 p000013
		{
			get
			{
				return (c000039)base[p0];
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00028D98 File Offset: 0x00026F98
		internal void m00001a(BinaryReader p0, int p1)
		{
			long num = p0.BaseStream.Position + (long)p1;
			num = Math.Min(num, p0.BaseStream.Length);
			while (p0.BaseStream.Position < num)
			{
				this.Add(c000032.m000074(p0));
			}
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00028DE4 File Offset: 0x00026FE4
		internal int m000006(BinaryWriter p0)
		{
			long position = p0.BaseStream.Position;
			foreach (object obj in this)
			{
				c000039 c = (c000039)obj;
				c.m000006(p0);
			}
			return (int)(p0.BaseStream.Position - position);
		}
	}
}
