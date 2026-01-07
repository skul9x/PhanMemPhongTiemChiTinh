using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000008 RID: 8
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	internal class ResourceFile
	{
		// Token: 0x0600013A RID: 314 RVA: 0x00007EE0 File Offset: 0x000060E0
		internal ResourceFile()
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007EE8 File Offset: 0x000060E8
		internal static ResourceManager a()
		{
			if (object.ReferenceEquals(ResourceFile.a, null))
			{
				ResourceManager resourceManager = new ResourceManager(global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒬᓊᓕᓎᓗᓍᓊᓛᒬᓘᓖᓋᓘᒗᒻᓎᓜᓘᓞᓛᓌᓎᒯᓒᓕᓎ"), typeof(ResourceFile).Assembly);
				ResourceFile.a = resourceManager;
			}
			return ResourceFile.a;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007F2C File Offset: 0x0000612C
		internal static CultureInfo a()
		{
			return ResourceFile.a;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00007F33 File Offset: 0x00006133
		internal static void a(CultureInfo A_0)
		{
			ResourceFile.a = A_0;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007F3C File Offset: 0x0000613C
		internal static Bitmap a()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒵᓎᓏᓝᓁᒹ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007F6C File Offset: 0x0000616C
		internal static Bitmap b()
		{
			object @object = ResourceFile.a().GetObject(global::a.a("ᒻᓒᓐᓑᓝᓁᒹ"), ResourceFile.a);
			return (Bitmap)@object;
		}

		// Token: 0x0400004C RID: 76
		private static ResourceManager a;

		// Token: 0x0400004D RID: 77
		private static CultureInfo a;
	}
}
