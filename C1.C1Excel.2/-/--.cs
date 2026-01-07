using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200008B RID: 139
	internal class \u0083\u0001\u0005 : \u001A\u0001\u0005
	{
		// Token: 0x060005E1 RID: 1505 RVA: 0x00030F94 File Offset: 0x0002D794
		public \u0083\u0001\u0005(C1XLBook book) : base(book)
		{
			this.\u0001 = -1;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00030FA4 File Offset: 0x0002D7A4
		public override int Length
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00030FA8 File Offset: 0x0002D7A8
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u008D;
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00030FAC File Offset: 0x0002D7AC
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			br.BaseStream.Position += 4L;
			this.\u0001 = (int)br.ReadInt16();
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00030FD8 File Offset: 0x0002D7D8
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write(0);
			bw.Write((short)this.\u0001);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00030FF8 File Offset: 0x0002D7F8
		public override string ToString()
		{
			return "ERR#";
		}

		// Token: 0x04000429 RID: 1065
		private int \u0001;
	}
}
