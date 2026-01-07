using System;

namespace System.Data.OleDb
{
	/// <summary>Provides static values that are used for the column names in the <see cref="T:System.Data.OleDb.OleDbMetaDataCollectionNames" /> objects contained in the <see cref="T:System.Data.DataTable" />. The <see cref="T:System.Data.DataTable" /> is created by the GetSchema method.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000257 RID: 599
	public static class OleDbMetaDataColumnNames
	{
		/// <summary>Used by the GetSchema method to create the BooleanFalseLiteral column.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001747 RID: 5959
		public static readonly string BooleanFalseLiteral = "BooleanFalseLiteral";

		/// <summary>Used by the GetSchema method to create the BooleanTrueLiteral column.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001748 RID: 5960
		public static readonly string BooleanTrueLiteral = "BooleanTrueLiteral";

		/// <summary>Used by the GetSchema method to create the NativeDataType column.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001749 RID: 5961
		public static readonly string NativeDataType = "NativeDataType";

		/// <summary>Used by the GetSchema method to create the DateTimeDigits column. </summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400174A RID: 5962
		public static readonly string DateTimeDigits = "DateTimeDigits";
	}
}
