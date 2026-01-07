using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000017 RID: 23
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	internal class ResourceFile
	{
		// Token: 0x06000128 RID: 296 RVA: 0x000084B2 File Offset: 0x000066B2
		internal ResourceFile()
		{
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000084BC File Offset: 0x000066BC
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(ResourceFile.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛᒗᒻᓎᓜᓘᓞᓛᓌᓎᒯᓒᓕᓎ"), typeof(ResourceFile).Assembly);
				ResourceFile.a = resourceManager;
			}
			return ResourceFile.a;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00008500 File Offset: 0x00006700
		internal static CultureInfo a()
		{
			return ResourceFile.a;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008507 File Offset: 0x00006707
		internal static void a(CultureInfo A_0)
		{
			ResourceFile.a = A_0;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00008510 File Offset: 0x00006710
		internal static Bitmap a()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒪᓍᓍᒬᓛᓒᓝᓎᓛᓒᓞᓖ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00008540 File Offset: 0x00006740
		internal static Bitmap b()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒯᓒᓎᓕᓍᓜᒚ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00008570 File Offset: 0x00006770
		internal static Bitmap c()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒯᓒᓎᓕᓍᓜᒛ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000085A0 File Offset: 0x000067A0
		internal static Bitmap d()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒻᓎᓖᓘᓟᓎᒬᓛᓒᓝᓎᓛᓒᓞᓖ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0400009D RID: 157
		private static ResourceManager a;

		// Token: 0x0400009E RID: 158
		private static CultureInfo a;
	}
}
