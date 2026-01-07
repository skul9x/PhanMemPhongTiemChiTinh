using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace UpdateVer.WS
{
	// Token: 0x02000009 RID: 9
	[DesignerCategory("code")]
	[GeneratedCode("System.Web.Services", "4.7.2556.0")]
	[DebuggerStepThrough]
	public class GetConnectionStringCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00003DCD File Offset: 0x00001FCD
		internal GetConnectionStringCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003DE4 File Offset: 0x00001FE4
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003E0C File Offset: 0x0000200C
		public string dataBaseServer
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[1];
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003E34 File Offset: 0x00002034
		public string dataBaseName
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[2];
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003E5C File Offset: 0x0000205C
		public string uid
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[3];
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003E84 File Offset: 0x00002084
		public string pwd
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[4];
			}
		}

		// Token: 0x04000020 RID: 32
		private object[] results;
	}
}
