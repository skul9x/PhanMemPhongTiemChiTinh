using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Properties
{
	// Token: 0x0200003A RID: 58
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x06000191 RID: 401 RVA: 0x0000677C File Offset: 0x0000577C
		internal Resources()
		{
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00006784 File Offset: 0x00005784
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Practices.EnterpriseLibrary.Data.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000193 RID: 403 RVA: 0x000067C3 File Offset: 0x000057C3
		// (set) Token: 0x06000194 RID: 404 RVA: 0x000067CA File Offset: 0x000057CA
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000195 RID: 405 RVA: 0x000067D2 File Offset: 0x000057D2
		internal static string BlockName
		{
			get
			{
				return Resources.ResourceManager.GetString("BlockName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000196 RID: 406 RVA: 0x000067E8 File Offset: 0x000057E8
		internal static string CommandExecutedCounterHelpResource
		{
			get
			{
				return Resources.ResourceManager.GetString("CommandExecutedCounterHelpResource", Resources.resourceCulture);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000197 RID: 407 RVA: 0x000067FE File Offset: 0x000057FE
		internal static string CommandFailedCounterHelpResource
		{
			get
			{
				return Resources.ResourceManager.GetString("CommandFailedCounterHelpResource", Resources.resourceCulture);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00006814 File Offset: 0x00005814
		internal static string ConfigurationFailureCreatingDatabase
		{
			get
			{
				return Resources.ResourceManager.GetString("ConfigurationFailureCreatingDatabase", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000682A File Offset: 0x0000582A
		internal static string ConnectionFailedCounterHelpResource
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionFailedCounterHelpResource", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00006840 File Offset: 0x00005840
		internal static string ConnectionOpenedCounterHelpResource
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionOpenedCounterHelpResource", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00006856 File Offset: 0x00005856
		internal static string CounterCategoryHelpResourceName
		{
			get
			{
				return Resources.ResourceManager.GetString("CounterCategoryHelpResourceName", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000686C File Offset: 0x0000586C
		internal static string ErrorConnectionFailedExtraInformation
		{
			get
			{
				return Resources.ResourceManager.GetString("ErrorConnectionFailedExtraInformation", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00006882 File Offset: 0x00005882
		internal static string ErrorConnectionFailedMessage
		{
			get
			{
				return Resources.ResourceManager.GetString("ErrorConnectionFailedMessage", Resources.resourceCulture);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00006898 File Offset: 0x00005898
		internal static string ExceptionCommandNotSqlCommand
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionCommandNotSqlCommand", Resources.resourceCulture);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000068AE File Offset: 0x000058AE
		internal static string ExceptionDatabaseTypeDoesNotHaveAssemblerAttribute
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionDatabaseTypeDoesNotHaveAssemblerAttribute", Resources.resourceCulture);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x000068C4 File Offset: 0x000058C4
		internal static string ExceptionDatabaseTypeDoesNotHaveRequiredConfigurationTypeAttribute
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionDatabaseTypeDoesNotHaveRequiredConfigurationTypeAttribute", Resources.resourceCulture);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x000068DA File Offset: 0x000058DA
		internal static string ExceptionMessageParameterMatchFailure
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionMessageParameterMatchFailure", Resources.resourceCulture);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x000068F0 File Offset: 0x000058F0
		internal static string ExceptionMessageUpdateDataSetArgumentFailure
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionMessageUpdateDataSetArgumentFailure", Resources.resourceCulture);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00006906 File Offset: 0x00005906
		internal static string ExceptionMessageUpdateDataSetRowFailure
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionMessageUpdateDataSetRowFailure", Resources.resourceCulture);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000691C File Offset: 0x0000591C
		internal static string ExceptionNoDatabaseDefined
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNoDatabaseDefined", Resources.resourceCulture);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00006932 File Offset: 0x00005932
		internal static string ExceptionNoProviderDefinedForConnectionString
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNoProviderDefinedForConnectionString", Resources.resourceCulture);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00006948 File Offset: 0x00005948
		internal static string ExceptionNullOrEmptyString
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNullOrEmptyString", Resources.resourceCulture);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000695E File Offset: 0x0000595E
		internal static string ExceptionParameterDiscoveryNotSupportedOnGenericDatabase
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionParameterDiscoveryNotSupportedOnGenericDatabase", Resources.resourceCulture);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00006974 File Offset: 0x00005974
		internal static string ExceptionTableNameArrayEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionTableNameArrayEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000698A File Offset: 0x0000598A
		internal static string ExceptionTypeNotDatabaseAssembler
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionTypeNotDatabaseAssembler", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000069A0 File Offset: 0x000059A0
		internal static string Password
		{
			get
			{
				return Resources.ResourceManager.GetString("Password", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001AB RID: 427 RVA: 0x000069B6 File Offset: 0x000059B6
		internal static string TotalCommandsExecutedHelpResource
		{
			get
			{
				return Resources.ResourceManager.GetString("TotalCommandsExecutedHelpResource", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001AC RID: 428 RVA: 0x000069CC File Offset: 0x000059CC
		internal static string TotalCommandsFailedHelpResource
		{
			get
			{
				return Resources.ResourceManager.GetString("TotalCommandsFailedHelpResource", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000069E2 File Offset: 0x000059E2
		internal static string TotalConnectionFailedHelpResource
		{
			get
			{
				return Resources.ResourceManager.GetString("TotalConnectionFailedHelpResource", Resources.resourceCulture);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000069F8 File Offset: 0x000059F8
		internal static string TotalConnectionOpenedHelpResource
		{
			get
			{
				return Resources.ResourceManager.GetString("TotalConnectionOpenedHelpResource", Resources.resourceCulture);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00006A0E File Offset: 0x00005A0E
		internal static string UserName
		{
			get
			{
				return Resources.ResourceManager.GetString("UserName", Resources.resourceCulture);
			}
		}

		// Token: 0x04000060 RID: 96
		private static ResourceManager resourceMan;

		// Token: 0x04000061 RID: 97
		private static CultureInfo resourceCulture;
	}
}
