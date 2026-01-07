using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x02000114 RID: 276
	public sealed class ObjectReferenceIdentity : IEqualityComparer<object>
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000A448 File Offset: 0x00008648
		public static IEqualityComparer<object> Default
		{
			get
			{
				return ObjectReferenceIdentity._default;
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000A44F File Offset: 0x0000864F
		public bool Equals(object x, object y)
		{
			return object.ReferenceEquals(x, y);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000A458 File Offset: 0x00008658
		public int GetHashCode(object obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}

		// Token: 0x04000083 RID: 131
		private static readonly IEqualityComparer<object> _default = new ObjectReferenceIdentity();
	}
}
