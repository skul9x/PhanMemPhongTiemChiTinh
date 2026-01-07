using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace newLib.Properties
{
	// Token: 0x0200006D RID: 109
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x06000305 RID: 773 RVA: 0x0001C5DE File Offset: 0x0001A7DE
		internal Resources()
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0001C5EC File Offset: 0x0001A7EC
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0001C638 File Offset: 0x0001A838
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0001C64F File Offset: 0x0001A84F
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

		// Token: 0x040002A4 RID: 676
		private static ResourceManager resourceMan;

		// Token: 0x040002A5 RID: 677
		private static CultureInfo resourceCulture;
	}
}
