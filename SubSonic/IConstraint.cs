using System;

namespace SubSonic
{
	/// <summary>
	/// Summary for the IConstraint interface
	/// </summary>
	// Token: 0x0200004F RID: 79
	public interface IConstraint
	{
		/// <summary>
		/// The type of comparison represented by this
		/// constraint.
		/// </summary>
		/// <value>The comparison.</value>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003FC RID: 1020
		Comparison Comparison { get; }

		/// <summary>
		/// The value of the constraint. This is what
		/// is being compared.
		/// </summary>
		/// <value>The value.</value>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060003FD RID: 1021
		object Value { get; }
	}
}
