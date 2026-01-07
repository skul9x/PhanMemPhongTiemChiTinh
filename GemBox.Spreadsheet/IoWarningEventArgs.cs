using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200014E RID: 334
	public class IoWarningEventArgs : EventArgs
	{
		// Token: 0x06000AFB RID: 2811 RVA: 0x00043972 File Offset: 0x00042972
		internal IoWarningEventArgs(string A_0, IoOperation A_1, string A_2)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x0004398F File Offset: 0x0004298F
		public string FileName
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00043997 File Offset: 0x00042997
		public IoOperation Operation
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x0004399F File Offset: 0x0004299F
		public string WarningMsg
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x0400078A RID: 1930
		private string a;

		// Token: 0x0400078B RID: 1931
		private IoOperation b;

		// Token: 0x0400078C RID: 1932
		private string c;
	}
}
