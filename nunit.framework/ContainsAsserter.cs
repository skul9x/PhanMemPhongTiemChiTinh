using System;

namespace NUnit.Framework
{
	// Token: 0x02000019 RID: 25
	public class ContainsAsserter : StringAsserter
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00003432 File Offset: 0x00002432
		public ContainsAsserter(string expected, string actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003444 File Offset: 0x00002444
		public override bool Test()
		{
			return this.actual.IndexOf(this.expected) >= 0;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003470 File Offset: 0x00002470
		protected override string Expectation
		{
			get
			{
				return string.Format("String containing \"{0}\"", this.expected);
			}
		}
	}
}
