using System;
using System.Collections;
using System.Reflection;
using Aspose.Words.NS013;

namespace Aspose.Words.NS073
{
	// Token: 0x020005F7 RID: 1527
	[DefaultMember("Item")]
	internal class c00066e : Hashtable
	{
		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06003A94 RID: 14996 RVA: 0x00138D20 File Offset: 0x00136F20
		// (set) Token: 0x06003A95 RID: 14997 RVA: 0x00138D34 File Offset: 0x00136F34
		public c00066f p000013
		{
			get
			{
				return (c00066f)base[p0];
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06003A96 RID: 14998 RVA: 0x00138D44 File Offset: 0x00136F44
		// (set) Token: 0x06003A97 RID: 14999 RVA: 0x00138D4C File Offset: 0x00136F4C
		public c00066f p00053c
		{
			get
			{
				return this.f001cf0;
			}
			set
			{
				this.f001cf0 = value;
			}
		}

		// Token: 0x06003A98 RID: 15000 RVA: 0x00138D58 File Offset: 0x00136F58
		public c00066f m0011d3(char p0)
		{
			c00066f c00066f = this.get_p000013(p0);
			if (c00066f != null)
			{
				return c00066f;
			}
			c00066f = this.get_p000013(c000286.m000864(p0));
			if (c00066f != null)
			{
				return c00066f;
			}
			c00066f = this.f001cf0;
			if (c00066f != null)
			{
				return c00066f;
			}
			c00066f = this.get_p000013(' ');
			if (c00066f != null)
			{
				return c00066f;
			}
			throw new InvalidOperationException(string.Intern("Cannot find a glyph for this character code."));
		}

		// Token: 0x04002A3B RID: 10811
		private c00066f f001cf0;
	}
}
