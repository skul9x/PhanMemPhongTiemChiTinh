using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200014F RID: 335
	public class DefinedName
	{
		// Token: 0x06000AFF RID: 2815 RVA: 0x000439A7 File Offset: 0x000429A7
		internal DefinedName(string A_0, string A_1, int A_2)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x000439CB File Offset: 0x000429CB
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x000439D3 File Offset: 0x000429D3
		public string Name
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x000439DC File Offset: 0x000429DC
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x000439E4 File Offset: 0x000429E4
		public string Value
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x000439ED File Offset: 0x000429ED
		// (set) Token: 0x06000B05 RID: 2821 RVA: 0x000439F5 File Offset: 0x000429F5
		public int LocalSheetIndex
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x0400078D RID: 1933
		private string a;

		// Token: 0x0400078E RID: 1934
		private string b;

		// Token: 0x0400078F RID: 1935
		private int c = -1;
	}
}
