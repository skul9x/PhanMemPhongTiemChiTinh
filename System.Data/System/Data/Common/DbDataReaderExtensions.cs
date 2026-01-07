using System;
using System.Collections.ObjectModel;

namespace System.Data.Common
{
	// Token: 0x020002E1 RID: 737
	public static class DbDataReaderExtensions
	{
		// Token: 0x06002E3A RID: 11834 RVA: 0x001260A4 File Offset: 0x001254A4
		public static ReadOnlyCollection<DbColumn> GetColumnSchema(this DbDataReader reader)
		{
			if (reader.CanGetColumnSchema())
			{
				return ((IDbColumnSchemaGenerator)reader).GetColumnSchema();
			}
			throw new NotSupportedException();
		}

		// Token: 0x06002E3B RID: 11835 RVA: 0x001260CC File Offset: 0x001254CC
		public static bool CanGetColumnSchema(this DbDataReader reader)
		{
			return reader is IDbColumnSchemaGenerator;
		}
	}
}
