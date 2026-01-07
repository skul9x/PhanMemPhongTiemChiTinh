using System;
using System.IO;
using System.Reflection;
using Aspose.Words.NS003;

namespace Aspose.Words.NS001
{
	// Token: 0x02000081 RID: 129
	[DefaultMember("Item")]
	internal class c00000c : c000090
	{
		// Token: 0x060006CB RID: 1739 RVA: 0x00010428 File Offset: 0x0000E628
		internal c00000c() : base(30)
		{
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00010434 File Offset: 0x0000E634
		internal c00000b p000013
		{
			get
			{
				return (c00000b)base.m000190(p0);
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00010444 File Offset: 0x0000E644
		protected override object DoReadItem(BinaryReader reader)
		{
			return new c00000b(reader);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001044C File Offset: 0x0000E64C
		internal void m00124a(BinaryReader p0, int p1, int p2)
		{
			p0.BaseStream.Position = (long)p1;
			int num = p2 / 18;
			for (int i = 0; i < num; i++)
			{
				this.get_p000013(i).m00124a(p0);
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00010484 File Offset: 0x0000E684
		internal int m00124b(BinaryWriter p0)
		{
			int num = (int)p0.BaseStream.Position;
			for (int i = 0; i < base.p00005a; i++)
			{
				this.get_p000013(i).m00124b(p0);
			}
			return (int)p0.BaseStream.Position - num;
		}
	}
}
