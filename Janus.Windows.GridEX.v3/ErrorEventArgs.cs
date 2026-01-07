using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200014C RID: 332
	public class ErrorEventArgs : EventArgs
	{
		// Token: 0x06001966 RID: 6502 RVA: 0x0009A804 File Offset: 0x00098A04
		internal ErrorEventArgs(Exception exception)
		{
			this.a = exception;
			this.a = exception.Message;
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x0009A826 File Offset: 0x00098A26
		public Exception Exception
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001968 RID: 6504 RVA: 0x0009A82E File Offset: 0x00098A2E
		// (set) Token: 0x06001969 RID: 6505 RVA: 0x0009A836 File Offset: 0x00098A36
		public bool DisplayErrorMessage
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

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600196A RID: 6506 RVA: 0x0009A83F File Offset: 0x00098A3F
		// (set) Token: 0x0600196B RID: 6507 RVA: 0x0009A847 File Offset: 0x00098A47
		public string ErrorMessage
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

		// Token: 0x04000A92 RID: 2706
		private readonly Exception a;

		// Token: 0x04000A93 RID: 2707
		private bool a = true;

		// Token: 0x04000A94 RID: 2708
		private string a;
	}
}
