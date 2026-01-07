using System;
using System.Configuration;
using System.Xml;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000016 RID: 22
	public class NamedConfigurationElement : ConfigurationElement, IObjectWithName
	{
		// Token: 0x0600009E RID: 158 RVA: 0x000033B0 File Offset: 0x000023B0
		public NamedConfigurationElement()
		{
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000033B8 File Offset: 0x000023B8
		public NamedConfigurationElement(string name)
		{
			this.Name = name;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000033C7 File Offset: 0x000023C7
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000033D9 File Offset: 0x000023D9
		[ConfigurationProperty("name", IsKey = true, DefaultValue = "Name", IsRequired = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base["name"];
			}
			set
			{
				base["name"] = value;
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000033E7 File Offset: 0x000023E7
		public void DeserializeElement(XmlReader reader)
		{
			base.DeserializeElement(reader, false);
		}

		// Token: 0x04000021 RID: 33
		public const string nameProperty = "name";
	}
}
