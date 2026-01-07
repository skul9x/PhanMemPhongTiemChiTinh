using System;

namespace NUnit.Framework
{
	// Token: 0x02000007 RID: 7
	public abstract class AbstractAsserter : IAsserter
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002262 File Offset: 0x00001262
		public AbstractAsserter(string message, params object[] args)
		{
			this.userMessage = message;
			this.args = args;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000227C File Offset: 0x0000127C
		protected AssertionFailureMessage FailureMessage
		{
			get
			{
				if (this.failureMessage == null)
				{
					this.failureMessage = new AssertionFailureMessage(this.userMessage, this.args);
				}
				return this.failureMessage;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000022BC File Offset: 0x000012BC
		public virtual bool Test()
		{
			return true;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000022D0 File Offset: 0x000012D0
		public virtual string Message
		{
			get
			{
				return this.FailureMessage.ToString();
			}
		}

		// Token: 0x04000004 RID: 4
		protected readonly string userMessage;

		// Token: 0x04000005 RID: 5
		protected readonly object[] args;

		// Token: 0x04000006 RID: 6
		private AssertionFailureMessage failureMessage;
	}
}
