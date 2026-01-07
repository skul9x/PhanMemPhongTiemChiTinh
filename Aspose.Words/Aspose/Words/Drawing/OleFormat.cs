using System;
using System.IO;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS041;

namespace Aspose.Words.Drawing
{
	// Token: 0x02000034 RID: 52
	public class OleFormat
	{
		// Token: 0x0600031F RID: 799 RVA: 0x00008D14 File Offset: 0x00006F14
		internal OleFormat(i00019a parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00008D24 File Offset: 0x00006F24
		internal void m0006be(Stream p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("stream");
			}
			c0001f5 c0001f = new c0001f5(p0);
			this.p0002e7.p00005d = c0001f.p00016e;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00008D58 File Offset: 0x00006F58
		public void Save(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (this.IsLink)
			{
				throw new InvalidOperationException(string.Intern("This OLE object is linked, and cannot be saved. Only embedded OLE objects can be saved."));
			}
			this.p0002e7.m00024e(stream, true, this.ProgId);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00008D98 File Offset: 0x00006F98
		public void Save(string fileName)
		{
			using (Stream stream = File.Create(fileName))
			{
				this.Save(stream);
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00008DD0 File Offset: 0x00006FD0
		public MemoryStream GetOleEntry(string oleEntryName)
		{
			if (this.p0002e7 != null)
			{
				return this.p0002e7.p00005d[oleEntryName] as MemoryStream;
			}
			return null;
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00008DF4 File Offset: 0x00006FF4
		internal bool p0002e6
		{
			get
			{
				return this.IsLink && this.p0002e7 == null;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00008E0C File Offset: 0x0000700C
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00008E20 File Offset: 0x00007020
		public string ProgId
		{
			get
			{
				return (string)this.m0006a1(4113);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m0006a2(4113, value);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00008E3C File Offset: 0x0000703C
		public bool IsLink
		{
			get
			{
				return c0001c3.m00064e(this.SourceFullName);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00008E4C File Offset: 0x0000704C
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00008E60 File Offset: 0x00007060
		public string SourceFullName
		{
			get
			{
				return (string)this.m0006a1(4114);
			}
			set
			{
				c0001c3.m000651(value, "value");
				this.m0006a2(4114, value);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00008E7C File Offset: 0x0000707C
		// (set) Token: 0x0600032B RID: 811 RVA: 0x00008E90 File Offset: 0x00007090
		public string SourceItem
		{
			get
			{
				return (string)this.m0006a1(4115);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m0006a2(4115, value);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00008EAC File Offset: 0x000070AC
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00008EC0 File Offset: 0x000070C0
		public bool AutoUpdate
		{
			get
			{
				return (bool)this.m0006a1(4116);
			}
			set
			{
				this.m0006a2(4116, value);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00008ED4 File Offset: 0x000070D4
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00008EE8 File Offset: 0x000070E8
		public bool OleIcon
		{
			get
			{
				return (bool)this.m0006a1(826);
			}
			set
			{
				this.m0006a2(826, value);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00008EFC File Offset: 0x000070FC
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00008F10 File Offset: 0x00007110
		public bool IsLocked
		{
			get
			{
				return (bool)this.m0006a1(4117);
			}
			set
			{
				this.m0006a2(4117, value);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00008F24 File Offset: 0x00007124
		public Guid Clsid
		{
			get
			{
				if (this.p0002e7 != null)
				{
					return this.p0002e7.p00005d.p000130;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00008F44 File Offset: 0x00007144
		// (set) Token: 0x06000334 RID: 820 RVA: 0x00008F58 File Offset: 0x00007158
		internal c0001f0 p0002e7
		{
			get
			{
				return (c0001f0)this.m0006a1(4112);
			}
			set
			{
				this.m0006a2(4112, value);
				if (value != null)
				{
					this.OleIcon = value.p000169;
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00008F78 File Offset: 0x00007178
		// (set) Token: 0x06000336 RID: 822 RVA: 0x00008F8C File Offset: 0x0000718C
		internal int p0002e8
		{
			get
			{
				return (int)this.m0006a1(267);
			}
			set
			{
				this.m0006a2(267, value);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00008FA0 File Offset: 0x000071A0
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00008FB4 File Offset: 0x000071B4
		internal enum0001fb p0002e9
		{
			get
			{
				return (enum0001fb)this.m0006a1(4118);
			}
			set
			{
				this.m0006a2(4118, value);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00008FC8 File Offset: 0x000071C8
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00008FDC File Offset: 0x000071DC
		internal int p0002ea
		{
			get
			{
				return (int)this.m0006a1(4119);
			}
			set
			{
				this.m0006a2(4119, value);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00008FF0 File Offset: 0x000071F0
		private object m0006a1(int p0)
		{
			return this.f000a4c.m000557(p0);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00009000 File Offset: 0x00007200
		private void m0006a2(int p0, object p1)
		{
			this.f000a4c.m000558(p0, p1);
		}

		// Token: 0x04000182 RID: 386
		private readonly i00019a f000a4c;
	}
}
