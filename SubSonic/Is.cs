using System;

namespace SubSonic
{
	/// <summary>
	/// This is a syntax helper for constraint based querying.
	/// </summary>
	// Token: 0x0200004E RID: 78
	public static class Is
	{
		/// <summary>
		/// Equals to.
		/// </summary>
		/// <param name="comparand">The comparand.</param>
		/// <returns></returns>
		// Token: 0x060003F4 RID: 1012 RVA: 0x00010DC1 File Offset: 0x0000EFC1
		public static IConstraint EqualTo(object comparand)
		{
			return new GenericConstraint(Comparison.Equals, comparand);
		}

		/// <summary>
		/// Not Equals to.
		/// </summary>
		/// <param name="comparand">The comparand.</param>
		/// <returns></returns>
		// Token: 0x060003F5 RID: 1013 RVA: 0x00010DCA File Offset: 0x0000EFCA
		public static IConstraint NotEqualTo(object comparand)
		{
			return new GenericConstraint(Comparison.NotEquals, comparand);
		}

		/// <summary>
		/// Like
		/// </summary>
		/// <param name="comparand">The comparand.</param>
		/// <returns></returns>
		// Token: 0x060003F6 RID: 1014 RVA: 0x00010DD3 File Offset: 0x0000EFD3
		public static IConstraint Like(object comparand)
		{
			return new GenericConstraint(Comparison.Like, comparand);
		}

		/// <summary>
		/// Not Like
		/// </summary>
		/// <param name="comparand">The comparand.</param>
		/// <returns></returns>
		// Token: 0x060003F7 RID: 1015 RVA: 0x00010DDC File Offset: 0x0000EFDC
		public static IConstraint NotLike(object comparand)
		{
			return new GenericConstraint(Comparison.NotLike, comparand);
		}

		/// <summary>
		/// Less than
		/// </summary>
		/// <param name="comparand">The comparand.</param>
		/// <returns></returns>
		// Token: 0x060003F8 RID: 1016 RVA: 0x00010DE5 File Offset: 0x0000EFE5
		public static IConstraint LessThan(object comparand)
		{
			return new GenericConstraint(Comparison.LessThan, comparand);
		}

		/// <summary>
		/// Less than or equal to.
		/// </summary>
		/// <param name="comparand">The comparand.</param>
		/// <returns></returns>
		// Token: 0x060003F9 RID: 1017 RVA: 0x00010DEE File Offset: 0x0000EFEE
		public static IConstraint LessThanOrEqualTo(object comparand)
		{
			return new GenericConstraint(Comparison.LessOrEquals, comparand);
		}

		/// <summary>
		/// Greater than
		/// </summary>
		/// <param name="comparand">The comparand.</param>
		/// <returns></returns>
		// Token: 0x060003FA RID: 1018 RVA: 0x00010DF7 File Offset: 0x0000EFF7
		public static IConstraint GreaterThan(object comparand)
		{
			return new GenericConstraint(Comparison.GreaterThan, comparand);
		}

		/// <summary>
		/// Less than or equal to.
		/// </summary>
		/// <param name="comparand">The comparand.</param>
		/// <returns></returns>
		// Token: 0x060003FB RID: 1019 RVA: 0x00010E00 File Offset: 0x0000F000
		public static IConstraint GreaterThanOrEqualTo(object comparand)
		{
			return new GenericConstraint(Comparison.GreaterOrEquals, comparand);
		}
	}
}
