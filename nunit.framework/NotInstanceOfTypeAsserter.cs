using System;

namespace NUnit.Framework
{
	// Token: 0x02000016 RID: 22
	public class NotInstanceOfTypeAsserter : TypeAsserter
	{
		// Token: 0x06000066 RID: 102 RVA: 0x0000334A File Offset: 0x0000234A
		public NotInstanceOfTypeAsserter(Type expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000335C File Offset: 0x0000235C
		public override bool Test()
		{
			return !this.expected.IsInstanceOfType(this.actual);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003384 File Offset: 0x00002384
		protected override string Expectation
		{
			get
			{
				return string.Format("Object not an instance of {0}", this.expected);
			}
		}
	}
}
