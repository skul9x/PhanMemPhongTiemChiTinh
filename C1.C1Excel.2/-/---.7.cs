using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000073 RID: 115
	internal class \u0007\u0001\u0005 : \u0003\u0001\u0005
	{
		// Token: 0x0600050D RID: 1293 RVA: 0x0002D408 File Offset: 0x00029C08
		public \u0007\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0002D414 File Offset: 0x00029C14
		public \u0007\u0001\u0005(C1XLBook book, bool value) : base(book)
		{
			this.\u0001 = value;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0002D424 File Offset: 0x00029C24
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0002D42C File Offset: 0x00029C2C
		public bool Value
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

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0002D438 File Offset: 0x00029C38
		public override int Length
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0002D43C File Offset: 0x00029C3C
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0082;
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0002D440 File Offset: 0x00029C40
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = br.ReadBoolean();
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0002D458 File Offset: 0x00029C58
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write(this.\u0001);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0002D470 File Offset: 0x00029C70
		public override string ToString()
		{
			if (!this.\u0001)
			{
				return "FALSE";
			}
			return "TRUE";
		}

		// Token: 0x04000407 RID: 1031
		private bool \u0001;
	}
}
