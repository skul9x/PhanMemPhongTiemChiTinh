using System;

namespace NUnit.Framework
{
	// Token: 0x02000028 RID: 40
	[Obsolete("use TestFixture attribute instead of inheritance", false)]
	[TestFixture]
	public class TestCase : Assertion
	{
		// Token: 0x0600008A RID: 138 RVA: 0x000036EE File Offset: 0x000026EE
		[SetUp]
		[Obsolete("use SetUp attribute instead of naming convention", false)]
		protected virtual void SetUp()
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000036F1 File Offset: 0x000026F1
		[TearDown]
		[Obsolete("use TearDown attribute instead of naming convention", false)]
		protected virtual void TearDown()
		{
		}
	}
}
