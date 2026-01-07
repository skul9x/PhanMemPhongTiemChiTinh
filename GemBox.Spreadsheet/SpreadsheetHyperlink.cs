using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200018F RID: 399
	public class SpreadsheetHyperlink
	{
		// Token: 0x06000CEE RID: 3310 RVA: 0x00049028 File Offset: 0x00048028
		internal SpreadsheetHyperlink(SpreadsheetHyperlink A_0)
		{
			this.ToolTip = A_0.ToolTip;
			this.Location = A_0.Location;
			this.IsExternal = A_0.IsExternal;
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00049075 File Offset: 0x00048075
		internal SpreadsheetHyperlink()
		{
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00049093 File Offset: 0x00048093
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x0004909B File Offset: 0x0004809B
		internal int Column
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x000490A4 File Offset: 0x000480A4
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x000490AC File Offset: 0x000480AC
		internal int Row
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x000490B5 File Offset: 0x000480B5
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x000490BD File Offset: 0x000480BD
		public bool IsExternal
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

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x000490C6 File Offset: 0x000480C6
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x000490CE File Offset: 0x000480CE
		public string ToolTip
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

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x000490D7 File Offset: 0x000480D7
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x000490DF File Offset: 0x000480DF
		public string Location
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

		// Token: 0x04000853 RID: 2131
		private string a = string.Empty;

		// Token: 0x04000854 RID: 2132
		private string b = string.Empty;

		// Token: 0x04000855 RID: 2133
		private bool c;

		// Token: 0x04000856 RID: 2134
		private int d;

		// Token: 0x04000857 RID: 2135
		private int e;
	}
}
