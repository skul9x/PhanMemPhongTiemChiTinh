using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000105 RID: 261
	internal class c000241 : c000037, i000243
	{
		// Token: 0x06000AAF RID: 2735 RVA: 0x0002A3E4 File Offset: 0x000285E4
		internal c000241() : base(enum00003a.f000064)
		{
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0002A3F4 File Offset: 0x000285F4
		internal void m00125a(BinaryReader p0)
		{
			foreach (object obj in base.p00055e)
			{
				c000244 c = (c000244)obj;
				if (!c.p0001ab)
				{
					c.m00077b(p0);
				}
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0002A458 File Offset: 0x00028658
		internal void m00125b(BinaryWriter p0)
		{
			foreach (object obj in base.p00055e)
			{
				c000244 c = (c000244)obj;
				if (!c.p0001ab)
				{
					c.m00077c(p0);
				}
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0002A4BC File Offset: 0x000286BC
		protected override void DoWrite(BinaryWriter writer)
		{
			base.p000017.p00001a = base.p00055e.Count;
			base.DoWrite(writer);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0002A4DC File Offset: 0x000286DC
		c000244 i000243.m0000c8(int p0)
		{
			int num = p0 - 1;
			if (num >= 0 && num < base.p00055e.Count)
			{
				return (c000244)base.p00055e.get_p000013(num);
			}
			return null;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0002A514 File Offset: 0x00028714
		int i000243.m00077a(c000244 p0)
		{
			int result = base.p00055e.Count + 1;
			base.p00055e.Add(p0);
			return result;
		}
	}
}
