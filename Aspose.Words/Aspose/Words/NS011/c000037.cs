using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace Aspose.Words.NS011
{
	// Token: 0x020000FB RID: 251
	[DefaultMember("Item")]
	internal class c000037 : c000039
	{
		// Token: 0x06000A58 RID: 2648 RVA: 0x00028E54 File Offset: 0x00027054
		internal c000037()
		{
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00028E68 File Offset: 0x00027068
		internal c000037(enum00003a type)
		{
			base.p000017.p000018 = true;
			base.p000017.p00000a = type;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00028E94 File Offset: 0x00027094
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0} Start\n", base.GetType().Name);
			stringBuilder.AppendFormat("Self: {0}\n", base.ToString());
			for (int i = 0; i < this.f001afa.Count; i++)
			{
				stringBuilder.AppendFormat("{0}\n", this.f001afa.get_p000013(i).ToString());
			}
			stringBuilder.AppendFormat("{0} End\n", base.GetType().Name);
			return stringBuilder.ToString();
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00028F20 File Offset: 0x00027120
		internal c000039 m001256(enum00003a p0)
		{
			for (int i = 0; i < this.f001afa.Count; i++)
			{
				c000039 c = this.f001afa.get_p000013(i);
				if (c.p000017.p00000a == p0)
				{
					return c;
				}
			}
			return null;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x00028F64 File Offset: 0x00027164
		internal c000037 m001257(c000039 p0)
		{
			for (int i = 0; i < this.f001afa.Count; i++)
			{
				c000039 c = this.f001afa.get_p000013(i);
				if (c == p0)
				{
					return this;
				}
				if (c is c000037)
				{
					c000037 c2 = (c000037)c;
					c000037 c3 = c2.m001257(p0);
					if (c3 != null)
					{
						return c3;
					}
				}
			}
			return null;
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x00028FB8 File Offset: 0x000271B8
		internal c000039 m001258(Type p0)
		{
			for (int i = 0; i < this.f001afa.Count; i++)
			{
				c000039 c = this.f001afa.get_p000013(i);
				if (c.GetType() == p0)
				{
					return c;
				}
			}
			return null;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00028FF4 File Offset: 0x000271F4
		protected override void DoRead(BinaryReader reader)
		{
			this.f001afa.m00001a(reader, base.p000017.p00001b);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00029010 File Offset: 0x00027210
		protected override void DoWrite(BinaryWriter writer)
		{
			this.f001afa.m000006(writer);
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x00029020 File Offset: 0x00027220
		internal c000036 p00055e
		{
			get
			{
				return this.f001afa;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x00029028 File Offset: 0x00027228
		internal int p000006
		{
			get
			{
				return this.f001afa.Count;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00029038 File Offset: 0x00027238
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x00029048 File Offset: 0x00027248
		internal c000039 p000013
		{
			get
			{
				return this.f001afa.get_p000013(p0);
			}
			set
			{
				this.f001afa.set_p000013(p0, value);
			}
		}

		// Token: 0x040008A3 RID: 2211
		private c000036 f001afa = new c000036();
	}
}
