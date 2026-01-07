using System;
using System.Globalization;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200015B RID: 347
	public sealed class SpreadsheetInfo
	{
		// Token: 0x06000B47 RID: 2887 RVA: 0x00044218 File Offset: 0x00043218
		private SpreadsheetInfo()
		{
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x00044220 File Offset: 0x00043220
		internal static void a(ExcelFile A_0)
		{
			if (!SpreadsheetInfo.h.a(SpreadsheetInfo.g, ref A_0.y, ref A_0.z))
			{
				throw new Exception("License not set. Call SpreadsheetInfo.SetLicense() method before using any other class from GemBox.Spreadsheet Professional library.");
			}
		}

		// Token: 0x040007BB RID: 1979
		internal const string a = "GemBox.Spreadsheet";

		// Token: 0x040007BC RID: 1980
		private const string b = "35";

		// Token: 0x040007BD RID: 1981
		private const string c = "3.5";

		// Token: 0x040007BE RID: 1982
		private const string d = "1";

		// Token: 0x040007BF RID: 1983
		private const string e = "GemBox.Spreadsheet Free 3.5";

		// Token: 0x040007C0 RID: 1984
		private const string f = "1000";

		// Token: 0x040007C1 RID: 1985
		public const string Title = "GemBox.Spreadsheet Free 3.5 for .NET 3.0";

		// Token: 0x040007C2 RID: 1986
		public const string FullVersion = "35.1.30.1000";

		// Token: 0x040007C3 RID: 1987
		internal static int g = 2 + int.Parse("35", CultureInfo.InvariantCulture);

		// Token: 0x040007C4 RID: 1988
		private static de h = new de();
	}
}
