using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using C1.C1Excel;
using \u009C\u008E\u0004;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200008F RID: 143
	internal class \u0088\u0001\u0005 : \u0087\u0001\u0005
	{
		// Token: 0x060005F1 RID: 1521 RVA: 0x00031064 File Offset: 0x0002D864
		public \u0088\u0001\u0005(C1XLBook book) : base(book)
		{
			base.ParamClass = \u008E\u0001\u0005.\u0002;
			this.SheetIndex = -1;
			this.NameIndex = -1;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00031084 File Offset: 0x0002D884
		public \u0088\u0001\u0005(C1XLBook book, int isheet, int iname) : this(book)
		{
			this.SheetIndex = isheet;
			this.NameIndex = iname + 1;
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x000310A0 File Offset: 0x0002D8A0
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x000310A8 File Offset: 0x0002D8A8
		public int SheetIndex { get; set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x000310B4 File Offset: 0x0002D8B4
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x000310BC File Offset: 0x0002D8BC
		public int NameIndex { get; set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x000310C8 File Offset: 0x0002D8C8
		public XLSheet[] Sheets
		{
			get
			{
				List<XLSheet> list = new List<XLSheet>();
				if (this.SheetIndex >= 0 && this.SheetIndex < base.Book.\u000E.Count)
				{
					\u0093\u008F\u0004 u0093_u008F_u = base.Book.\u000E[this.SheetIndex];
					for (int i = (int)u0093_u008F_u.\u0002; i <= (int)u0093_u008F_u.\u0003; i++)
					{
						list.Add(base.Book.Sheets[i]);
					}
				}
				return list.ToArray();
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00031148 File Offset: 0x0002D948
		public override int Length
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0003114C File Offset: 0x0002D94C
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0096;
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00031150 File Offset: 0x0002D950
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.SheetIndex = (int)br.ReadUInt16();
			this.NameIndex = (int)br.ReadUInt16();
			br.BaseStream.Position += 2L;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00031188 File Offset: 0x0002D988
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((ushort)this.SheetIndex);
			bw.Write((ushort)this.NameIndex);
			bw.Write(0);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000311B4 File Offset: 0x0002D9B4
		public override string ToString()
		{
			if (this.NameIndex > 0 && this.NameIndex <= base.Book.\u000F.Count)
			{
				return base.Book.\u000F[this.NameIndex - 1].Name;
			}
			return string.Empty;
		}

		// Token: 0x0400042A RID: 1066
		[CompilerGenerated]
		private int \u0001;

		// Token: 0x0400042B RID: 1067
		[CompilerGenerated]
		private int \u0002;
	}
}
