using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace newLib.Properties
{
	// Token: 0x020000A4 RID: 164
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x060006FA RID: 1786 RVA: 0x00027BA3 File Offset: 0x00025DA3
		internal Resources()
		{
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00027BB0 File Offset: 0x00025DB0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("newLib.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x00027BFC File Offset: 0x00025DFC
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x00027C13 File Offset: 0x00025E13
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

		// Token: 0x040004EA RID: 1258
		private static ResourceManager resourceMan;

		// Token: 0x040004EB RID: 1259
		private static CultureInfo resourceCulture;
	}
}
