using System;

namespace NUnit.Framework
{
	// Token: 0x0200000E RID: 14
	public class StringAssert
	{
		// Token: 0x06000033 RID: 51 RVA: 0x000028BE File Offset: 0x000018BE
		public static void Contains(string expected, string actual, string message, params object[] args)
		{
			Assert.DoAssert(new ContainsAsserter(expected, actual, message, args));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000028D0 File Offset: 0x000018D0
		public static void Contains(string expected, string actual, string message)
		{
			StringAssert.Contains(expected, actual, message, null);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000028DD File Offset: 0x000018DD
		public static void Contains(string expected, string actual)
		{
			StringAssert.Contains(expected, actual, string.Empty, null);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000028EE File Offset: 0x000018EE
		public static void StartsWith(string expected, string actual, string message, params object[] args)
		{
			Assert.DoAssert(new StartsWithAsserter(expected, actual, message, args));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002900 File Offset: 0x00001900
		public static void StartsWith(string expected, string actual, string message)
		{
			StringAssert.StartsWith(expected, actual, message, null);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000290D File Offset: 0x0000190D
		public static void StartsWith(string expected, string actual)
		{
			StringAssert.StartsWith(expected, actual, string.Empty, null);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000291E File Offset: 0x0000191E
		public static void EndsWith(string expected, string actual, string message, params object[] args)
		{
			Assert.DoAssert(new EndsWithAsserter(expected, actual, message, args));
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002930 File Offset: 0x00001930
		public static void EndsWith(string expected, string actual, string message)
		{
			StringAssert.EndsWith(expected, actual, message, null);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000293D File Offset: 0x0000193D
		public static void EndsWith(string expected, string actual)
		{
			StringAssert.EndsWith(expected, actual, string.Empty, null);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000294E File Offset: 0x0000194E
		public static void AreEqualIgnoringCase(string expected, string actual, string message, params object[] args)
		{
			Assert.DoAssert(new EqualIgnoringCaseAsserter(expected, actual, message, args));
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002960 File Offset: 0x00001960
		public static void AreEqualIgnoringCase(string expected, string actual, string message)
		{
			StringAssert.AreEqualIgnoringCase(expected, actual, message, null);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000296D File Offset: 0x0000196D
		public static void AreEqualIgnoringCase(string expected, string actual)
		{
			StringAssert.AreEqualIgnoringCase(expected, actual, string.Empty, null);
		}
	}
}
