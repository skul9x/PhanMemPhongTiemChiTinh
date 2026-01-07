using System;

namespace System.Data.OleDb
{
	/// <summary>Provides a list of constants for use with the GetSchema method to retrieve metadata collections.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000256 RID: 598
	public static class OleDbMetaDataCollectionNames
	{
		/// <summary>A constant for use with the GetSchema method that represents the Catalogs collection.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400173E RID: 5950
		public static readonly string Catalogs = "Catalogs";

		/// <summary>A constant for use with the GetSchema method that represents the Collations collection.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400173F RID: 5951
		public static readonly string Collations = "Collations";

		/// <summary>A constant for use with the GetSchema method that represents the Columns collection.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001740 RID: 5952
		public static readonly string Columns = "Columns";

		/// <summary>A constant for use with the GetSchema method that represents the Indexes collection.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001741 RID: 5953
		public static readonly string Indexes = "Indexes";

		/// <summary>A constant for use with the GetSchema method that represents the Procedures collection.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001742 RID: 5954
		public static readonly string Procedures = "Procedures";

		/// <summary>A constant for use with the GetSchema method that represents the ProcedureColumns collection.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001743 RID: 5955
		public static readonly string ProcedureColumns = "ProcedureColumns";

		/// <summary>A constant for use with the GetSchema method that represents the ProcedureParameters collection.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001744 RID: 5956
		public static readonly string ProcedureParameters = "ProcedureParameters";

		/// <summary>A constant for use with the GetSchema method that represents the Tables collection.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001745 RID: 5957
		public static readonly string Tables = "Tables";

		/// <summary>A constant for use with the GetSchema method that represents the Views collection. </summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001746 RID: 5958
		public static readonly string Views = "Views";
	}
}
