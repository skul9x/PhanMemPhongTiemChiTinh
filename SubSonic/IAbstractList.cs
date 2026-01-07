using System;
using System.Data;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200004C RID: 76
	public interface IAbstractList
	{
		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003D6 RID: 982
		// (set) Token: 0x060003D7 RID: 983
		string ProviderName { get; set; }

		/// <summary>
		/// Loads the specified IDataReader.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060003D8 RID: 984
		void Load(IDataReader dataReader);

		/// <summary>
		/// Loads the specified TBL.
		/// </summary>
		/// <param name="dataTable">The data table.</param>
		// Token: 0x060003D9 RID: 985
		void Load(DataTable dataTable);

		/// <summary>
		/// Loads the and close IDataReader.
		/// </summary>
		/// <param name="dataReader">The data reader.</param>
		// Token: 0x060003DA RID: 986
		void LoadAndCloseReader(IDataReader dataReader);

		/// <summary>
		/// Sorts the specified column name.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <param name="ascending">if set to <c>true</c> [ascending].</param>
		// Token: 0x060003DB RID: 987
		void Sort(string columnName, bool ascending);

		/// <summary>
		/// Convert the list to a data table.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060003DC RID: 988
		DataTable ToDataTable();
	}
}
