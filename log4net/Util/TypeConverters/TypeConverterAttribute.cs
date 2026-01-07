using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000082 RID: 130
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Interface)]
	public sealed class TypeConverterAttribute : Attribute
	{
		// Token: 0x0600036F RID: 879 RVA: 0x0000B18F File Offset: 0x0000A18F
		public TypeConverterAttribute()
		{
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000B197 File Offset: 0x0000A197
		public TypeConverterAttribute(string typeName)
		{
			this.m_typeName = typeName;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000B1A6 File Offset: 0x0000A1A6
		public TypeConverterAttribute(Type converterType)
		{
			this.m_typeName = SystemInfo.AssemblyQualifiedName(converterType);
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000B1BA File Offset: 0x0000A1BA
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0000B1C2 File Offset: 0x0000A1C2
		public string ConverterTypeName
		{
			get
			{
				return this.m_typeName;
			}
			set
			{
				this.m_typeName = value;
			}
		}

		// Token: 0x0400012B RID: 299
		private string m_typeName;
	}
}
