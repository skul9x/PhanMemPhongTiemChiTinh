using System;

namespace NUnit.Framework
{
	// Token: 0x02000003 RID: 3
	[Obsolete("Use Assert class instead")]
	public class Assertion
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002136 File Offset: 0x00001136
		public static void Assert(string message, bool condition)
		{
			NUnit.Framework.Assert.IsTrue(condition, message);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002141 File Offset: 0x00001141
		public static void Assert(bool condition)
		{
			Assertion.Assert(string.Empty, condition);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002150 File Offset: 0x00001150
		public static void AssertEquals(double expected, double actual, double delta)
		{
			Assertion.AssertEquals(string.Empty, expected, actual, delta);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002161 File Offset: 0x00001161
		public static void AssertEquals(float expected, float actual, float delta)
		{
			Assertion.AssertEquals(string.Empty, expected, actual, delta);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002172 File Offset: 0x00001172
		public static void AssertEquals(object expected, object actual)
		{
			Assertion.AssertEquals(string.Empty, expected, actual);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002182 File Offset: 0x00001182
		public static void AssertEquals(int expected, int actual)
		{
			Assertion.AssertEquals(string.Empty, expected, actual);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002192 File Offset: 0x00001192
		public static void AssertEquals(string message, int expected, int actual)
		{
			NUnit.Framework.Assert.AreEqual(expected, actual, message);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000219E File Offset: 0x0000119E
		public static void AssertEquals(string message, double expected, double actual, double delta)
		{
			NUnit.Framework.Assert.AreEqual(expected, actual, delta, message);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000021AB File Offset: 0x000011AB
		public static void AssertEquals(string message, float expected, float actual, float delta)
		{
			NUnit.Framework.Assert.AreEqual(expected, actual, delta, message);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000021B8 File Offset: 0x000011B8
		public static void AssertEquals(string message, object expected, object actual)
		{
			NUnit.Framework.Assert.AreEqual(expected, actual, message);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000021C4 File Offset: 0x000011C4
		public static void AssertNotNull(object anObject)
		{
			NUnit.Framework.Assert.IsNotNull(anObject, string.Empty);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000021D3 File Offset: 0x000011D3
		public static void AssertNotNull(string message, object anObject)
		{
			NUnit.Framework.Assert.IsNotNull(anObject, message);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000021DE File Offset: 0x000011DE
		public static void AssertNull(object anObject)
		{
			NUnit.Framework.Assert.IsNull(anObject, string.Empty);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000021ED File Offset: 0x000011ED
		public static void AssertNull(string message, object anObject)
		{
			NUnit.Framework.Assert.IsNull(anObject, message);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000021F8 File Offset: 0x000011F8
		public static void AssertSame(object expected, object actual)
		{
			NUnit.Framework.Assert.AreSame(expected, actual, string.Empty);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002208 File Offset: 0x00001208
		public static void AssertSame(string message, object expected, object actual)
		{
			NUnit.Framework.Assert.AreSame(expected, actual, message);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002214 File Offset: 0x00001214
		public static void Fail()
		{
			NUnit.Framework.Assert.Fail();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000221D File Offset: 0x0000121D
		public static void Fail(string message)
		{
			NUnit.Framework.Assert.Fail(message);
		}
	}
}
