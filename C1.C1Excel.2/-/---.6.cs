using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000072 RID: 114
	internal class \u0006\u0001\u0005 : \u0003\u0001\u0005
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x0002D38C File Offset: 0x00029B8C
		public \u0006\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0002D398 File Offset: 0x00029B98
		public \u0006\u0001\u0005(C1XLBook book, short value) : base(book)
		{
			this.\u0001 = value;
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0002D3A8 File Offset: 0x00029BA8
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0002D3B0 File Offset: 0x00029BB0
		public short Value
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

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0002D3BC File Offset: 0x00029BBC
		public override int Length
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0002D3C0 File Offset: 0x00029BC0
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0081;
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0002D3C4 File Offset: 0x00029BC4
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = (short)br.ReadByte();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0002D3DC File Offset: 0x00029BDC
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((byte)this.\u0001);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0002D3F4 File Offset: 0x00029BF4
		public override string ToString()
		{
			return XLCell.\u009E\u0099\u0004(this.\u0001).Message;
		}

		// Token: 0x04000406 RID: 1030
		private short \u0001;
	}
}
