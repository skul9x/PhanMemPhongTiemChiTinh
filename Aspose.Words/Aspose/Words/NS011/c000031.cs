using System;
using System.Collections;
using System.IO;
using System.Text;

namespace Aspose.Words.NS011
{
	// Token: 0x020000F8 RID: 248
	internal class c000031 : c000039
	{
		// Token: 0x06000A45 RID: 2629 RVA: 0x000289A0 File Offset: 0x00026BA0
		internal c000031() : base(enum00003a.f000069, 0)
		{
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x000289BC File Offset: 0x00026BBC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}\n", base.ToString());
			stringBuilder.AppendFormat(string.Intern("SpidMax:{0:X}, FidclCount:{1}, ShapeCount:{2}, DrawingCount:{3}\n"), new object[]
			{
				this.f001e0d,
				this.f001e10.Count,
				this.f001e0e,
				this.f001e0f
			});
			for (int i = 0; i < this.f001e10.Count; i++)
			{
				stringBuilder.AppendFormat("{0}\n", this.f001e10[i].ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00028A74 File Offset: 0x00026C74
		protected override void DoRead(BinaryReader reader)
		{
			this.f001e0d = reader.ReadInt32();
			int num = reader.ReadInt32() - 1;
			this.f001e0e = reader.ReadInt32();
			this.f001e0f = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				this.f001e10.Add(new c000240(reader));
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00028ACC File Offset: 0x00026CCC
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f001e0d);
			writer.Write(this.f001e10.Count + 1);
			writer.Write(this.f001e0e);
			writer.Write(this.f001e0f);
			for (int i = 0; i < this.f001e10.Count; i++)
			{
				c000240 c = (c000240)this.f001e10[i];
				c.m000006(writer);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x00028B40 File Offset: 0x00026D40
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x00028B48 File Offset: 0x00026D48
		internal int p00055b
		{
			get
			{
				return this.f001e0d;
			}
			set
			{
				this.f001e0d = value;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x00028B54 File Offset: 0x00026D54
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x00028B5C File Offset: 0x00026D5C
		internal int p0001b4
		{
			get
			{
				return this.f001e0e;
			}
			set
			{
				this.f001e0e = value;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00028B68 File Offset: 0x00026D68
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x00028B70 File Offset: 0x00026D70
		internal int p00055c
		{
			get
			{
				return this.f001e0f;
			}
			set
			{
				this.f001e0f = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x00028B7C File Offset: 0x00026D7C
		internal ArrayList p00055d
		{
			get
			{
				return this.f001e10;
			}
		}

		// Token: 0x0400089F RID: 2207
		private int f001e0d;

		// Token: 0x040008A0 RID: 2208
		private int f001e0e;

		// Token: 0x040008A1 RID: 2209
		private int f001e0f;

		// Token: 0x040008A2 RID: 2210
		private ArrayList f001e10 = new ArrayList();
	}
}
