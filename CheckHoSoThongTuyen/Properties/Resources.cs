using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace CheckHoSoThongTuyen.Properties
{
	// Token: 0x0200002A RID: 42
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x06000294 RID: 660 RVA: 0x00005C8F File Offset: 0x00003E8F
		internal Resources()
		{
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00005C9C File Offset: 0x00003E9C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager temp = new ResourceManager("CheckHoSoThongTuyen.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = temp;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000296 RID: 662 RVA: 0x00005CE8 File Offset: 0x00003EE8
		// (set) Token: 0x06000297 RID: 663 RVA: 0x00005CFF File Offset: 0x00003EFF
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

		// Token: 0x0400013C RID: 316
		private static ResourceManager resourceMan;

		// Token: 0x0400013D RID: 317
		private static CultureInfo resourceCulture;
	}
}
