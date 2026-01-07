using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Practices.ObjectBuilder2.Properties
{
	// Token: 0x0200000A RID: 10
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x0600003B RID: 59 RVA: 0x000024F8 File Offset: 0x000014F8
		internal Resources()
		{
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002500 File Offset: 0x00001500
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Practices.ObjectBuilder2.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000253F File Offset: 0x0000153F
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002546 File Offset: 0x00001546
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000254E File Offset: 0x0000154E
		internal static string AmbiguousInjectionConstructor
		{
			get
			{
				return Resources.ResourceManager.GetString("AmbiguousInjectionConstructor", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002564 File Offset: 0x00001564
		internal static string BuildFailedException
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildFailedException", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000257A File Offset: 0x0000157A
		internal static string CannotConstructInterface
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotConstructInterface", Resources.resourceCulture);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002590 File Offset: 0x00001590
		internal static string CannotExtractTypeFromBuildKey
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotExtractTypeFromBuildKey", Resources.resourceCulture);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000025A6 File Offset: 0x000015A6
		internal static string CannotInjectMethodWithOutParam
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectMethodWithOutParam", Resources.resourceCulture);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000025BC File Offset: 0x000015BC
		internal static string CannotInjectOpenGenericMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectOpenGenericMethod", Resources.resourceCulture);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000025D2 File Offset: 0x000015D2
		internal static string ConstructorParameterResolutionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("ConstructorParameterResolutionFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000025E8 File Offset: 0x000015E8
		internal static string KeyAlreadyPresent
		{
			get
			{
				return Resources.ResourceManager.GetString("KeyAlreadyPresent", Resources.resourceCulture);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000025FE File Offset: 0x000015FE
		internal static string MethodParameterResolutionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("MethodParameterResolutionFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002614 File Offset: 0x00001614
		internal static string MissingDependency
		{
			get
			{
				return Resources.ResourceManager.GetString("MissingDependency", Resources.resourceCulture);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0000262A File Offset: 0x0000162A
		internal static string MultipleInjectionConstructors
		{
			get
			{
				return Resources.ResourceManager.GetString("MultipleInjectionConstructors", Resources.resourceCulture);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002640 File Offset: 0x00001640
		internal static string MustHaveOpenGenericType
		{
			get
			{
				return Resources.ResourceManager.GetString("MustHaveOpenGenericType", Resources.resourceCulture);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002656 File Offset: 0x00001656
		internal static string MustHaveSameNumberOfGenericArguments
		{
			get
			{
				return Resources.ResourceManager.GetString("MustHaveSameNumberOfGenericArguments", Resources.resourceCulture);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600004C RID: 76 RVA: 0x0000266C File Offset: 0x0000166C
		internal static string NoConstructorFound
		{
			get
			{
				return Resources.ResourceManager.GetString("NoConstructorFound", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002682 File Offset: 0x00001682
		internal static string PropertyValueResolutionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("PropertyValueResolutionFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002698 File Offset: 0x00001698
		internal static string ProvidedStringArgMustNotBeEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("ProvidedStringArgMustNotBeEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x0400000E RID: 14
		private static ResourceManager resourceMan;

		// Token: 0x0400000F RID: 15
		private static CultureInfo resourceCulture;
	}
}
