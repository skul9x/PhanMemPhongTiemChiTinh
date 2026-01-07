using System;

namespace SubSonic
{
	/// <summary>
	/// Summary for the GenericConstraint class
	/// </summary>
	// Token: 0x02000050 RID: 80
	public class GenericConstraint : IConstraint
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.GenericConstraint" /> class.
		/// </summary>
		/// <param name="comparison">The comparison.</param>
		/// <param name="value">The value.</param>
		// Token: 0x060003FE RID: 1022 RVA: 0x00010E09 File Offset: 0x0000F009
		public GenericConstraint(Comparison comparison, object value)
		{
			this.comparison = comparison;
			this.value = value;
		}

		/// <summary>
		/// The type of comparison represented by this
		/// constraint.
		/// </summary>
		/// <value></value>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00010E1F File Offset: 0x0000F01F
		public Comparison Comparison
		{
			get
			{
				return this.comparison;
			}
		}

		/// <summary>
		/// The value of the constraint. This is what
		/// is being compared.
		/// </summary>
		/// <value></value>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00010E27 File Offset: 0x0000F027
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04000243 RID: 579
		private readonly Comparison comparison;

		// Token: 0x04000244 RID: 580
		private readonly object value;
	}
}
