using System;

namespace System.Data.SqlClient
{
	/// <summary>Specifies how rows of data are sorted.</summary>
	// Token: 0x02000232 RID: 562
	public enum SortOrder
	{
		/// <summary>The default. No sort order is specified.</summary>
		// Token: 0x04001527 RID: 5415
		Unspecified = -1,
		/// <summary>Rows are sorted in ascending order.</summary>
		// Token: 0x04001528 RID: 5416
		Ascending,
		/// <summary>Rows are sorted in descending order.</summary>
		// Token: 0x04001529 RID: 5417
		Descending
	}
}
