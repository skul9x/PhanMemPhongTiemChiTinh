using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace UpdateVer.WS
{
	// Token: 0x0200000D RID: 13
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.7.2556.0")]
	[DebuggerStepThrough]
	public class IsValidLicenseTypeCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00003EE6 File Offset: 0x000020E6
		internal IsValidLicenseTypeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003EFC File Offset: 0x000020FC
		public bool Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (bool)this.results[0];
			}
		}

		// Token: 0x04000022 RID: 34
		private object[] results;
	}
}
