using System;

namespace NUnit.Framework
{
	// Token: 0x0200001A RID: 26
	public class StartsWithAsserter : StringAsserter
	{
		// Token: 0x06000070 RID: 112 RVA: 0x00003492 File Offset: 0x00002492
		public StartsWithAsserter(string expected, string actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000034A4 File Offset: 0x000024A4
		public override bool Test()
		{
			return this.actual.StartsWith(this.expected);
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000034C8 File Offset: 0x000024C8
		protected override string Expectation
		{
			get
			{
				return string.Format("String starting with \"{0}\"", this.expected);
			}
		}
	}
}
