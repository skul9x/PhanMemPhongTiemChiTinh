using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Oracle
{
	// Token: 0x02000032 RID: 50
	internal sealed class ParameterTypeRegistry
	{
		// Token: 0x06000148 RID: 328 RVA: 0x00005EEA File Offset: 0x00004EEA
		internal ParameterTypeRegistry(string commandText)
		{
			this.commandText = commandText;
			this.parameterTypes = new Dictionary<string, DbType>();
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00005F04 File Offset: 0x00004F04
		internal void RegisterParameterType(string parameterName, DbType parameterType)
		{
			this.parameterTypes[parameterName] = parameterType;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00005F13 File Offset: 0x00004F13
		internal bool HasRegisteredParameterType(string parameterName)
		{
			return this.parameterTypes.ContainsKey(parameterName);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00005F21 File Offset: 0x00004F21
		internal DbType GetRegisteredParameterType(string parameterName)
		{
			return this.parameterTypes[parameterName];
		}

		// Token: 0x04000057 RID: 87
		private string commandText;

		// Token: 0x04000058 RID: 88
		private IDictionary<string, DbType> parameterTypes;
	}
}
