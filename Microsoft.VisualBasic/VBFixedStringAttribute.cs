using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates that a string should be treated as if it were fixed length.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000059 RID: 89
	[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	public sealed class VBFixedStringAttribute : Attribute
	{
		/// <summary>
		///               Gets the length of the string.
		///           </summary>
		/// <returns>
		///               Returns the length of the string.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000F818 File Offset: 0x0000E818
		public int Length
		{
			get
			{
				return this.m_Length;
			}
		}

		/// <summary>
		///               Initializes the value of the SizeConst field.
		///           </summary>
		/// <param name="Length">
		///               The length of the fixed string.
		///           </param>
		// Token: 0x060002F1 RID: 753 RVA: 0x0000F82C File Offset: 0x0000E82C
		public VBFixedStringAttribute(int Length)
		{
			if (Length < 1 || Length > 32767)
			{
				throw new ArgumentException(Utils.GetResourceString("Invalid_VBFixedString"));
			}
			this.m_Length = Length;
		}

		// Token: 0x04000226 RID: 550
		private int m_Length;
	}
}
