using System;
using DbLinq.Vendor;

namespace DbMetal.Schema
{
	// Token: 0x02000002 RID: 2
	public static class NameAliasesLoader
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static INameAliases Load(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				try
				{
					return DbmlRenameLoader.Load(path);
				}
				catch
				{
				}
				try
				{
					return TableAlias.Load(path);
				}
				catch
				{
				}
				throw new ArgumentException("");
			}
			return null;
		}
	}
}
