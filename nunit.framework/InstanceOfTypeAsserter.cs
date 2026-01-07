using System;

namespace NUnit.Framework
{
	// Token: 0x02000015 RID: 21
	public class InstanceOfTypeAsserter : TypeAsserter
	{
		// Token: 0x06000063 RID: 99 RVA: 0x000032F2 File Offset: 0x000022F2
		public InstanceOfTypeAsserter(Type expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003304 File Offset: 0x00002304
		public override bool Test()
		{
			return this.expected.IsInstanceOfType(this.actual);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003328 File Offset: 0x00002328
		protected override string Expectation
		{
			get
			{
				return string.Format("Object to be instance of {0}", this.expected);
			}
		}
	}
}
