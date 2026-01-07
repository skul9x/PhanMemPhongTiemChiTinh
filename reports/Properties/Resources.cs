using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace reports.Properties
{
	// Token: 0x0200006A RID: 106
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x060006B5 RID: 1717 RVA: 0x0000CD61 File Offset: 0x0000AF61
		internal Resources()
		{
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0000CD6C File Offset: 0x0000AF6C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager temp = new ResourceManager("reports.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = temp;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0000CDB8 File Offset: 0x0000AFB8
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x0000CDCF File Offset: 0x0000AFCF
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

		// Token: 0x04000001 RID: 1
		private static ResourceManager resourceMan;

		// Token: 0x04000002 RID: 2
		private static CultureInfo resourceCulture;
	}
}
