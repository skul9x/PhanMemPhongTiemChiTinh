using System;

namespace System.Data.Common
{
	// Token: 0x020002F8 RID: 760
	internal class DbProviderFactoryConfigSection
	{
		// Token: 0x06003072 RID: 12402 RVA: 0x0012E7CC File Offset: 0x0012DBCC
		public DbProviderFactoryConfigSection(Type FactoryType, string FactoryName, string FactoryDescription)
		{
			try
			{
				this.factType = FactoryType;
				this.name = FactoryName;
				this.invariantName = this.factType.Namespace.ToString();
				this.description = FactoryDescription;
				this.assemblyQualifiedName = this.factType.AssemblyQualifiedName.ToString();
			}
			catch
			{
				this.factType = null;
				this.name = string.Empty;
				this.invariantName = string.Empty;
				this.description = string.Empty;
				this.assemblyQualifiedName = string.Empty;
			}
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x0012E874 File Offset: 0x0012DC74
		public DbProviderFactoryConfigSection(string FactoryName, string FactoryInvariantName, string FactoryDescription, string FactoryAssemblyQualifiedName)
		{
			this.factType = null;
			this.name = FactoryName;
			this.invariantName = FactoryInvariantName;
			this.description = FactoryDescription;
			this.assemblyQualifiedName = FactoryAssemblyQualifiedName;
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x0012E8AC File Offset: 0x0012DCAC
		public bool IsNull()
		{
			return this.factType == null && this.invariantName == string.Empty;
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x0012E8DC File Offset: 0x0012DCDC
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06003076 RID: 12406 RVA: 0x0012E8F0 File Offset: 0x0012DCF0
		public string InvariantName
		{
			get
			{
				return this.invariantName;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06003077 RID: 12407 RVA: 0x0012E904 File Offset: 0x0012DD04
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06003078 RID: 12408 RVA: 0x0012E918 File Offset: 0x0012DD18
		public string AssemblyQualifiedName
		{
			get
			{
				return this.assemblyQualifiedName;
			}
		}

		// Token: 0x04001D34 RID: 7476
		private Type factType;

		// Token: 0x04001D35 RID: 7477
		private string name;

		// Token: 0x04001D36 RID: 7478
		private string invariantName;

		// Token: 0x04001D37 RID: 7479
		private string description;

		// Token: 0x04001D38 RID: 7480
		private string assemblyQualifiedName;
	}
}
