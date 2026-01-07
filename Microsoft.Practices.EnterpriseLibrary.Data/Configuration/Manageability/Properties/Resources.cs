using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability.Properties
{
	// Token: 0x02000010 RID: 16
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	internal class Resources
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00002FFB File Offset: 0x00001FFB
		internal Resources()
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003004 File Offset: 0x00002004
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003043 File Offset: 0x00002043
		// (set) Token: 0x06000058 RID: 88 RVA: 0x0000304A File Offset: 0x0000204A
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003052 File Offset: 0x00002052
		internal static string ConnectionStringConnectionStringPartName
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionStringConnectionStringPartName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003068 File Offset: 0x00002068
		internal static string ConnectionStringPolicyNameTemplate
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionStringPolicyNameTemplate", Resources.resourceCulture);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0000307E File Offset: 0x0000207E
		internal static string ConnectionStringProviderNamePartName
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionStringProviderNamePartName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003094 File Offset: 0x00002094
		internal static string ConnectionStringsCategoryName
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionStringsCategoryName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000030AA File Offset: 0x000020AA
		internal static string DatabaseCategoryName
		{
			get
			{
				return Resources.ResourceManager.GetString("DatabaseCategoryName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000030C0 File Offset: 0x000020C0
		internal static string DatabaseSettingsDefaultDatabasePartName
		{
			get
			{
				return Resources.ResourceManager.GetString("DatabaseSettingsDefaultDatabasePartName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000030D6 File Offset: 0x000020D6
		internal static string DatabaseSettingsPolicyName
		{
			get
			{
				return Resources.ResourceManager.GetString("DatabaseSettingsPolicyName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000030EC File Offset: 0x000020EC
		internal static string OracleConnectionPackagesPartName
		{
			get
			{
				return Resources.ResourceManager.GetString("OracleConnectionPackagesPartName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003102 File Offset: 0x00002102
		internal static string OracleConnectionPolicyNameTemplate
		{
			get
			{
				return Resources.ResourceManager.GetString("OracleConnectionPolicyNameTemplate", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003118 File Offset: 0x00002118
		internal static string OracleConnectionsCategoryName
		{
			get
			{
				return Resources.ResourceManager.GetString("OracleConnectionsCategoryName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000312E File Offset: 0x0000212E
		internal static string ProviderMappingDatabaseTypePartName
		{
			get
			{
				return Resources.ResourceManager.GetString("ProviderMappingDatabaseTypePartName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003144 File Offset: 0x00002144
		internal static string ProviderMappingPolicyNameTemplate
		{
			get
			{
				return Resources.ResourceManager.GetString("ProviderMappingPolicyNameTemplate", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000315A File Offset: 0x0000215A
		internal static string ProviderMappingsCategoryName
		{
			get
			{
				return Resources.ResourceManager.GetString("ProviderMappingsCategoryName", Resources.resourceCulture);
			}
		}

		// Token: 0x04000016 RID: 22
		private static ResourceManager resourceMan;

		// Token: 0x04000017 RID: 23
		private static CultureInfo resourceCulture;
	}
}
