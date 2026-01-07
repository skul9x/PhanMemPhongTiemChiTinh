using System;
using System.IO;
using C1.C1Excel;
using \u009C\u008E\u0004;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000077 RID: 119
	internal class \u0010\u0001\u0005 : \u000F\u0001\u0005
	{
		// Token: 0x0600052C RID: 1324 RVA: 0x0002D618 File Offset: 0x00029E18
		public \u0010\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0002D624 File Offset: 0x00029E24
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0002D62C File Offset: 0x00029E2C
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

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0002D638 File Offset: 0x00029E38
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x0002D640 File Offset: 0x00029E40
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

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0002D64C File Offset: 0x00029E4C
		public override int Length
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0002D650 File Offset: 0x00029E50
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0002;
			}
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0002D654 File Offset: 0x00029E54
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = (int)br.ReadUInt16();
			this.\u0002 = (int)br.ReadUInt16();
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0002D678 File Offset: 0x00029E78
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((ushort)this.\u0001);
			bw.Write((ushort)this.\u0002);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0002D69C File Offset: 0x00029E9C
		public override string ToString()
		{
			return string.Format("Shared {0}{1}", \u0094\u008F\u0004.\u001C\u009D\u0004(this.\u0002), this.\u0001 + 1);
		}

		// Token: 0x0400040A RID: 1034
		private int \u0001;

		// Token: 0x0400040B RID: 1035
		private int \u0002;
	}
}
