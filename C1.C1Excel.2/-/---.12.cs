using System;
using System.IO;
using C1.C1Excel;
using \u009C\u008E\u0004;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000078 RID: 120
	internal class \u0011\u0001\u0005 : \u000F\u0001\u0005
	{
		// Token: 0x06000536 RID: 1334 RVA: 0x0002D6C0 File Offset: 0x00029EC0
		public \u0011\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0002D6CC File Offset: 0x00029ECC
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0002D6D4 File Offset: 0x00029ED4
		public int Row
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

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0002D6E0 File Offset: 0x00029EE0
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0002D6E8 File Offset: 0x00029EE8
		public int Column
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

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0002D6F4 File Offset: 0x00029EF4
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0003;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0002D6F8 File Offset: 0x00029EF8
		public override int Length
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0002D6FC File Offset: 0x00029EFC
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = (int)br.ReadUInt16();
			this.\u0002 = (int)br.ReadUInt16();
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0002D720 File Offset: 0x00029F20
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((ushort)this.\u0001);
			bw.Write((ushort)this.\u0002);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0002D744 File Offset: 0x00029F44
		public override string ToString()
		{
			return string.Format("Table {0}{1}", \u0094\u008F\u0004.\u001C\u009D\u0004(this.\u0002), this.\u0001 + 1);
		}

		// Token: 0x0400040C RID: 1036
		private int \u0001;

		// Token: 0x0400040D RID: 1037
		private int \u0002;
	}
}
