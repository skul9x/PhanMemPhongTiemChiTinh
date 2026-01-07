using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace VNS.UCs.Properties
{
	// Token: 0x02000026 RID: 38
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class Resources
	{
		// Token: 0x060002C0 RID: 704 RVA: 0x000124C2 File Offset: 0x000106C2
		internal Resources()
		{
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x000124D0 File Offset: 0x000106D0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("VNS.UCs.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0001251C File Offset: 0x0001071C
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x00012533 File Offset: 0x00010733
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

		// Token: 0x04000123 RID: 291
		private static ResourceManager resourceMan;

		// Token: 0x04000124 RID: 292
		private static CultureInfo resourceCulture;
	}
}
