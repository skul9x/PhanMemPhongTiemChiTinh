using System;
using System.Collections;
using System.IO;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B2 RID: 434
	internal class c0001b9 : SortedList
	{
		// Token: 0x06000FB1 RID: 4017 RVA: 0x0003C170 File Offset: 0x0003A370
		public c0001b9() : this(Guid.Empty)
		{
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0003C180 File Offset: 0x0003A380
		public c0001b9(Guid clsid) : base(new c0001b9.c00020e())
		{
			this.f000916 = clsid;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0003C194 File Offset: 0x0003A394
		public void m000063(string p0, MemoryStream p1)
		{
			base.Add(p0, p1);
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0003C1A0 File Offset: 0x0003A3A0
		public void m000063(string p0, c0001b9 p1)
		{
			base.Add(p0, p1);
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0003C1AC File Offset: 0x0003A3AC
		public MemoryStream m000602(string p0)
		{
			MemoryStream memoryStream = this[p0] as MemoryStream;
			if (memoryStream != null)
			{
				memoryStream.Position = 0L;
			}
			return memoryStream;
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0003C1D4 File Offset: 0x0003A3D4
		public MemoryStream m000603(string p0)
		{
			MemoryStream memoryStream = this.m000602(p0);
			if (memoryStream == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Cannot find stream '{0}' in the storage."), p0));
			}
			return memoryStream;
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0003C208 File Offset: 0x0003A408
		public c0001b9 m000604(string p0)
		{
			return (c0001b9)this[p0];
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0003C218 File Offset: 0x0003A418
		public c0001b9 m000605(string p0)
		{
			c0001b9 c0001b = this.m000604(p0);
			if (c0001b == null)
			{
				throw new InvalidOperationException(string.Format("Cannot find storage '{0}'.", p0));
			}
			return c0001b;
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0003C244 File Offset: 0x0003A444
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x0003C24C File Offset: 0x0003A44C
		public Guid p000130
		{
			get
			{
				return this.f000916;
			}
			set
			{
				this.f000916 = value;
			}
		}

		// Token: 0x04000ECE RID: 3790
		private Guid f000916;

		// Token: 0x020001B3 RID: 435
		private class c00020e : IComparer
		{
			// Token: 0x06000FBC RID: 4028 RVA: 0x0003C260 File Offset: 0x0003A460
			int IComparer.Compare(object p0, object p1)
			{
				string text = p0 as string;
				string text2 = p1 as string;
				int num = text.Length.CompareTo(text2.Length);
				if (num == 0)
				{
					return string.CompareOrdinal(text.ToUpper(), text2.ToUpper());
				}
				return num;
			}
		}
	}
}
