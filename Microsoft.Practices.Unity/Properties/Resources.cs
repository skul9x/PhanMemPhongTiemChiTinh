using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Practices.Unity.Properties
{
	// Token: 0x02000036 RID: 54
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x06000129 RID: 297 RVA: 0x0000467D File Offset: 0x0000367D
		internal Resources()
		{
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00004688 File Offset: 0x00003688
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Practices.Unity.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600012B RID: 299 RVA: 0x000046C7 File Offset: 0x000036C7
		// (set) Token: 0x0600012C RID: 300 RVA: 0x000046CE File Offset: 0x000036CE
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000046D6 File Offset: 0x000036D6
		internal static string ArgumentMustNotBeEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("ArgumentMustNotBeEmpty", Resources.resourceCulture);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000046EC File Offset: 0x000036EC
		internal static string CannotInjectGenericMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectGenericMethod", Resources.resourceCulture);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00004702 File Offset: 0x00003702
		internal static string CannotInjectIndexer
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectIndexer", Resources.resourceCulture);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00004718 File Offset: 0x00003718
		internal static string CannotInjectMethodWithOutParams
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectMethodWithOutParams", Resources.resourceCulture);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000472E File Offset: 0x0000372E
		internal static string CannotInjectMethodWithRefParams
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectMethodWithRefParams", Resources.resourceCulture);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00004744 File Offset: 0x00003744
		internal static string CannotInjectStaticMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectStaticMethod", Resources.resourceCulture);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000475A File Offset: 0x0000375A
		internal static string LifetimeManagerInUse
		{
			get
			{
				return Resources.ResourceManager.GetString("LifetimeManagerInUse", Resources.resourceCulture);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004770 File Offset: 0x00003770
		internal static string NoMatchingGenericArgument
		{
			get
			{
				return Resources.ResourceManager.GetString("NoMatchingGenericArgument", Resources.resourceCulture);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00004786 File Offset: 0x00003786
		internal static string NoSuchConstructor
		{
			get
			{
				return Resources.ResourceManager.GetString("NoSuchConstructor", Resources.resourceCulture);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000479C File Offset: 0x0000379C
		internal static string NoSuchMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("NoSuchMethod", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000047B2 File Offset: 0x000037B2
		internal static string NoSuchProperty
		{
			get
			{
				return Resources.ResourceManager.GetString("NoSuchProperty", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000047C8 File Offset: 0x000037C8
		internal static string NotAGenericType
		{
			get
			{
				return Resources.ResourceManager.GetString("NotAGenericType", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000139 RID: 313 RVA: 0x000047DE File Offset: 0x000037DE
		internal static string NotAnArrayTypeWithRankOne
		{
			get
			{
				return Resources.ResourceManager.GetString("NotAnArrayTypeWithRankOne", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000047F4 File Offset: 0x000037F4
		internal static string PropertyNotSettable
		{
			get
			{
				return Resources.ResourceManager.GetString("PropertyNotSettable", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000480A File Offset: 0x0000380A
		internal static string PropertyTypeMismatch
		{
			get
			{
				return Resources.ResourceManager.GetString("PropertyTypeMismatch", Resources.resourceCulture);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00004820 File Offset: 0x00003820
		internal static string ResolutionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("ResolutionFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00004836 File Offset: 0x00003836
		internal static string TypesAreNotAssignable
		{
			get
			{
				return Resources.ResourceManager.GetString("TypesAreNotAssignable", Resources.resourceCulture);
			}
		}

		// Token: 0x0400003C RID: 60
		private static ResourceManager resourceMan;

		// Token: 0x0400003D RID: 61
		private static CultureInfo resourceCulture;
	}
}
