using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000086 RID: 134
	internal class \u001F\u0001\u0005 : \u001A\u0001\u0005
	{
		// Token: 0x060005C4 RID: 1476 RVA: 0x00030A50 File Offset: 0x0002D250
		public \u001F\u0001\u0005(C1XLBook book) : base(book)
		{
			base.ParamClass = \u008E\u0001\u0005.\u0003;
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00030A60 File Offset: 0x0002D260
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x00030A68 File Offset: 0x0002D268
		public int ExpressionLength
		{
			get
			{
				return this.\u0002;
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00030A74 File Offset: 0x0002D274
		public override int Length
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00030A78 File Offset: 0x0002D278
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u008C;
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00030A7C File Offset: 0x0002D27C
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = br.ReadInt32();
			this.\u0002 = (int)br.ReadInt16();
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00030AA0 File Offset: 0x0002D2A0
		public override void Write(BinaryWriter bw)
		{
			bw.Write(base.RealIdentifier);
			bw.Write(this.\u0001);
			bw.Write((short)this.\u0002);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00030AC8 File Offset: 0x0002D2C8
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x04000426 RID: 1062
		private int \u0001;

		// Token: 0x04000427 RID: 1063
		private int \u0002;
	}
}
