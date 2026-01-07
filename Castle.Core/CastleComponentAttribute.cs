using System;

namespace Castle.Core
{
	// Token: 0x02000003 RID: 3
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class CastleComponentAttribute : LifestyleAttribute
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020F0 File Offset: 0x000010F0
		public CastleComponentAttribute(string key) : this(key, null)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020FA File Offset: 0x000010FA
		public CastleComponentAttribute(string key, Type service) : this(key, service, LifestyleType.Undefined)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002105 File Offset: 0x00001105
		public CastleComponentAttribute(string key, Type service, LifestyleType lifestyle) : base(lifestyle)
		{
			this.key = key;
			this.service = service;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000211C File Offset: 0x0000111C
		public Type Service
		{
			get
			{
				return this.service;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002124 File Offset: 0x00001124
		public string Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x04000002 RID: 2
		private readonly Type service;

		// Token: 0x04000003 RID: 3
		private readonly string key;
	}
}
