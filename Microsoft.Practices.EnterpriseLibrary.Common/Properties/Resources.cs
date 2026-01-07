using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Properties
{
	// Token: 0x0200000F RID: 15
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00002678 File Offset: 0x00001678
		internal Resources()
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002680 File Offset: 0x00001680
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Practices.EnterpriseLibrary.Common.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000026BF File Offset: 0x000016BF
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000026C6 File Offset: 0x000016C6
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000026CE File Offset: 0x000016CE
		internal static string EventLogEntryExceptionTemplate
		{
			get
			{
				return Resources.ResourceManager.GetString("EventLogEntryExceptionTemplate", Resources.resourceCulture);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000026E4 File Offset: 0x000016E4
		internal static string EventLogEntryHeaderTemplate
		{
			get
			{
				return Resources.ResourceManager.GetString("EventLogEntryHeaderTemplate", Resources.resourceCulture);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000026FA File Offset: 0x000016FA
		internal static string ExceptionArgumentShouldDeriveFromIDictionary
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionArgumentShouldDeriveFromIDictionary", Resources.resourceCulture);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002710 File Offset: 0x00001710
		internal static string ExceptionArgumentShouldDeriveFromIList
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionArgumentShouldDeriveFromIList", Resources.resourceCulture);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002726 File Offset: 0x00001726
		internal static string ExceptionAssemblerAttributeNotSet
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAssemblerAttributeNotSet", Resources.resourceCulture);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000273C File Offset: 0x0000173C
		internal static string ExceptionAssemblerTypeNotCompatible
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionAssemblerTypeNotCompatible", Resources.resourceCulture);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002752 File Offset: 0x00001752
		internal static string ExceptionBaseConfigurationSourceElementIsInvalid
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionBaseConfigurationSourceElementIsInvalid", Resources.resourceCulture);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002768 File Offset: 0x00001768
		internal static string ExceptionCannotAddParametersAfterDispose
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionCannotAddParametersAfterDispose", Resources.resourceCulture);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000277E File Offset: 0x0000177E
		internal static string ExceptionCanNotConvertType
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionCanNotConvertType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002794 File Offset: 0x00001794
		internal static string ExceptionCannotFinish
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionCannotFinish", Resources.resourceCulture);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000027AA File Offset: 0x000017AA
		internal static string ExceptionConfigurationFileNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionConfigurationFileNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000027C0 File Offset: 0x000017C0
		internal static string ExceptionConfigurationLoadFileNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionConfigurationLoadFileNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000027D6 File Offset: 0x000017D6
		internal static string ExceptionConfigurationObjectIsNotCustomProviderData
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionConfigurationObjectIsNotCustomProviderData", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000027EC File Offset: 0x000017EC
		internal static string ExceptionConfigurationObjectWithTypeDoesNotHaveTypeSet
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionConfigurationObjectWithTypeDoesNotHaveTypeSet", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002802 File Offset: 0x00001802
		internal static string ExceptionConfigurationSourceSectionNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionConfigurationSourceSectionNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002818 File Offset: 0x00001818
		internal static string ExceptionContainerPolicyCreatorAttributeNotPresent
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionContainerPolicyCreatorAttributeNotPresent", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0000282E File Offset: 0x0000182E
		internal static string ExceptionCustomFactoryAttributeNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionCustomFactoryAttributeNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002844 File Offset: 0x00001844
		internal static string ExceptionCustomProviderTypeDoesNotHaveTheRequiredConstructor
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionCustomProviderTypeDoesNotHaveTheRequiredConstructor", Resources.resourceCulture);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004B RID: 75 RVA: 0x0000285A File Offset: 0x0000185A
		internal static string ExceptionEventRaisingFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionEventRaisingFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002870 File Offset: 0x00001870
		internal static string ExceptionFactoryMethodHasInvalidReturnType
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionFactoryMethodHasInvalidReturnType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002886 File Offset: 0x00001886
		internal static string ExceptionInvalidType
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionInvalidType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000289C File Offset: 0x0000189C
		internal static string ExceptionMustBeNameTypeConfigurationElement
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionMustBeNameTypeConfigurationElement", Resources.resourceCulture);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000028B2 File Offset: 0x000018B2
		internal static string ExceptionMustHaveNoArgsConstructor
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionMustHaveNoArgsConstructor", Resources.resourceCulture);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000028C8 File Offset: 0x000018C8
		internal static string ExceptionMustImplementIContainerPolicyCreator
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionMustImplementIContainerPolicyCreator", Resources.resourceCulture);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000028DE File Offset: 0x000018DE
		internal static string ExceptionNamedConfigurationNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNamedConfigurationNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000028F4 File Offset: 0x000018F4
		internal static string ExceptionNoConfigurationElementAttribute
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNoConfigurationElementAttribute", Resources.resourceCulture);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000053 RID: 83 RVA: 0x0000290A File Offset: 0x0000190A
		internal static string ExceptionNoConfigurationObjectPolicySet
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNoConfigurationObjectPolicySet", Resources.resourceCulture);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002920 File Offset: 0x00001920
		internal static string ExceptionNoMatchingConstructorFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNoMatchingConstructorFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002936 File Offset: 0x00001936
		internal static string ExceptionNoMethodAnnotatedForInjectionFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNoMethodAnnotatedForInjectionFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000294C File Offset: 0x0000194C
		internal static string ExceptionNoSuitableFactoryMethodFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNoSuitableFactoryMethodFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002962 File Offset: 0x00001962
		internal static string ExceptionNoTypeAttribute
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNoTypeAttribute", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002978 File Offset: 0x00001978
		internal static string ExceptionParameterNotAnnotatedForInjection
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionParameterNotAnnotatedForInjection", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000298E File Offset: 0x0000198E
		internal static string ExceptionPerformanceCounterRedefined
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionPerformanceCounterRedefined", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000029A4 File Offset: 0x000019A4
		internal static string ExceptionPolicyBuilderFinished
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionPolicyBuilderFinished", Resources.resourceCulture);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000029BA File Offset: 0x000019BA
		internal static string ExceptionPolicyBuilderStillWaitingForPropertyPolicy
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionPolicyBuilderStillWaitingForPropertyPolicy", Resources.resourceCulture);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000029D0 File Offset: 0x000019D0
		internal static string ExceptionPropertyAccessExpressionNotPropertyAccess
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionPropertyAccessExpressionNotPropertyAccess", Resources.resourceCulture);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000029E6 File Offset: 0x000019E6
		internal static string ExceptionPropertyNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionPropertyNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000029FC File Offset: 0x000019FC
		internal static string ExceptionRetrievalAttributeNotFound
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionRetrievalAttributeNotFound", Resources.resourceCulture);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002A12 File Offset: 0x00001A12
		internal static string ExceptionSourcePropertyDoesNotExist
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionSourcePropertyDoesNotExist", Resources.resourceCulture);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002A28 File Offset: 0x00001A28
		internal static string ExceptionStringNullOrEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionStringNullOrEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002A3E File Offset: 0x00001A3E
		internal static string ExceptionSuppliedCreationExpressionIsNotNewExpression
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionSuppliedCreationExpressionIsNotNewExpression", Resources.resourceCulture);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002A54 File Offset: 0x00001A54
		internal static string ExceptionSystemSourceNotDefined
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionSystemSourceNotDefined", Resources.resourceCulture);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00002A6A File Offset: 0x00001A6A
		internal static string ExceptionTheSpecifiedDefaultProviderDoesNotExistInConfiguration
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionTheSpecifiedDefaultProviderDoesNotExistInConfiguration", Resources.resourceCulture);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002A80 File Offset: 0x00001A80
		internal static string ExceptionTypeCouldNotBeCreated
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionTypeCouldNotBeCreated", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002A96 File Offset: 0x00001A96
		internal static string ExceptionTypeNotCustomFactory
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionTypeNotCustomFactory", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002AAC File Offset: 0x00001AAC
		internal static string ExceptionTypeNotNameMapper
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionTypeNotNameMapper", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002AC2 File Offset: 0x00001AC2
		internal static string ExceptionTypeNotRetriever
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionTypeNotRetriever", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002AD8 File Offset: 0x00001AD8
		internal static string ExceptionUnableToMatchConstructorToConfigurationObject
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionUnableToMatchConstructorToConfigurationObject", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002AEE File Offset: 0x00001AEE
		internal static string ExceptionUnexpectedType
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionUnexpectedType", Resources.resourceCulture);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002B04 File Offset: 0x00001B04
		internal static string ExceptionUnknownResolveMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionUnknownResolveMethod", Resources.resourceCulture);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002B1A File Offset: 0x00001B1A
		internal static string FileConfigurationSourceName
		{
			get
			{
				return Resources.ResourceManager.GetString("FileConfigurationSourceName", Resources.resourceCulture);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002B30 File Offset: 0x00001B30
		internal static string SystemConfigurationSourceName
		{
			get
			{
				return Resources.ResourceManager.GetString("SystemConfigurationSourceName", Resources.resourceCulture);
			}
		}

		// Token: 0x04000012 RID: 18
		private static ResourceManager resourceMan;

		// Token: 0x04000013 RID: 19
		private static CultureInfo resourceCulture;
	}
}
