using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement.My.Resources
{
	// Token: 0x02000036 RID: 54
	[DebuggerNonUserCode]
	[StandardModule]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	[HideModuleName]
	internal sealed class Resources
	{
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00074AFC File Offset: 0x00072EFC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				bool flag = object.ReferenceEquals(Resources.resourceMan, null);
				if (flag)
				{
					ResourceManager temp = new ResourceManager("VietBaIT.HISLink.SystemManagement.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = temp;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x00074B44 File Offset: 0x00072F44
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x00074B5C File Offset: 0x00072F5C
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

		// Token: 0x040004FF RID: 1279
		private static ResourceManager resourceMan;

		// Token: 0x04000500 RID: 1280
		private static CultureInfo resourceCulture;
	}
}
