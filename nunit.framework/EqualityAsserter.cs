using System;

namespace NUnit.Framework
{
	// Token: 0x0200000B RID: 11
	public abstract class EqualityAsserter : ComparisonAsserter
	{
		// Token: 0x0600002B RID: 43 RVA: 0x0000240A File Offset: 0x0000140A
		public EqualityAsserter(object expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000241A File Offset: 0x0000141A
		public EqualityAsserter(double expected, double actual, double delta, string message, params object[] args) : base(expected, actual, message, args)
		{
			this.delta = delta;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000243C File Offset: 0x0000143C
		protected virtual bool ObjectsEqual(object expected, object actual)
		{
			bool result;
			if (expected == null && actual == null)
			{
				result = true;
			}
			else if (expected == null || actual == null)
			{
				result = false;
			}
			else if (expected is double && actual is double)
			{
				if (double.IsNaN((double)expected) && double.IsNaN((double)actual))
				{
					result = true;
				}
				else if (double.IsInfinity((double)expected) || double.IsNaN((double)expected) || double.IsNaN((double)actual))
				{
					result = expected.Equals(actual);
				}
				else
				{
					result = (Math.Abs((double)expected - (double)actual) <= this.delta);
				}
			}
			else if (expected.GetType() != actual.GetType() && this.IsNumericType(expected) && this.IsNumericType(actual))
			{
				string text = expected.ToString();
				string value = actual.ToString();
				result = text.Equals(value);
			}
			else
			{
				result = expected.Equals(actual);
			}
			return result;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002568 File Offset: 0x00001568
		private bool IsNumericType(object obj)
		{
			if (null != obj)
			{
				if (obj is byte)
				{
					return true;
				}
				if (obj is sbyte)
				{
					return true;
				}
				if (obj is decimal)
				{
					return true;
				}
				if (obj is double)
				{
					return true;
				}
				if (obj is float)
				{
					return true;
				}
				if (obj is int)
				{
					return true;
				}
				if (obj is uint)
				{
					return true;
				}
				if (obj is long)
				{
					return true;
				}
				if (obj is short)
				{
					return true;
				}
				if (obj is ushort)
				{
					return true;
				}
				if (obj is byte)
				{
					return true;
				}
				if (obj is sbyte)
				{
					return true;
				}
				if (obj is decimal)
				{
					return true;
				}
				if (obj is double)
				{
					return true;
				}
				if (obj is float)
				{
					return true;
				}
				if (obj is int)
				{
					return true;
				}
				if (obj is uint)
				{
					return true;
				}
				if (obj is long)
				{
					return true;
				}
				if (obj is ulong)
				{
					return true;
				}
				if (obj is short)
				{
					return true;
				}
				if (obj is ushort)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002758 File Offset: 0x00001758
		protected virtual bool ArraysEqual(Array expected, Array actual)
		{
			bool result;
			if (expected.Rank != actual.Rank)
			{
				result = false;
			}
			else
			{
				if (expected.Rank != 1)
				{
					throw new ArgumentException("Multi-dimension array comparison is not supported");
				}
				int num = Math.Min(expected.Length, actual.Length);
				for (int i = 0; i < num; i++)
				{
					if (!this.ObjectsEqual(expected.GetValue(i), actual.GetValue(i)))
					{
						return false;
					}
				}
				result = (expected.Length == actual.Length);
			}
			return result;
		}

		// Token: 0x04000009 RID: 9
		private double delta;
	}
}
