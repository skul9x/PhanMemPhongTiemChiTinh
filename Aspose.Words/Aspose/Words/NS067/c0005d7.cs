using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000555 RID: 1365
	internal class c0005d7 : c0005d6
	{
		// Token: 0x060034CC RID: 13516 RVA: 0x001218B8 File Offset: 0x0011FAB8
		internal c0005d7(Node bookmark) : base(0)
		{
			this.f001f6c = bookmark;
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060034CD RID: 13517 RVA: 0x001218D0 File Offset: 0x0011FAD0
		internal BookmarkStart p00005b
		{
			get
			{
				return this.f001f6c as BookmarkStart;
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060034CE RID: 13518 RVA: 0x001218E0 File Offset: 0x0011FAE0
		internal BookmarkEnd p00005c
		{
			get
			{
				return this.f001f6c as BookmarkEnd;
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060034CF RID: 13519 RVA: 0x001218F0 File Offset: 0x0011FAF0
		internal string p0000a1
		{
			get
			{
				if (this.p00005b == null)
				{
					return this.p00005c.Name;
				}
				return this.p00005b.Name;
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060034D0 RID: 13520 RVA: 0x00121914 File Offset: 0x0011FB14
		internal override enum00058c p00065a
		{
			get
			{
				if (this.p00005b == null)
				{
					return enum00058c.f000794;
				}
				return enum00058c.f000cde;
			}
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x00121924 File Offset: 0x0011FB24
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005d7(this.f001f6c));
		}

		// Token: 0x040026F3 RID: 9971
		private readonly Node f001f6c;
	}
}
