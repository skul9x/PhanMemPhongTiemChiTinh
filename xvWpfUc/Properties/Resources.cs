using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace xvWpfUc.Properties
{
	// Token: 0x02000007 RID: 7
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	public class Resources
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00003101 File Offset: 0x00001301
		internal Resources()
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000310C File Offset: 0x0000130C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("xvWpfUc.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003158 File Offset: 0x00001358
		// (set) Token: 0x06000045 RID: 69 RVA: 0x0000316F File Offset: 0x0000136F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static CultureInfo Culture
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003178 File Offset: 0x00001378
		public static Bitmap ajax_loader__5_
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("ajax_loader__5_", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000031A8 File Offset: 0x000013A8
		public static Bitmap Backward
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("Backward", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000031D8 File Offset: 0x000013D8
		public static Bitmap Forward
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("Forward", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003208 File Offset: 0x00001408
		public static Bitmap IMAGE
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("IMAGE", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003238 File Offset: 0x00001438
		public static Bitmap images__1_
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("images__1_", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003268 File Offset: 0x00001468
		public static Bitmap IMG_3335
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("IMG_3335", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003298 File Offset: 0x00001498
		public static Bitmap PHONES
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("PHONES", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000032C8 File Offset: 0x000014C8
		public static Bitmap Play
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("Play", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000032F8 File Offset: 0x000014F8
		public static Bitmap Play1
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("Play1", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003328 File Offset: 0x00001528
		public static Bitmap USERS
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("USERS", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x0400001C RID: 28
		private static ResourceManager resourceMan;

		// Token: 0x0400001D RID: 29
		private static CultureInfo resourceCulture;
	}
}
