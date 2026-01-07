using System;
using System.Drawing;
using System.Globalization;
using System.Resources;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200001D RID: 29
	internal class JNSF
	{
		// Token: 0x0600035F RID: 863 RVA: 0x0001847D File Offset: 0x0001667D
		internal JNSF()
		{
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00018488 File Offset: 0x00016688
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(JNSF.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(typeof(ResourceFile));
				JNSF.a = resourceManager;
			}
			return JNSF.a;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000184BD File Offset: 0x000166BD
		internal static CultureInfo a()
		{
			return JNSF.a;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x000184C4 File Offset: 0x000166C4
		internal static void a(CultureInfo A_0)
		{
			JNSF.a = A_0;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000184CC File Offset: 0x000166CC
		internal static Icon a()
		{
			object @object = JNSF.a().GetObject(global::a.a("ᓌᓊᓋ"), JNSF.a);
			return (Icon)@object;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000184FC File Offset: 0x000166FC
		internal static Icon b()
		{
			object @object = JNSF.a().GetObject(global::a.a("ᓌᓊᓖᓎᓛᓊ"), JNSF.a);
			return (Icon)@object;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0001852C File Offset: 0x0001672C
		internal static Bitmap a()
		{
			object @object = JNSF.a().GetObject(global::a.a("ᒭᓘᓠᓗ"), JNSF.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0001855C File Offset: 0x0001675C
		internal static Icon c()
		{
			object @object = JNSF.a().GetObject(global::a.a("ᓏᓊᓡ"), JNSF.a);
			return (Icon)@object;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0001858C File Offset: 0x0001678C
		internal static Bitmap b()
		{
			object @object = JNSF.a().GetObject(global::a.a("ᒵᓎᓏᓝ"), JNSF.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000185BC File Offset: 0x000167BC
		internal static Bitmap c()
		{
			object @object = JNSF.a().GetObject(global::a.a("ᒻᓒᓐᓑᓝ"), JNSF.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000185EC File Offset: 0x000167EC
		internal static Bitmap d()
		{
			object @object = JNSF.a().GetObject(global::a.a("ᒾᓙ"), JNSF.a);
			return (Bitmap)@object;
		}

		// Token: 0x04000180 RID: 384
		private static ResourceManager a;

		// Token: 0x04000181 RID: 385
		private static CultureInfo a;
	}
}
