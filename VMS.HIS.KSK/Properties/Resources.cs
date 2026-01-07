using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace VMS.HIS.KSK.Properties
{
	// Token: 0x0200000A RID: 10
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x06000064 RID: 100 RVA: 0x0000D862 File Offset: 0x0000BA62
		internal Resources()
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000D870 File Offset: 0x0000BA70
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager temp = new ResourceManager("VMS.HIS.KSK.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = temp;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000D8BC File Offset: 0x0000BABC
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000D8D3 File Offset: 0x0000BAD3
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

		// Token: 0x0400009E RID: 158
		private static ResourceManager resourceMan;

		// Token: 0x0400009F RID: 159
		private static CultureInfo resourceCulture;
	}
}
