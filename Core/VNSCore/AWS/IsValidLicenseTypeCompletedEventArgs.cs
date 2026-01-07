using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace VNSCore.AWS
{
	// Token: 0x0200001F RID: 31
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.7.2556.0")]
	public class IsValidLicenseTypeCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00010252 File Offset: 0x0000E452
		internal IsValidLicenseTypeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00010268 File Offset: 0x0000E468
		public bool Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (bool)this.results[0];
			}
		}

		// Token: 0x040000B5 RID: 181
		private object[] results;
	}
}
