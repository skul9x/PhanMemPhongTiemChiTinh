using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace xvhrk.My.Resources
{
	// Token: 0x02000014 RID: 20
	[StandardModule]
	[HideModuleName]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal sealed class Resources
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00012E80 File Offset: 0x00011280
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				bool flag = object.ReferenceEquals(Resources.resourceMan, null);
				if (flag)
				{
					ResourceManager resourceManager = new ResourceManager("xvhrk.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00012EC8 File Offset: 0x000112C8
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00012EE0 File Offset: 0x000112E0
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

		// Token: 0x04000081 RID: 129
		private static ResourceManager resourceMan;

		// Token: 0x04000082 RID: 130
		private static CultureInfo resourceCulture;
	}
}
