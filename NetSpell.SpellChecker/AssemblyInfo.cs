using System;
using System.Globalization;
using System.Reflection;

namespace NetSpell.SpellChecker
{
	// Token: 0x0200001B RID: 27
	public class AssemblyInfo
	{
		// Token: 0x06000145 RID: 325 RVA: 0x000084A8 File Offset: 0x000074A8
		public AssemblyInfo(Type type)
		{
			this.myType = type;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000084C4 File Offset: 0x000074C4
		public string CodeBase
		{
			get
			{
				return this.myType.Assembly.CodeBase.ToString(CultureInfo.CurrentUICulture);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000084EC File Offset: 0x000074EC
		public string Company
		{
			get
			{
				object[] customAttributes = this.myType.Assembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
				AssemblyCompanyAttribute assemblyCompanyAttribute = (AssemblyCompanyAttribute)customAttributes[0];
				return assemblyCompanyAttribute.Company;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00008524 File Offset: 0x00007524
		public string Copyright
		{
			get
			{
				object[] customAttributes = this.myType.Assembly.GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
				AssemblyCopyrightAttribute assemblyCopyrightAttribute = (AssemblyCopyrightAttribute)customAttributes[0];
				return assemblyCopyrightAttribute.Copyright;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000855C File Offset: 0x0000755C
		public string Description
		{
			get
			{
				object[] customAttributes = this.myType.Assembly.GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
				AssemblyDescriptionAttribute assemblyDescriptionAttribute = (AssemblyDescriptionAttribute)customAttributes[0];
				return assemblyDescriptionAttribute.Description;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00008594 File Offset: 0x00007594
		public string FullName
		{
			get
			{
				return this.myType.Assembly.GetName().FullName.ToString(CultureInfo.CurrentUICulture);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000085C0 File Offset: 0x000075C0
		public string Name
		{
			get
			{
				return this.myType.Assembly.GetName().Name.ToString(CultureInfo.CurrentUICulture);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000085EC File Offset: 0x000075EC
		public string Product
		{
			get
			{
				object[] customAttributes = this.myType.Assembly.GetCustomAttributes(typeof(AssemblyProductAttribute), false);
				AssemblyProductAttribute assemblyProductAttribute = (AssemblyProductAttribute)customAttributes[0];
				return assemblyProductAttribute.Product;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00008624 File Offset: 0x00007624
		public string Title
		{
			get
			{
				object[] customAttributes = this.myType.Assembly.GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
				AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)customAttributes[0];
				return assemblyTitleAttribute.Title;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000865C File Offset: 0x0000765C
		public string Version
		{
			get
			{
				return this.myType.Assembly.GetName().Version.ToString();
			}
		}

		// Token: 0x0400007B RID: 123
		private Type myType;
	}
}
