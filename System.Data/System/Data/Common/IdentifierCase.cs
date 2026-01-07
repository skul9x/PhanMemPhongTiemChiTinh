using System;

namespace System.Data.Common
{
	/// <summary>Specifies how identifiers are treated by the data source when searching the system catalog.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000303 RID: 771
	public enum IdentifierCase
	{
		/// <summary>The data source has ambiguous rules regarding identifier case and cannot discern this information.</summary>
		// Token: 0x04001D5A RID: 7514
		Unknown,
		/// <summary>The data source ignores identifier case when searching the system catalog. The identifiers "ab" and "AB" will match.</summary>
		// Token: 0x04001D5B RID: 7515
		Insensitive,
		/// <summary>The data source distinguishes identifier case when searching the system catalog. The identifiers "ab" and "AB" will not match.</summary>
		// Token: 0x04001D5C RID: 7516
		Sensitive
	}
}
