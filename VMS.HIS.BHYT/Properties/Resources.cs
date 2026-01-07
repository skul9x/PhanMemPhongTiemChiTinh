using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace VMS.HIS.BHYT.Properties
{
	// Token: 0x0200000F RID: 15
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x060000AB RID: 171 RVA: 0x0001F66F File Offset: 0x0001D86F
		internal Resources()
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000AC RID: 172 RVA: 0x0001F67C File Offset: 0x0001D87C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("VMS.HIS.BHYT.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0001F6C8 File Offset: 0x0001D8C8
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0001F6DF File Offset: 0x0001D8DF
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

		// Token: 0x0400014B RID: 331
		private static ResourceManager resourceMan;

		// Token: 0x0400014C RID: 332
		private static CultureInfo resourceCulture;
	}
}
