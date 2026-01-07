using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace xvlibs.Properties
{
	// Token: 0x0200005D RID: 93
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class Resources
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x0000F819 File Offset: 0x0000DA19
		internal Resources()
		{
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000F824 File Offset: 0x0000DA24
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("xvlibs.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000F870 File Offset: 0x0000DA70
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0000F887 File Offset: 0x0000DA87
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

		// Token: 0x0400029F RID: 671
		private static ResourceManager resourceMan;

		// Token: 0x040002A0 RID: 672
		private static CultureInfo resourceCulture;
	}
}
