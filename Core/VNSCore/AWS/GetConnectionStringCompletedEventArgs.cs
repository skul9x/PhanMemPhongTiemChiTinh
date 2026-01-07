using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace VNSCore.AWS
{
	// Token: 0x0200001B RID: 27
	[GeneratedCode("System.Web.Services", "4.7.2556.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	public class GetConnectionStringCompletedEventArgs : AsyncCompletedEventArgs
	{
		// Token: 0x06000109 RID: 265 RVA: 0x00010139 File Offset: 0x0000E339
		internal GetConnectionStringCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
		{
			this.results = results;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00010150 File Offset: 0x0000E350
		public string Result
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[0];
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00010178 File Offset: 0x0000E378
		public string dataBaseServer
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[1];
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000101A0 File Offset: 0x0000E3A0
		public string dataBaseName
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[2];
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000101C8 File Offset: 0x0000E3C8
		public string uid
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[3];
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000101F0 File Offset: 0x0000E3F0
		public string pwd
		{
			get
			{
				base.RaiseExceptionIfNecessary();
				return (string)this.results[4];
			}
		}

		// Token: 0x040000B3 RID: 179
		private object[] results;
	}
}
