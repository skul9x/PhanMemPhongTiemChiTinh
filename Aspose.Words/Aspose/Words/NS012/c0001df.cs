using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;

namespace Aspose.Words.NS012
{
	// Token: 0x02000156 RID: 342
	[DefaultMember("Item")]
	internal class c0001df : i00026f
	{
		// Token: 0x06000C64 RID: 3172 RVA: 0x000342F4 File Offset: 0x000324F4
		internal void m0012e0(int p0)
		{
			if (this.p000006 < p0)
			{
				while (this.p000006 < p0)
				{
					this.m000063(new TextColumn());
				}
				return;
			}
			while (this.p000006 > p0)
			{
				this.m000070(this.p000006 - 1);
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00034330 File Offset: 0x00032530
		internal void m000063(TextColumn p0)
		{
			this.f0001e8.Add(p0);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00034340 File Offset: 0x00032540
		internal void m000070(int p0)
		{
			this.f0001e8.RemoveAt(p0);
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00034350 File Offset: 0x00032550
		internal int p000006
		{
			[DebuggerStepThrough]
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x00034360 File Offset: 0x00032560
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x00034374 File Offset: 0x00032574
		internal TextColumn p000013
		{
			get
			{
				return this.f0001e8[p0] as TextColumn;
			}
			set
			{
				this.f0001e8[p0] = value;
			}
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00034384 File Offset: 0x00032584
		bool i00026f.m000813()
		{
			return false;
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x00034388 File Offset: 0x00032588
		i00026f i00026f.m0000f3()
		{
			c0001df c0001df = (c0001df)base.MemberwiseClone();
			c0001df.f0001e8 = new ArrayList();
			foreach (object obj in this.f0001e8)
			{
				TextColumn textColumn = (TextColumn)obj;
				TextColumn value = textColumn.m0000f3();
				c0001df.f0001e8.Add(value);
			}
			return c0001df;
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0003440C File Offset: 0x0003260C
		[Conditional("ASPOSE_EDITOR")]
		private static void m000c65(TextColumn p0, object p1)
		{
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00034410 File Offset: 0x00032610
		[Conditional("ASPOSE_EDITOR")]
		private static void m000c65(c0001df p0, object p1)
		{
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00034414 File Offset: 0x00032614
		[Conditional("ASPOSE_EDITOR")]
		private void m0006f5(bool p0, params object[] p1)
		{
		}

		// Token: 0x04000ADB RID: 2779
		private ArrayList f0001e8 = new ArrayList();
	}
}
