using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200008A RID: 138
	internal class \u0082\u0001\u0005 : \u001A\u0001\u0005
	{
		// Token: 0x060005D8 RID: 1496 RVA: 0x00030F18 File Offset: 0x0002D718
		public \u0082\u0001\u0005(C1XLBook book) : this(book, 0)
		{
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00030F24 File Offset: 0x0002D724
		public \u0082\u0001\u0005(C1XLBook book, int length) : base(book)
		{
			base.ParamClass = \u008E\u0001\u0005.\u0003;
			this.\u0001 = length;
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00030F3C File Offset: 0x0002D73C
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x00030F44 File Offset: 0x0002D744
		public int ExpressionLength
		{
			get
			{
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00030F50 File Offset: 0x0002D750
		public override int Length
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00030F54 File Offset: 0x0002D754
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u008F;
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00030F58 File Offset: 0x0002D758
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = (int)br.ReadInt16();
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00030F70 File Offset: 0x0002D770
		public override void Write(BinaryWriter bw)
		{
			bw.Write(base.RealIdentifier);
			bw.Write((short)this.\u0001);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00030F8C File Offset: 0x0002D78C
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x04000428 RID: 1064
		private int \u0001;
	}
}
