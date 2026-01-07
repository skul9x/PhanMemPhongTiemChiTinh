using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000079 RID: 121
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class AssemblerAttribute : Attribute
	{
		// Token: 0x06000320 RID: 800 RVA: 0x00008FB5 File Offset: 0x00007FB5
		public AssemblerAttribute(Type assemblerType)
		{
			if (assemblerType == null)
			{
				throw new ArgumentNullException("assemblerType");
			}
			this.assemblerType = assemblerType;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00008FD2 File Offset: 0x00007FD2
		public Type AssemblerType
		{
			get
			{
				return this.assemblerType;
			}
		}

		// Token: 0x040000DE RID: 222
		private Type assemblerType;
	}
}
