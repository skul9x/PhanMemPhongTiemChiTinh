using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates that an array in a structure or non-local variable should be treated as a fixed-length array.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200005A RID: 90
	[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	public sealed class VBFixedArrayAttribute : Attribute
	{
		/// <summary>
		///               Returns the bounds of the array.
		///           </summary>
		/// <returns>
		///               Contains an integer array that represents the bounds of the array.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000F858 File Offset: 0x0000E858
		public int[] Bounds
		{
			get
			{
				if (this.SecondBound == -1)
				{
					return new int[]
					{
						this.FirstBound
					};
				}
				return new int[]
				{
					this.FirstBound,
					this.SecondBound
				};
			}
		}

		/// <summary>
		///               Returns the size of the array.
		///           </summary>
		/// <returns>
		///               Contains an integer that represents the number of elements in the array.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000F89C File Offset: 0x0000E89C
		public int Length
		{
			get
			{
				checked
				{
					if (this.SecondBound == -1)
					{
						return this.FirstBound + 1;
					}
					return (this.FirstBound + 1) * (this.SecondBound + 1);
				}
			}
		}

		/// <summary>
		///               Initializes the value of the Bounds property.
		///           </summary>
		/// <param name="UpperBound1">
		///               Initializes the value of upper field, which represents the size of the first dimension of the array.
		///           </param>
		// Token: 0x060002F4 RID: 756 RVA: 0x0000F8CC File Offset: 0x0000E8CC
		public VBFixedArrayAttribute(int UpperBound1)
		{
			if (UpperBound1 < 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Invalid_VBFixedArray"));
			}
			this.FirstBound = UpperBound1;
			this.SecondBound = -1;
		}

		/// <summary>
		///               Initializes the value of the Bounds property.
		///           </summary>
		/// <param name="UpperBound1">
		///               Initializes the value of upper field, which represents the size of the first dimension of the array.
		///           </param>
		/// <param name="UpperBound2">
		///               Initializes the value of upper field, which represents the size of the second dimension of the array.
		///           </param>
		// Token: 0x060002F5 RID: 757 RVA: 0x0000F8F8 File Offset: 0x0000E8F8
		public VBFixedArrayAttribute(int UpperBound1, int UpperBound2)
		{
			if (UpperBound1 < 0 || UpperBound2 < 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Invalid_VBFixedArray"));
			}
			this.FirstBound = UpperBound1;
			this.SecondBound = UpperBound2;
		}

		// Token: 0x04000227 RID: 551
		internal int FirstBound;

		// Token: 0x04000228 RID: 552
		internal int SecondBound;
	}
}
