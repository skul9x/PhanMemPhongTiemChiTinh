using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200014B RID: 331
	public class LimitEventArgs : EventArgs
	{
		// Token: 0x06000AF0 RID: 2800 RVA: 0x00043914 File Offset: 0x00042914
		internal LimitEventArgs(string A_0, IoOperation A_1, int A_2, int A_3, bool A_4)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00043941 File Offset: 0x00042941
		public string FileName
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00043949 File Offset: 0x00042949
		public IoOperation Operation
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00043951 File Offset: 0x00042951
		public int MaxRowCount
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00043959 File Offset: 0x00042959
		public int WorksheetCount
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00043961 File Offset: 0x00042961
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x00043969 File Offset: 0x00042969
		public bool WriteWarningWorksheet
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

		// Token: 0x0400077C RID: 1916
		private string a;

		// Token: 0x0400077D RID: 1917
		private IoOperation b;

		// Token: 0x0400077E RID: 1918
		private int c;

		// Token: 0x0400077F RID: 1919
		private int d;

		// Token: 0x04000780 RID: 1920
		private bool e;
	}
}
