using System;

namespace NUnit.Framework
{
	// Token: 0x02000030 RID: 48
	public class LessAsserter : ComparisonAsserter
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00004364 File Offset: 0x00003364
		public LessAsserter(IComparable expected, IComparable actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00004374 File Offset: 0x00003374
		public override bool Test()
		{
			bool result;
			if (((IComparable)this.actual).CompareTo(this.expected) < 0)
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

		// Token: 0x06000124 RID: 292 RVA: 0x000043B2 File Offset: 0x000033B2
		private void DisplayDifferences()
		{
			base.FailureMessage.AddExpectedLine(string.Format("Value less than {0}", this.expected));
			base.FailureMessage.AddActualLine(this.actual.ToString());
		}
	}
}
