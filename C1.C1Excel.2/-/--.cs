using System;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200008D RID: 141
	internal class \u0086\u0001\u0005 : \u001E\u0001\u0005
	{
		// Token: 0x060005EB RID: 1515 RVA: 0x00031024 File Offset: 0x0002D824
		public \u0086\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00031030 File Offset: 0x0002D830
		public \u0086\u0001\u0005(C1XLBook book, string areaRef) : base(book, areaRef)
		{
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0003103C File Offset: 0x0002D83C
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0091;
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00031040 File Offset: 0x0002D840
		public override string ToString()
		{
			return "#REF!";
		}
	}
}
