using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties
{
	// Token: 0x02000065 RID: 101
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	internal class Resources
	{
		// Token: 0x06000269 RID: 617 RVA: 0x00007ACA File Offset: 0x00006ACA
		internal Resources()
		{
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00007AD4 File Offset: 0x00006AD4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00007B13 File Offset: 0x00006B13
		// (set) Token: 0x0600026C RID: 620 RVA: 0x00007B1A File Offset: 0x00006B1A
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

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00007B22 File Offset: 0x00006B22
		internal static string ConfigurationElementNotInstrumentationConfigurationSection
		{
			get
			{
				return Resources.ResourceManager.GetString("ConfigurationElementNotInstrumentationConfigurationSection", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00007B38 File Offset: 0x00006B38
		internal static string ConfigurationElementOfWrongType
		{
			get
			{
				return Resources.ResourceManager.GetString("ConfigurationElementOfWrongType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00007B4E File Offset: 0x00006B4E
		internal static string CustomProviderAttributesPartName
		{
			get
			{
				return Resources.ResourceManager.GetString("CustomProviderAttributesPartName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00007B64 File Offset: 0x00006B64
		internal static string CustomProviderTypePartName
		{
			get
			{
				return Resources.ResourceManager.GetString("CustomProviderTypePartName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00007B7A File Offset: 0x00006B7A
		internal static string ExceptionAdmBuildingNoCurrentCategory
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmBuildingNoCurrentCategory", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00007B90 File Offset: 0x00006B90
		internal static string ExceptionAdmBuildingNoCurrentPolicy
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmBuildingNoCurrentPolicy", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00007BA6 File Offset: 0x00006BA6
		internal static string ExceptionAdmBuildingPolicyNotFinished
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmBuildingPolicyNotFinished", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00007BBC File Offset: 0x00006BBC
		internal static string ExceptionAdmBuildingProcessNotFinished
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmBuildingProcessNotFinished", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00007BD2 File Offset: 0x00006BD2
		internal static string ExceptionAdmDefaultValueAboveMaxValue
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmDefaultValueAboveMaxValue", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00007BE8 File Offset: 0x00006BE8
		internal static string ExceptionAdmDefaultValueBelowMinValue
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmDefaultValueBelowMinValue", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00007BFE File Offset: 0x00006BFE
		internal static string ExceptionAdmDefaultValueLongerThanMaxlen
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmDefaultValueLongerThanMaxlen", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00007C14 File Offset: 0x00006C14
		internal static string ExceptionAdmInvalidCharactersInRegistryKey
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmInvalidCharactersInRegistryKey", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00007C2A File Offset: 0x00006C2A
		internal static string ExceptionAdmInvalidDefaultValue
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmInvalidDefaultValue", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00007C40 File Offset: 0x00006C40
		internal static string ExceptionAdmInvalidMaxlen
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmInvalidMaxlen", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00007C56 File Offset: 0x00006C56
		internal static string ExceptionAdmInvalidName
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmInvalidName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00007C6C File Offset: 0x00006C6C
		internal static string ExceptionAdmInvalidSuggestion
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmInvalidSuggestion", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00007C82 File Offset: 0x00006C82
		internal static string ExceptionAdmMinValueLargerThanMaxValue
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmMinValueLargerThanMaxValue", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00007C98 File Offset: 0x00006C98
		internal static string ExceptionAdmNumericConstraintOutsideRange
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmNumericConstraintOutsideRange", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00007CAE File Offset: 0x00006CAE
		internal static string ExceptionAdmRegistryKeyPathSegmentTooLong
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmRegistryKeyPathSegmentTooLong", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00007CC4 File Offset: 0x00006CC4
		internal static string ExceptionAdmRegistryValueNameTooLong
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAdmRegistryValueNameTooLong", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00007CDA File Offset: 0x00006CDA
		internal static string ExceptionApplicationNameTooLong
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionApplicationNameTooLong", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00007CF0 File Offset: 0x00006CF0
		internal static string ExceptionArgumentEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionArgumentEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00007D06 File Offset: 0x00006D06
		internal static string ExceptionCannotLockGroupPolicy
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionCannotLockGroupPolicy", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00007D1C File Offset: 0x00006D1C
		internal static string ExceptionConfigurationLoadFileNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionConfigurationLoadFileNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00007D32 File Offset: 0x00006D32
		internal static string ExceptionErrorOnCallbackForSectionUpdate
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionErrorOnCallbackForSectionUpdate", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00007D48 File Offset: 0x00006D48
		internal static string ExceptionErrorWhileOverriding
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionErrorWhileOverriding", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00007D5E File Offset: 0x00006D5E
		internal static string ExceptionMissingRegistryValue
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionMissingRegistryValue", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00007D74 File Offset: 0x00006D74
		internal static string ExceptionRegistryValueNotEnumValue
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionRegistryValueNotEnumValue", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00007D8A File Offset: 0x00006D8A
		internal static string ExceptionRegistryValueNotTypeName
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionRegistryValueNotTypeName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00007DA0 File Offset: 0x00006DA0
		internal static string ExceptionRegistryValueOfWrongType
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionRegistryValueOfWrongType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00007DB6 File Offset: 0x00006DB6
		internal static string ExceptionStringNullOrEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionStringNullOrEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600028C RID: 652 RVA: 0x00007DCC File Offset: 0x00006DCC
		internal static string ExceptionUnexpectedErrorProcessingSection
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionUnexpectedErrorProcessingSection", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600028D RID: 653 RVA: 0x00007DE2 File Offset: 0x00006DE2
		internal static string ExceptionUnexpectedType
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionUnexpectedType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00007DF8 File Offset: 0x00006DF8
		internal static string ExceptionWmiImplementationAttributeNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionWmiImplementationAttributeNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600028F RID: 655 RVA: 0x00007E0E File Offset: 0x00006E0E
		internal static string ExceptionWmiImplementationIncompatibleType
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionWmiImplementationIncompatibleType", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00007E24 File Offset: 0x00006E24
		internal static string ExceptionWmiImplementationInvalidTypeName
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionWmiImplementationInvalidTypeName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00007E3A File Offset: 0x00006E3A
		internal static string GroupPolicyWatcherThread
		{
			get
			{
				return Resources.ResourceManager.GetString("GroupPolicyWatcherThread", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000292 RID: 658 RVA: 0x00007E50 File Offset: 0x00006E50
		internal static string InstrumentationSectionCategoryName
		{
			get
			{
				return Resources.ResourceManager.GetString("InstrumentationSectionCategoryName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00007E66 File Offset: 0x00006E66
		internal static string InstrumentationSectionEventLoggingEnabledPartName
		{
			get
			{
				return Resources.ResourceManager.GetString("InstrumentationSectionEventLoggingEnabledPartName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000294 RID: 660 RVA: 0x00007E7C File Offset: 0x00006E7C
		internal static string InstrumentationSectionPerformanceCountersEnabledPartName
		{
			get
			{
				return Resources.ResourceManager.GetString("InstrumentationSectionPerformanceCountersEnabledPartName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00007E92 File Offset: 0x00006E92
		internal static string InstrumentationSectionPolicyName
		{
			get
			{
				return Resources.ResourceManager.GetString("InstrumentationSectionPolicyName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00007EA8 File Offset: 0x00006EA8
		internal static string InstrumentationSectionWmiEnabledPartName
		{
			get
			{
				return Resources.ResourceManager.GetString("InstrumentationSectionWmiEnabledPartName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00007EBE File Offset: 0x00006EBE
		internal static string ManageableConfigurationSourceName
		{
			get
			{
				return Resources.ResourceManager.GetString("ManageableConfigurationSourceName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00007ED4 File Offset: 0x00006ED4
		internal static string ManageableConfigurationSourceUpdateNotAvailable
		{
			get
			{
				return Resources.ResourceManager.GetString("ManageableConfigurationSourceUpdateNotAvailable", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00007EEA File Offset: 0x00006EEA
		internal static string NoneListItem
		{
			get
			{
				return Resources.ResourceManager.GetString("NoneListItem", Resources.resourceCulture);
			}
		}

		// Token: 0x040000C4 RID: 196
		private static ResourceManager resourceMan;

		// Token: 0x040000C5 RID: 197
		private static CultureInfo resourceCulture;
	}
}
