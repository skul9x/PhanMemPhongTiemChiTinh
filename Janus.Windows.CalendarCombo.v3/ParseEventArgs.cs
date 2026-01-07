using System;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000009 RID: 9
	public class ParseEventArgs
	{
		// Token: 0x06000140 RID: 320 RVA: 0x00007F99 File Offset: 0x00006199
		internal ParseEventArgs(string text, DateTime value, bool isNullDate)
		{
			this.a = text;
			this.a = value;
			this.a = isNullDate;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00007FB6 File Offset: 0x000061B6
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00007FBE File Offset: 0x000061BE
		public bool IsNullDate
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00007FC7 File Offset: 0x000061C7
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00007FCF File Offset: 0x000061CF
		public DateTime Value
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00007FD8 File Offset: 0x000061D8
		public string Text
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0400004E RID: 78
		private bool a;

		// Token: 0x0400004F RID: 79
		private DateTime a;

		// Token: 0x04000050 RID: 80
		private string a;
	}
}
