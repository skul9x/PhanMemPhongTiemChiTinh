using System;

namespace Aspose.Words.NS057
{
	// Token: 0x02000494 RID: 1172
	internal class c00050d
	{
		// Token: 0x06002A2D RID: 10797 RVA: 0x000ED658 File Offset: 0x000EB858
		public c00050d(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.p0003a1 = DateTime.Now;
			this.f001834 = name;
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x000ED690 File Offset: 0x000EB890
		public c00050d(c00050d e)
		{
			this.f001834 = e.f001834;
			this.f001839 = e.f001839;
			this.f000b7c = e.f000b7c;
			this.f001836 = e.f001836;
			this.f001837 = e.f001837;
			this.f001838 = e.f001838;
			this.f00183a = e.f00183a;
			this.f00183b = e.f00183b;
			this.f00183c = e.f00183c;
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06002A30 RID: 10800 RVA: 0x000ED73C File Offset: 0x000EB93C
		// (set) Token: 0x06002A31 RID: 10801 RVA: 0x000ED74C File Offset: 0x000EB94C
		public bool p00039e
		{
			get
			{
				return (this.f00183f & 1) != 0;
			}
			set
			{
				if (value)
				{
					this.f00183f |= 1;
					return;
				}
				this.f00183f &= -2;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06002A32 RID: 10802 RVA: 0x000ED770 File Offset: 0x000EB970
		// (set) Token: 0x06002A33 RID: 10803 RVA: 0x000ED778 File Offset: 0x000EB978
		public int p00039f
		{
			get
			{
				return this.f00183e;
			}
			set
			{
				this.f00183e = value;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06002A34 RID: 10804 RVA: 0x000ED784 File Offset: 0x000EB984
		// (set) Token: 0x06002A35 RID: 10805 RVA: 0x000ED78C File Offset: 0x000EB98C
		public int p000193
		{
			get
			{
				return this.f000b1f;
			}
			set
			{
				this.f000b1f = value;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x000ED798 File Offset: 0x000EB998
		// (set) Token: 0x06002A37 RID: 10807 RVA: 0x000ED7A0 File Offset: 0x000EB9A0
		public int p00010c
		{
			get
			{
				return this.f00183f;
			}
			set
			{
				this.f00183f = value;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06002A38 RID: 10808 RVA: 0x000ED7AC File Offset: 0x000EB9AC
		// (set) Token: 0x06002A39 RID: 10809 RVA: 0x000ED7B4 File Offset: 0x000EB9B4
		public int p000019
		{
			get
			{
				return (int)this.f001835;
			}
			set
			{
				this.f001835 = (ushort)value;
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06002A3A RID: 10810 RVA: 0x000ED7C0 File Offset: 0x000EB9C0
		// (set) Token: 0x06002A3B RID: 10811 RVA: 0x000ED7DC File Offset: 0x000EB9DC
		public long p0003a0
		{
			get
			{
				if (((int)this.f001839 & c00050d.f001833) == 0)
				{
					return 0L;
				}
				return (long)((ulong)this.f001838);
			}
			set
			{
				this.f001838 = (uint)value;
				this.f001839 |= (ushort)c00050d.f001833;
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x000ED7FC File Offset: 0x000EB9FC
		// (set) Token: 0x06002A3D RID: 10813 RVA: 0x000ED86C File Offset: 0x000EBA6C
		public DateTime p0003a1
		{
			get
			{
				uint second = 2U * (this.f001838 & 31U);
				uint minute = this.f001838 >> 5 & 63U;
				uint hour = this.f001838 >> 11 & 31U;
				uint day = this.f001838 >> 16 & 31U;
				uint month = this.f001838 >> 21 & 15U;
				uint year = (this.f001838 >> 25 & 127U) + 1980U;
				return new DateTime((int)year, (int)month, (int)day, (int)hour, (int)minute, (int)second);
			}
			set
			{
				this.p0003a0 = (long)((ulong)((value.Year - 1980 & 127) << 25 | value.Month << 21 | value.Day << 16 | value.Hour << 11 | value.Minute << 5 | (int)((uint)value.Second >> 1)));
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06002A3E RID: 10814 RVA: 0x000ED8C8 File Offset: 0x000EBAC8
		public string p0000a1
		{
			get
			{
				return this.f001834;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x000ED8D0 File Offset: 0x000EBAD0
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x000ED8EC File Offset: 0x000EBAEC
		public long p00013c
		{
			get
			{
				if (((int)this.f001839 & c00050d.f001830) == 0)
				{
					return -1L;
				}
				return (long)((ulong)this.f000b7c);
			}
			set
			{
				if ((value & -4294967296L) != 0L)
				{
					throw new ArgumentOutOfRangeException("size");
				}
				this.f000b7c = (uint)value;
				this.f001839 |= (ushort)c00050d.f001830;
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x000ED924 File Offset: 0x000EBB24
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x000ED940 File Offset: 0x000EBB40
		public long p0003a2
		{
			get
			{
				if (((int)this.f001839 & c00050d.f001831) == 0)
				{
					return -1L;
				}
				return (long)((ulong)this.f001836);
			}
			set
			{
				if ((value & -4294967296L) != 0L)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.f001836 = (uint)value;
				this.f001839 |= (ushort)c00050d.f001831;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x000ED974 File Offset: 0x000EBB74
		// (set) Token: 0x06002A44 RID: 10820 RVA: 0x000ED994 File Offset: 0x000EBB94
		public long p0003a3
		{
			get
			{
				if (((int)this.f001839 & c00050d.f001832) == 0)
				{
					return -1L;
				}
				return (long)((ulong)this.f001837 & (ulong)-1);
			}
			set
			{
				if (((ulong)this.f001837 & 18446744069414584320UL) != 0UL)
				{
					throw new InvalidOperationException();
				}
				this.f001837 = (uint)value;
				this.f001839 |= (ushort)c00050d.f001832;
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06002A45 RID: 10821 RVA: 0x000ED9D0 File Offset: 0x000EBBD0
		// (set) Token: 0x06002A46 RID: 10822 RVA: 0x000ED9D8 File Offset: 0x000EBBD8
		public enum00050a p0003a4
		{
			get
			{
				return this.f00183a;
			}
			set
			{
				this.f00183a = value;
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06002A47 RID: 10823 RVA: 0x000ED9E4 File Offset: 0x000EBBE4
		// (set) Token: 0x06002A48 RID: 10824 RVA: 0x000ED9EC File Offset: 0x000EBBEC
		public byte[] p0003a5
		{
			get
			{
				return this.f00183b;
			}
			set
			{
				if (value == null)
				{
					this.f00183b = null;
					return;
				}
				if (value.Length > 65535)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.f00183b = value;
				try
				{
					int num2;
					for (int i = 0; i < this.f00183b.Length; i += num2)
					{
						int num = (int)(this.f00183b[i++] & byte.MaxValue) | (int)(this.f00183b[i++] & byte.MaxValue) << 8;
						num2 = ((int)(this.f00183b[i++] & byte.MaxValue) | (int)(this.f00183b[i++] & byte.MaxValue) << 8);
						if (num == 21589)
						{
							int num3 = (int)this.f00183b[i];
							if ((num3 & 1) != 0)
							{
								int seconds = (int)(this.f00183b[i + 1] & byte.MaxValue) | (int)(this.f00183b[i + 2] & byte.MaxValue) << 8 | (int)(this.f00183b[i + 3] & byte.MaxValue) << 16 | (int)(this.f00183b[i + 4] & byte.MaxValue) << 24;
								this.p0003a1 = (new DateTime(1970, 1, 1, 0, 0, 0) + new TimeSpan(0, 0, 0, seconds, 0)).ToLocalTime();
								this.f001839 |= (ushort)c00050d.f001833;
							}
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x000EDB50 File Offset: 0x000EBD50
		// (set) Token: 0x06002A4A RID: 10826 RVA: 0x000EDB58 File Offset: 0x000EBD58
		public string p0002c2
		{
			get
			{
				return this.f00183c;
			}
			set
			{
				if (value.Length > 65535)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.f00183c = value;
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06002A4B RID: 10827 RVA: 0x000EDB74 File Offset: 0x000EBD74
		public bool p0003a6
		{
			get
			{
				int length = this.f001834.Length;
				return length > 0 && this.f001834[length - 1] == '/';
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06002A4C RID: 10828 RVA: 0x000EDBA8 File Offset: 0x000EBDA8
		// (set) Token: 0x06002A4D RID: 10829 RVA: 0x000EDBB0 File Offset: 0x000EBDB0
		public bool p0003a7
		{
			get
			{
				return this.f00183d;
			}
			set
			{
				this.f00183d = value;
			}
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x000EDBBC File Offset: 0x000EBDBC
		public c00050d m0000f3()
		{
			return (c00050d)base.MemberwiseClone();
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x000EDBCC File Offset: 0x000EBDCC
		public override string ToString()
		{
			return this.f001834;
		}

		// Token: 0x04002213 RID: 8723
		private static int f001830 = 1;

		// Token: 0x04002214 RID: 8724
		private static int f001831 = 2;

		// Token: 0x04002215 RID: 8725
		private static int f001832 = 4;

		// Token: 0x04002216 RID: 8726
		private static int f001833 = 8;

		// Token: 0x04002217 RID: 8727
		private string f001834;

		// Token: 0x04002218 RID: 8728
		private uint f000b7c;

		// Token: 0x04002219 RID: 8729
		private ushort f001835;

		// Token: 0x0400221A RID: 8730
		private uint f001836;

		// Token: 0x0400221B RID: 8731
		private uint f001837;

		// Token: 0x0400221C RID: 8732
		private uint f001838;

		// Token: 0x0400221D RID: 8733
		private ushort f001839;

		// Token: 0x0400221E RID: 8734
		private enum00050a f00183a = enum00050a.f001800;

		// Token: 0x0400221F RID: 8735
		private byte[] f00183b;

		// Token: 0x04002220 RID: 8736
		private string f00183c;

		// Token: 0x04002221 RID: 8737
		private bool f00183d;

		// Token: 0x04002222 RID: 8738
		private int f00183e = -1;

		// Token: 0x04002223 RID: 8739
		private int f00183f;

		// Token: 0x04002224 RID: 8740
		private int f000b1f;
	}
}
