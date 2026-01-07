using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace UpdateVer.WS
{
	// Token: 0x0200000B RID: 11
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.7.2556.0")]
	[DebuggerStepThrough]
	public class IsValidLicenseCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00003EAA File Offset: 0x000020AA
		internal IsValidLicenseCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003EC0 File Offset: 0x000020C0
		public bool Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (bool)this.results[0];
			}
		}

		// Token: 0x04000021 RID: 33
		private object[] results;
	}
}
