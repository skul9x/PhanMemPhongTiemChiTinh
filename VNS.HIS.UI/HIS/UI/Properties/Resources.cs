using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace VNS.HIS.UI.Properties
{
	// Token: 0x0200012C RID: 300
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x06002102 RID: 8450 RVA: 0x00404D1D File Offset: 0x00402F1D
		internal Resources()
		{
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x00404D28 File Offset: 0x00402F28
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("VNS.HIS.UI.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x00404D74 File Offset: 0x00402F74
		// (set) Token: 0x06002105 RID: 8453 RVA: 0x00404D8B File Offset: 0x00402F8B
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

		// Token: 0x04003553 RID: 13651
		private static ResourceManager resourceMan;

		// Token: 0x04003554 RID: 13652
		private static CultureInfo resourceCulture;
	}
}
