using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000074 RID: 116
	internal class \u0008\u0001\u0005 : \u0003\u0001\u0005
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x0002D488 File Offset: 0x00029C88
		public \u0008\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0002D494 File Offset: 0x00029C94
		public \u0008\u0001\u0005(C1XLBook book, int value) : base(book)
		{
			this.\u0001 = value;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0002D4A4 File Offset: 0x00029CA4
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0002D4AC File Offset: 0x00029CAC
		public int Value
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

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0002D4B8 File Offset: 0x00029CB8
		public override int Length
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0002D4BC File Offset: 0x00029CBC
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0083;
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0002D4C0 File Offset: 0x00029CC0
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = (int)br.ReadInt16();
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0002D4D8 File Offset: 0x00029CD8
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((short)this.\u0001);
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0002D4F0 File Offset: 0x00029CF0
		public override string ToString()
		{
			return this.\u0001.ToString();
		}

		// Token: 0x04000408 RID: 1032
		private int \u0001;
	}
}
