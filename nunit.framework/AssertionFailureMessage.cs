using System;
using System.Collections;
using System.IO;
using System.Text;

namespace NUnit.Framework
{
	// Token: 0x0200000F RID: 15
	public class AssertionFailureMessage : StringWriter
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00002986 File Offset: 0x00001986
		public AssertionFailureMessage(string message, params object[] args) : base(AssertionFailureMessage.CreateStringBuilder(message, args))
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002998 File Offset: 0x00001998
		public AssertionFailureMessage() : this(null, null)
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000029A5 File Offset: 0x000019A5
		public void AddLine(string text)
		{
			this.WriteLine();
			this.Write(text);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000029B7 File Offset: 0x000019B7
		public void AddLine(string fmt, params object[] args)
		{
			this.WriteLine();
			this.Write(fmt, args);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000029CA File Offset: 0x000019CA
		public void AddExpectedLine(string text)
		{
			this.AddLine(string.Format(AssertionFailureMessage.expectedAndActualFmt, AssertionFailureMessage.expectedPrefix, text));
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000029E4 File Offset: 0x000019E4
		public void AddActualLine(string text)
		{
			this.AddLine(string.Format(AssertionFailureMessage.expectedAndActualFmt, AssertionFailureMessage.actualPrefix, text));
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000029FE File Offset: 0x000019FE
		public void DisplayExpectedValue(object expected)
		{
			this.AddExpectedLine(AssertionFailureMessage.FormatObjectForDisplay(expected));
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002A0E File Offset: 0x00001A0E
		public void DisplayActualValue(object actual)
		{
			this.AddActualLine(AssertionFailureMessage.FormatObjectForDisplay(actual));
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002A1E File Offset: 0x00001A1E
		public void DisplayExpectedAndActual(object expected, object actual)
		{
			this.DisplayExpectedValue(expected);
			this.DisplayActualValue(actual);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002A34 File Offset: 0x00001A34
		public void DisplayPositionMarker(int iPosition)
		{
			this.AddLine("\t{0}^", new object[]
			{
				new string('-', AssertionFailureMessage.expectedPrefix.Length + iPosition + 3)
			});
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002A70 File Offset: 0x00001A70
		protected void BuildStringLengthReport(string sExpected, string sActual)
		{
			if (sExpected.Length != sActual.Length)
			{
				this.AddLine(AssertionFailureMessage.diffStringLengthsFmt, new object[]
				{
					sExpected.Length,
					sActual.Length
				});
			}
			else
			{
				this.AddLine(AssertionFailureMessage.sameStringLengthsFmt, new object[]
				{
					sExpected.Length
				});
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002AE4 File Offset: 0x00001AE4
		public void DisplayDifferences(object expected, object actual, bool caseInsensitive)
		{
			if (AssertionFailureMessage.InputsAreStrings(expected, actual))
			{
				this.DisplayStringDifferences((string)expected, (string)actual, caseInsensitive);
			}
			else
			{
				this.DisplayExpectedAndActual(expected, actual);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002B24 File Offset: 0x00001B24
		protected void DisplayStringDifferences(string sExpected, string sActual, bool caseInsensitive)
		{
			int num = caseInsensitive ? AssertionFailureMessage.FindMismatchPosition(sExpected.ToLower(), sActual.ToLower(), 0) : AssertionFailureMessage.FindMismatchPosition(sExpected, sActual, 0);
			if (num == -1)
			{
				num = Math.Min(sExpected.Length, sActual.Length);
			}
			this.BuildStringLengthReport(sExpected, sActual);
			this.AddLine(AssertionFailureMessage.stringsDifferAtIndexFmt, new object[]
			{
				num
			});
			string text = AssertionFailureMessage.ConvertWhitespace(AssertionFailureMessage.ClipAroundPosition(sExpected, num));
			string text2 = AssertionFailureMessage.ConvertWhitespace(AssertionFailureMessage.ClipAroundPosition(sActual, num));
			this.DisplayExpectedAndActual(text, text2);
			this.DisplayPositionMarker(caseInsensitive ? AssertionFailureMessage.FindMismatchPosition(text.ToLower(), text2.ToLower(), 0) : AssertionFailureMessage.FindMismatchPosition(text, text2, 0));
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002BE4 File Offset: 0x00001BE4
		public void DisplayArrayDifferences(Array expected, Array actual, int index)
		{
			if (expected.Length != actual.Length)
			{
				this.AddLine(AssertionFailureMessage.diffArrayLengthsFmt, new object[]
				{
					expected.Length,
					actual.Length
				});
			}
			else
			{
				this.AddLine(AssertionFailureMessage.sameArrayLengthsFmt, new object[]
				{
					expected.Length
				});
			}
			this.AddLine(AssertionFailureMessage.arraysDifferAtIndexFmt, new object[]
			{
				index
			});
			if (index < expected.Length && index < actual.Length)
			{
				this.DisplayDifferences(expected.GetValue(index), actual.GetValue(index), false);
			}
			else if (expected.Length < actual.Length)
			{
				this.DisplayListElements("   extra:", actual, index, 3);
			}
			else
			{
				this.DisplayListElements(" missing:", expected, index, 3);
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002CE0 File Offset: 0x00001CE0
		public void DisplayListElements(string label, IList list, int index, int max)
		{
			this.AddLine("{0}<", new object[]
			{
				label
			});
			if (list == null)
			{
				this.Write("null");
			}
			else if (list.Count == 0)
			{
				this.Write("empty");
			}
			else
			{
				int num = 0;
				while (num < max && index < list.Count)
				{
					this.Write(AssertionFailureMessage.FormatObjectForDisplay(list[index++]));
					if (index < list.Count)
					{
						this.Write(",");
					}
					num++;
				}
				if (index < list.Count)
				{
					this.Write("...");
				}
			}
			this.Write(">");
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002DC0 File Offset: 0x00001DC0
		public static string FormatObjectForDisplay(object obj)
		{
			string result;
			if (obj == null)
			{
				result = "<(null)>";
			}
			else if (obj is string)
			{
				result = string.Format("<\"{0}\">", obj);
			}
			else if (obj is double)
			{
				result = string.Format("<{0}>", ((double)obj).ToString("G17"));
			}
			else if (obj is float)
			{
				result = string.Format("<{0}>", ((float)obj).ToString("G9"));
			}
			else
			{
				result = string.Format("<{0}>", obj);
			}
			return result;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002E74 File Offset: 0x00001E74
		protected static bool InputsAreStrings(object expected, object actual)
		{
			return expected != null && actual != null && expected is string && actual is string;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002EA0 File Offset: 0x00001EA0
		protected static StringBuilder CreateStringBuilder(string message, params object[] args)
		{
			StringBuilder result;
			if (message != null)
			{
				if (args != null && args.Length > 0)
				{
					result = new StringBuilder(string.Format(message, args));
				}
				else
				{
					result = new StringBuilder(message);
				}
			}
			else
			{
				result = new StringBuilder();
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002EEC File Offset: 0x00001EEC
		protected static string ClipAroundPosition(string sString, int iPosition)
		{
			string result;
			if (sString == null || sString.Length == 0)
			{
				result = "";
			}
			else
			{
				bool flag = iPosition > AssertionFailureMessage.PreClipLength;
				bool flag2 = iPosition + AssertionFailureMessage.PostClipLength < sString.Length;
				int num = flag ? (iPosition - AssertionFailureMessage.PreClipLength) : 0;
				int num2 = flag2 ? (iPosition + AssertionFailureMessage.PostClipLength - num) : (sString.Length - num);
				if (num + num2 > iPosition + AssertionFailureMessage.PostClipLength)
				{
					num2 = iPosition + AssertionFailureMessage.PostClipLength - num;
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (flag)
				{
					stringBuilder.Append("...");
				}
				stringBuilder.Append(sString.Substring(num, num2));
				if (flag2)
				{
					stringBuilder.Append("...");
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002FD0 File Offset: 0x00001FD0
		private static int FindMismatchPosition(string sExpected, string sActual, int iStart)
		{
			int num = Math.Min(sExpected.Length, sActual.Length);
			for (int i = iStart; i < num; i++)
			{
				if (sExpected[i] != sActual[i])
				{
					return i;
				}
			}
			if (sExpected.Length != sActual.Length)
			{
				return num;
			}
			Assert.IsTrue(sExpected.Equals(sActual));
			return -1;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003044 File Offset: 0x00002044
		protected static string ConvertWhitespace(string sInput)
		{
			if (null != sInput)
			{
				sInput = sInput.Replace("\r", "\\r");
				sInput = sInput.Replace("\n", "\\n");
				sInput = sInput.Replace("\t", "\\t");
			}
			return sInput;
		}

		// Token: 0x0400000A RID: 10
		public static readonly int PreClipLength = 35;

		// Token: 0x0400000B RID: 11
		public static readonly int PostClipLength = 35;

		// Token: 0x0400000C RID: 12
		protected static readonly string expectedPrefix = "expected:";

		// Token: 0x0400000D RID: 13
		protected static readonly string actualPrefix = " but was:";

		// Token: 0x0400000E RID: 14
		private static readonly string expectedAndActualFmt = "\t{0} {1}";

		// Token: 0x0400000F RID: 15
		private static readonly string diffStringLengthsFmt = "\tString lengths differ.  Expected length={0}, but was length={1}.";

		// Token: 0x04000010 RID: 16
		private static readonly string sameStringLengthsFmt = "\tString lengths are both {0}.";

		// Token: 0x04000011 RID: 17
		private static readonly string diffArrayLengthsFmt = "Array lengths differ.  Expected length={0}, but was length={1}.";

		// Token: 0x04000012 RID: 18
		private static readonly string sameArrayLengthsFmt = "Array lengths are both {0}.";

		// Token: 0x04000013 RID: 19
		private static readonly string stringsDifferAtIndexFmt = "\tStrings differ at index {0}.";

		// Token: 0x04000014 RID: 20
		private static readonly string arraysDifferAtIndexFmt = "Arrays differ at index {0}.";
	}
}
