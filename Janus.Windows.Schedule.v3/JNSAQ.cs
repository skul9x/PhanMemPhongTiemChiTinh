using System;
using System.Drawing;
using System.Globalization;
using System.Resources;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200002C RID: 44
	internal class JNSAQ
	{
		// Token: 0x06000778 RID: 1912 RVA: 0x000412DA File Offset: 0x0003F4DA
		internal JNSAQ()
		{
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x000412E4 File Offset: 0x0003F4E4
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(JNSAQ.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(typeof(ResourceFile));
				JNSAQ.a = resourceManager;
			}
			return JNSAQ.a;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00041319 File Offset: 0x0003F519
		internal static CultureInfo a()
		{
			return JNSAQ.a;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00041320 File Offset: 0x0003F520
		internal static void a(CultureInfo A_0)
		{
			JNSAQ.a = A_0;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00041328 File Offset: 0x0003F528
		internal static byte[] a()
		{
			object @object = JNSAQ.a().GetObject(global::a.a("ᒪᓛᓛᓘᓠ"), JNSAQ.a);
			return (byte[])@object;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00041358 File Offset: 0x0003F558
		internal static Bitmap a()
		{
			object @object = JNSAQ.a().GetObject(global::a.a("ᓌᓕᓘᓌᓔᓍᓊᓢ"), JNSAQ.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00041388 File Offset: 0x0003F588
		internal static Bitmap b()
		{
			object @object = JNSAQ.a().GetObject(global::a.a("ᓌᓕᓘᓌᓔᓗᓒᓐᓑᓝ"), JNSAQ.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x000413B8 File Offset: 0x0003F5B8
		internal static Bitmap c()
		{
			object @object = JNSAQ.a().GetObject(global::a.a("ᒵᓎᓏᓝᓁᒹ"), JNSAQ.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x000413E8 File Offset: 0x0003F5E8
		internal static Bitmap d()
		{
			object @object = JNSAQ.a().GetObject(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎ"), JNSAQ.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00041418 File Offset: 0x0003F618
		internal static Bitmap e()
		{
			object @object = JNSAQ.a().GetObject(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗ"), JNSAQ.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00041448 File Offset: 0x0003F648
		internal static Bitmap f()
		{
			object @object = JNSAQ.a().GetObject(global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛ"), JNSAQ.a);
			return (Bitmap)@object;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00041478 File Offset: 0x0003F678
		internal static Bitmap g()
		{
			object @object = JNSAQ.a().GetObject(global::a.a("ᒻᓒᓐᓑᓝᓁᒹ"), JNSAQ.a);
			return (Bitmap)@object;
		}

		// Token: 0x0400034A RID: 842
		private static ResourceManager a;

		// Token: 0x0400034B RID: 843
		private static CultureInfo a;
	}
}
