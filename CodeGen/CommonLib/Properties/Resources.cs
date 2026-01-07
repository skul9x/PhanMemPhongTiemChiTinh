using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace CommonLib.Properties
{
	// Token: 0x02000030 RID: 48
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[DebuggerNonUserCode]
	internal class Resources
	{
		// Token: 0x060001FF RID: 511 RVA: 0x0000E103 File Offset: 0x0000C303
		internal Resources()
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000E110 File Offset: 0x0000C310
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("CommonLib.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000E15C File Offset: 0x0000C35C
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000E173 File Offset: 0x0000C373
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

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000E17C File Offset: 0x0000C37C
		internal static Bitmap _121
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("121", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x04000085 RID: 133
		private static ResourceManager resourceMan;

		// Token: 0x04000086 RID: 134
		private static CultureInfo resourceCulture;
	}
}
