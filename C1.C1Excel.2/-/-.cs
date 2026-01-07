using System;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000047 RID: 71
	internal struct \u0093\u008F\u0004
	{
		// Token: 0x0600037B RID: 891 RVA: 0x000267DC File Offset: 0x00022FDC
		public \u0093\u008F\u0004(int subBook, int firstSheet, int lastSheet)
		{
			this.\u0001 = (short)subBook;
			this.\u0002 = (short)firstSheet;
			this.\u0003 = (short)lastSheet;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x000267F8 File Offset: 0x00022FF8
		public static short Add(C1XLBook book, int firstSheet)
		{
			return \u0093\u008F\u0004.Add(book, 0, firstSheet, firstSheet);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00026804 File Offset: 0x00023004
		public static short Add(C1XLBook book, int firstSheet, int lastSheet)
		{
			return \u0093\u008F\u0004.Add(book, 0, firstSheet, lastSheet);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00026810 File Offset: 0x00023010
		public static short Add(C1XLBook book, int subBook, int firstSheet, int lastSheet)
		{
			for (int i = 0; i < book.\u000E.Count; i++)
			{
				\u0093\u008F\u0004 u0093_u008F_u = book.\u000E[i];
				if ((int)u0093_u008F_u.\u0001 == subBook && (int)u0093_u008F_u.\u0002 == firstSheet && (int)u0093_u008F_u.\u0003 == lastSheet)
				{
					return (short)i;
				}
			}
			int count = book.\u000E.Count;
			book.\u000E.Add(new \u0093\u008F\u0004(subBook, firstSheet, lastSheet));
			return (short)count;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00026884 File Offset: 0x00023084
		public static \u0093\u008F\u0004 \u0011\u0004\u0010(C1XLBook book, int extSheetIdx)
		{
			if (book == null || extSheetIdx < 0 || extSheetIdx >= book.\u000E.Count)
			{
				return new \u0093\u008F\u0004(0, (int)((short)extSheetIdx), (int)((short)extSheetIdx));
			}
			return book.\u000E[extSheetIdx];
		}

		// Token: 0x04000336 RID: 822
		public short \u0001;

		// Token: 0x04000337 RID: 823
		public short \u0002;

		// Token: 0x04000338 RID: 824
		public short \u0003;
	}
}
