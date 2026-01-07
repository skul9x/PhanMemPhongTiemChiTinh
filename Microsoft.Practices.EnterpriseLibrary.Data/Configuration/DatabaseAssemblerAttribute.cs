using System;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration
{
	// Token: 0x02000003 RID: 3
	public sealed class DatabaseAssemblerAttribute : Attribute
	{
		// Token: 0x06000008 RID: 8 RVA: 0x000021D0 File Offset: 0x000011D0
		public DatabaseAssemblerAttribute(Type assemblerType)
		{
			if (assemblerType == null)
			{
				throw new ArgumentNullException("assemblerType");
			}
			if (!typeof(IDatabaseAssembler).IsAssignableFrom(assemblerType))
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionTypeNotDatabaseAssembler, new object[]
				{
					assemblerType
				}), "assemblerType");
			}
			this.assemblerType = assemblerType;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002230 File Offset: 0x00001230
		public Type AssemblerType
		{
			get
			{
				return this.assemblerType;
			}
		}

		// Token: 0x04000002 RID: 2
		private Type assemblerType;
	}
}
