using System;

namespace System.Data.Odbc
{
	/// <summary>Provides static values that are used for the column names in the <see cref="T:System.Data.Odbc.OdbcMetaDataCollectionNames" /> objects contained in the <see cref="T:System.Data.DataTable" />. The <see cref="T:System.Data.DataTable" /> is created by the GetSchema method.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020002A4 RID: 676
	public static class OdbcMetaDataColumnNames
	{
		/// <summary>Used by the GetSchema method to create the BooleanFalseLiteral column.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001AAC RID: 6828
		public static readonly string BooleanFalseLiteral = "BooleanFalseLiteral";

		/// <summary>Used by the GetSchema method to create the BooleanTrueLiteral column.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001AAD RID: 6829
		public static readonly string BooleanTrueLiteral = "BooleanTrueLiteral";

		/// <summary>Used by the GetSchema method to create the SQLType column. </summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001AAE RID: 6830
		public static readonly string SQLType = "SQLType";
	}
}
