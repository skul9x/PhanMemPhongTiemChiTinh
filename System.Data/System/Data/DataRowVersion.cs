using System;

namespace System.Data
{
	/// <summary>Describes the version of a <see cref="T:System.Data.DataRow" />.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000C6 RID: 198
	public enum DataRowVersion
	{
		/// <summary>The row contains its original values.</summary>
		// Token: 0x0400036F RID: 879
		Original = 256,
		/// <summary>The row contains current values.</summary>
		// Token: 0x04000370 RID: 880
		Current = 512,
		/// <summary>The row contains a proposed value.</summary>
		// Token: 0x04000371 RID: 881
		Proposed = 1024,
		/// <summary>The default version of <see cref="T:System.Data.DataRowState" />. For a DataRowState value of Added, Modified or Deleted, the default version is Current. For a <see cref="T:System.Data.DataRowState" /> value of Detached, the version is Proposed.</summary>
		// Token: 0x04000372 RID: 882
		Default = 1536
	}
}
