using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000007 RID: 7
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	internal class ResourceFile2
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00004E04 File Offset: 0x00003004
		internal ResourceFile2()
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004E0C File Offset: 0x0000300C
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(ResourceFile2.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(typeof(ResourceFile));
				ResourceFile2.a = resourceManager;
			}
			return ResourceFile2.a;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004E41 File Offset: 0x00003041
		internal static CultureInfo a()
		{
			return ResourceFile2.a;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004E48 File Offset: 0x00003048
		internal static void a(CultureInfo A_0)
		{
			ResourceFile2.a = A_0;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004E50 File Offset: 0x00003050
		internal static Bitmap a()
		{
			object @object = ResourceFile2.a().GetObject(global::a.a("ᒪᓍᓍᒬᓛᓒᓝᓎᓛᓒᓞᓖ"), ResourceFile2.a);
			return (Bitmap)@object;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004E80 File Offset: 0x00003080
		internal static Bitmap b()
		{
			object @object = ResourceFile2.a().GetObject(global::a.a("ᒯᓒᓎᓕᓍᓜᒚ"), ResourceFile2.a);
			return (Bitmap)@object;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004EB0 File Offset: 0x000030B0
		internal static Bitmap c()
		{
			object @object = ResourceFile2.a().GetObject(global::a.a("ᒯᓒᓎᓕᓍᓜᒛ"), ResourceFile2.a);
			return (Bitmap)@object;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004EE0 File Offset: 0x000030E0
		internal static Bitmap d()
		{
			object @object = ResourceFile2.a().GetObject(global::a.a("ᒻᓎᓖᓘᓟᓎᒬᓛᓒᓝᓎᓛᓒᓞᓖ"), ResourceFile2.a);
			return (Bitmap)@object;
		}

		// Token: 0x04000031 RID: 49
		private static ResourceManager a;

		// Token: 0x04000032 RID: 50
		private static CultureInfo a;
	}
}
