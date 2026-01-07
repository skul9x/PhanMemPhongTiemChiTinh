using System;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200003E RID: 62
	public interface IReadOnlyRecord
	{
		/// <summary>
		/// Loads the by key.
		/// </summary>
		/// <param name="keyID">The key ID.</param>
		// Token: 0x060002EE RID: 750
		void LoadByKey(object keyID);

		/// <summary>
		/// Loads the by param.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="paramValue">The param value.</param>
		// Token: 0x060002EF RID: 751
		void LoadByParam(string columnName, object paramValue);
	}
}
