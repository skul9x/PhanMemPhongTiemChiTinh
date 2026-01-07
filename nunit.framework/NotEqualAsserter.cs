using System;

namespace NUnit.Framework
{
	// Token: 0x0200000C RID: 12
	public class NotEqualAsserter : EqualityAsserter
	{
		// Token: 0x06000030 RID: 48 RVA: 0x000027ED File Offset: 0x000017ED
		public NotEqualAsserter(object expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002800 File Offset: 0x00001800
		public override bool Test()
		{
			bool result;
			if (this.expected == null && this.actual == null)
			{
				result = false;
			}
			else if (this.expected == null || this.actual == null)
			{
				result = true;
			}
			else if (this.expected.GetType().IsArray && this.actual.GetType().IsArray)
			{
				result = !this.ArraysEqual((Array)this.expected, (Array)this.actual);
			}
			else
			{
				result = !this.ObjectsEqual(this.expected, this.actual);
			}
			return result;
		}
	}
}
