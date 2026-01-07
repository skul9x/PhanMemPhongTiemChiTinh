using System;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000018 RID: 24
	public class NameTypeConfigurationElement : NamedConfigurationElement, IObjectWithNameAndType, IObjectWithName
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x000033F1 File Offset: 0x000023F1
		public NameTypeConfigurationElement()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00003404 File Offset: 0x00002404
		public NameTypeConfigurationElement(string name, Type type) : base(name)
		{
			this.Type = type;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000341F File Offset: 0x0000241F
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00003437 File Offset: 0x00002437
		public Type Type
		{
			get
			{
				return (Type)this.typeConverter.ConvertFrom(this.TypeName);
			}
			set
			{
				this.TypeName = this.typeConverter.ConvertToString(value);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000344B File Offset: 0x0000244B
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x0000345D File Offset: 0x0000245D
		[ConfigurationProperty("type", IsRequired = true)]
		public string TypeName
		{
			get
			{
				return (string)base["type"];
			}
			set
			{
				base["type"] = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000346B File Offset: 0x0000246B
		internal new ConfigurationPropertyCollection Properties
		{
			get
			{
				return base.Properties;
			}
		}

		// Token: 0x04000022 RID: 34
		public const string typeProperty = "type";

		// Token: 0x04000023 RID: 35
		private AssemblyQualifiedTypeNameConverter typeConverter = new AssemblyQualifiedTypeNameConverter();
	}
}
