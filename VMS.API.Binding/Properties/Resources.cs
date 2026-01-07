using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace VMS.API.Binding.Properties
{
	// Token: 0x0200001D RID: 29
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x06000199 RID: 409 RVA: 0x00005B04 File Offset: 0x00003D04
		internal Resources()
		{
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00005B10 File Offset: 0x00003D10
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("VMS.API.Binding.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00005B5C File Offset: 0x00003D5C
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00005B73 File Offset: 0x00003D73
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

		// Token: 0x040000BB RID: 187
		private static ResourceManager resourceMan;

		// Token: 0x040000BC RID: 188
		private static CultureInfo resourceCulture;
	}
}
