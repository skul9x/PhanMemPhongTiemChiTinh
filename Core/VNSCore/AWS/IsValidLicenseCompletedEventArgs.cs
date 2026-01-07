using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace VNSCore.AWS
{
	// Token: 0x0200001D RID: 29
	[DebuggerStepThrough]
	[GeneratedCode("System.Web.Services", "4.7.2556.0")]
	[DesignerCategory("code")]
	public class IsValidLicenseCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000113 RID: 275 RVA: 0x00010216 File Offset: 0x0000E416
		internal IsValidLicenseCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0001022C File Offset: 0x0000E42C
		public bool Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (bool)this.results[0];
			}
		}

		// Token: 0x040000B4 RID: 180
		private object[] results;
	}
}
