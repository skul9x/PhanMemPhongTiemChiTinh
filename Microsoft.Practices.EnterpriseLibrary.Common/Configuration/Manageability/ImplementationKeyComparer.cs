using System;
using System.Collections.Generic;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000053 RID: 83
	public class ImplementationKeyComparer : IEqualityComparer<ImplementationKey>
	{
		// Token: 0x06000203 RID: 515 RVA: 0x00006A78 File Offset: 0x00005A78
		public bool Equals(ImplementationKey x, ImplementationKey y)
		{
			return (!(x.FileName != y.FileName) || (x.FileName != null && x.FileName.Equals(y.FileName, StringComparison.OrdinalIgnoreCase))) && (!(x.ApplicationName != y.ApplicationName) || (x.ApplicationName != null && x.ApplicationName.Equals(y.ApplicationName, StringComparison.OrdinalIgnoreCase))) && x.EnableGroupPolicies == y.EnableGroupPolicies;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00006B04 File Offset: 0x00005B04
		public int GetHashCode(ImplementationKey obj)
		{
			return ((obj.FileName == null) ? 0 : obj.FileName.GetHashCode()) ^ ((obj.ApplicationName == null) ? 0 : obj.ApplicationName.GetHashCode()) ^ obj.EnableGroupPolicies.GetHashCode();
		}
	}
}
