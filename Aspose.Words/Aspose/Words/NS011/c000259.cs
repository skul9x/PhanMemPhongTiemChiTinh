using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS011
{
	// Token: 0x02000115 RID: 277
	internal class c000259 : c000039
	{
		// Token: 0x06000B0E RID: 2830 RVA: 0x0002B32C File Offset: 0x0002952C
		internal c000259() : base(enum00003a.f00006b, 0)
		{
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0002B33C File Offset: 0x0002953C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}\n", base.ToString());
			stringBuilder.AppendFormat(string.Intern("ShapeCount:{0}, SpidLast:{1:X}\n"), this.f000ba4, this.f000ba5);
			return stringBuilder.ToString();
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x0002B390 File Offset: 0x00029590
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x0002B3A0 File Offset: 0x000295A0
		internal int p0001b3
		{
			get
			{
				return base.p000017.p00001a;
			}
			set
			{
				base.p000017.p00001a = value;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x0002B3B0 File Offset: 0x000295B0
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x0002B3B8 File Offset: 0x000295B8
		internal int p0001b4
		{
			get
			{
				return this.f000ba4;
			}
			set
			{
				this.f000ba4 = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x0002B3C4 File Offset: 0x000295C4
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x0002B3CC File Offset: 0x000295CC
		internal int p0001b5
		{
			get
			{
				return this.f000ba5;
			}
			set
			{
				this.f000ba5 = value;
			}
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0002B3D8 File Offset: 0x000295D8
		protected override void DoRead(BinaryReader reader)
		{
			this.f000ba4 = reader.ReadInt32();
			this.f000ba5 = reader.ReadInt32();
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0002B3F4 File Offset: 0x000295F4
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000ba4);
			writer.Write(this.f000ba5);
		}

		// Token: 0x040008EA RID: 2282
		private int f000ba4;

		// Token: 0x040008EB RID: 2283
		private int f000ba5;
	}
}
