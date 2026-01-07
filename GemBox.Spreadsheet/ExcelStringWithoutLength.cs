using System;
using System.IO;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200015E RID: 350
	internal class ExcelStringWithoutLength : ej
	{
		// Token: 0x06000B53 RID: 2899 RVA: 0x0004436C File Offset: 0x0004336C
		public ExcelStringWithoutLength(string A_0) : base(A_0)
		{
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00044378 File Offset: 0x00043378
		public ExcelStringWithoutLength(BinaryReader A_0, int A_1)
		{
			int num = 8224;
			base.a(A_0, ref num, ref A_1);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0004439C File Offset: 0x0004339C
		public virtual string a()
		{
			return "ExcelStringWithoutLength(" + base.c() + ")";
		}
	}
}
