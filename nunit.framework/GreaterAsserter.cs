using System;

namespace NUnit.Framework
{
	// Token: 0x02000009 RID: 9
	public class GreaterAsserter : ComparisonAsserter
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002309 File Offset: 0x00001309
		public GreaterAsserter(IComparable expected, IComparable actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000231C File Offset: 0x0000131C
		public override bool Test()
		{
			bool result;
			if (((IComparable)this.actual).CompareTo(this.expected) > 0)
			{
				result = true;
			}
			else
			{
				this.DisplayDifferences();
				result = false;
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000235A File Offset: 0x0000135A
		private void DisplayDifferences()
		{
			base.FailureMessage.AddExpectedLine(string.Format("Value greater than {0}", this.expected));
			base.FailureMessage.AddActualLine(this.actual.ToString());
		}
	}
}
