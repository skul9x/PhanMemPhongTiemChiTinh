using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000191 RID: 401
	public sealed class XlsxSaveOptions
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x000491B9 File Offset: 0x000481B9
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x000491C1 File Offset: 0x000481C1
		public XlsxType? Type { get; set; }

		// Token: 0x06000D06 RID: 3334 RVA: 0x000491CC File Offset: 0x000481CC
		internal static XlsxSaveOptions a(XlsxSaveOptions A_0, string A_1)
		{
			XlsxSaveOptions xlsxSaveOptions = new XlsxSaveOptions();
			if (A_0 == null || A_0.Type == null)
			{
				string text;
				XlsxType? type;
				if ((text = Path.GetExtension(A_1).ToLowerInvariant()) != null)
				{
					if (text == ".xlsx")
					{
						type = new XlsxType?(XlsxType.Xlsx);
						goto IL_8E;
					}
					if (text == ".xlsm")
					{
						type = new XlsxType?(XlsxType.Xlsm);
						goto IL_8E;
					}
					if (text == ".xltx")
					{
						type = new XlsxType?(XlsxType.Xltx);
						goto IL_8E;
					}
					if (text == ".xltm")
					{
						type = new XlsxType?(XlsxType.Xltm);
						goto IL_8E;
					}
				}
				type = null;
				IL_8E:
				xlsxSaveOptions.Type = type;
			}
			else
			{
				xlsxSaveOptions.Type = A_0.Type;
			}
			return xlsxSaveOptions;
		}

		// Token: 0x0400085A RID: 2138
		[CompilerGenerated]
		private XlsxType? a;
	}
}
