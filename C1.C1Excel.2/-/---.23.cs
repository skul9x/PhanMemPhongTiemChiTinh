using System;
using System.IO;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000083 RID: 131
	internal class \u001C\u0001\u0005 : \u001A\u0001\u0005
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x00030180 File Offset: 0x0002C980
		public \u001C\u0001\u0005(C1XLBook book) : this(book, -1, \u008E\u0001\u0005.\u0002)
		{
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0003018C File Offset: 0x0002C98C
		public \u001C\u0001\u0005(C1XLBook book, int index) : this(book, index, \u008E\u0001\u0005.\u0002)
		{
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00030198 File Offset: 0x0002C998
		public \u001C\u0001\u0005(C1XLBook book, int index, \u008E\u0001\u0005 classType) : base(book)
		{
			this.Index = index;
			base.ParamClass = classType;
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000301B0 File Offset: 0x0002C9B0
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x000301B8 File Offset: 0x0002C9B8
		public int Index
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

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000301C4 File Offset: 0x0002C9C4
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0089;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x000301C8 File Offset: 0x0002C9C8
		public override int Length
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000301CC File Offset: 0x0002C9CC
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.Index = (int)br.ReadUInt16();
			br.BaseStream.Position += 2L;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000301F8 File Offset: 0x0002C9F8
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((ushort)this.Index);
			bw.Write(0);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00030218 File Offset: 0x0002CA18
		public override string ToString()
		{
			if (this.\u0001 > 0 && this.\u0001 <= base.Book.NamedRanges.Count)
			{
				return XLCellRange.\u0099\u008E(base.Book.NamedRanges[this.\u0001 - 1].Name);
			}
			return string.Empty;
		}

		// Token: 0x0400041D RID: 1053
		private int \u0001;
	}
}
