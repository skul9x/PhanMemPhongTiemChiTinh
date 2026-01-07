using System;

namespace NUnit.Framework
{
	// Token: 0x0200002A RID: 42
	public class EqualAsserter : EqualityAsserter
	{
		// Token: 0x06000112 RID: 274 RVA: 0x00004072 File Offset: 0x00003072
		public EqualAsserter(object expected, object actual, string message, params object[] args) : base(expected, actual, message, args)
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00004082 File Offset: 0x00003082
		public EqualAsserter(double expected, double actual, double tolerance, string message, params object[] args) : base(expected, actual, tolerance, message, args)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00004094 File Offset: 0x00003094
		public override bool Test()
		{
			bool result;
			if (this.expected == null && this.actual == null)
			{
				result = true;
			}
			else if (this.expected == null || this.actual == null)
			{
				this.DisplayDifferences();
				result = false;
			}
			else
			{
				if (this.expected.GetType().IsArray && this.actual.GetType().IsArray)
				{
					Array array = this.expected as Array;
					Array array2 = this.actual as Array;
					if (array.Rank != array2.Rank)
					{
						this.DisplayDifferences();
						return false;
					}
					if (array.Rank != 1)
					{
						throw new ArgumentException("Multi-dimension array comparison is not supported");
					}
					int num = Math.Min(array.Length, array2.Length);
					for (int i = 0; i < num; i++)
					{
						if (!this.ObjectsEqual(array.GetValue(i), array2.GetValue(i)))
						{
							this.DisplayArrayDifferences(i);
							return false;
						}
					}
					if (array.Length != array2.Length)
					{
						this.DisplayArrayDifferences(num);
						return false;
					}
				}
				else if (!this.ObjectsEqual(this.expected, this.actual))
				{
					this.DisplayDifferences();
					return false;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000421B File Offset: 0x0000321B
		private void DisplayDifferences()
		{
			base.FailureMessage.DisplayDifferences(this.expected, this.actual, false);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00004237 File Offset: 0x00003237
		private void DisplayArrayDifferences(int index)
		{
			base.FailureMessage.DisplayArrayDifferences((Array)this.expected, (Array)this.actual, index);
		}
	}
}
