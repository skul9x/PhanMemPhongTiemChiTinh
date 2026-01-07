using System;

namespace System.Data.Common
{
	/// <summary>Specifies what types of Transact-SQL join statements are supported by the data source.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000326 RID: 806
	[Flags]
	public enum SupportedJoinOperators
	{
		/// <summary>The data source does not support join queries.</summary>
		// Token: 0x04001DBD RID: 7613
		None = 0,
		/// <summary>The data source supports inner joins.</summary>
		// Token: 0x04001DBE RID: 7614
		Inner = 1,
		/// <summary>The data source supports left outer joins.</summary>
		// Token: 0x04001DBF RID: 7615
		LeftOuter = 2,
		/// <summary>The data source supports right outer joins.</summary>
		// Token: 0x04001DC0 RID: 7616
		RightOuter = 4,
		/// <summary>The data source supports full outer joins.</summary>
		// Token: 0x04001DC1 RID: 7617
		FullOuter = 8
	}
}
