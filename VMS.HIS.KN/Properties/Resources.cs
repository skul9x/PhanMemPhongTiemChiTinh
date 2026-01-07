using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace VMS.HIS.KN.Properties
{
	// Token: 0x02000010 RID: 16
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class Resources
	{
		// Token: 0x06000145 RID: 325 RVA: 0x000208C2 File Offset: 0x0001EAC2
		internal Resources()
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000208D0 File Offset: 0x0001EAD0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager temp = new ResourceManager("VMS.HIS.KN.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = temp;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0002091C File Offset: 0x0001EB1C
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00020933 File Offset: 0x0001EB33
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

		// Token: 0x040001A2 RID: 418
		private static ResourceManager resourceMan;

		// Token: 0x040001A3 RID: 419
		private static CultureInfo resourceCulture;
	}
}
