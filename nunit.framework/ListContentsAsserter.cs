using System;
using System.Collections;

namespace NUnit.Framework
{
	// Token: 0x02000010 RID: 16
	public class ListContentsAsserter : AbstractAsserter
	{
		// Token: 0x06000056 RID: 86 RVA: 0x0000310D File Offset: 0x0000210D
		public ListContentsAsserter(object expected, IList list, string message, params object[] args) : base(message, args)
		{
			this.expected = expected;
			this.list = list;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000312C File Offset: 0x0000212C
		public override bool Test()
		{
			return this.list != null && this.list.Contains(this.expected);
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000315C File Offset: 0x0000215C
		public override string Message
		{
			get
			{
				base.FailureMessage.DisplayExpectedValue(this.expected);
				base.FailureMessage.DisplayListElements("\t but was: ", this.list, 0, 5);
				return base.FailureMessage.ToString();
			}
		}

		// Token: 0x04000015 RID: 21
		private object expected;

		// Token: 0x04000016 RID: 22
		private IList list;
	}
}
