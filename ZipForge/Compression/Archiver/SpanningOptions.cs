using System;
using System.ComponentModel;

namespace ComponentAce.Compression.Archiver
{
	// Token: 0x0200002C RID: 44
	[ToolboxItem(false)]
	public class SpanningOptions : Component
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000971D File Offset: 0x0000871D
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00009725 File Offset: 0x00008725
		[Description("Determines how the archive volumes will be named.")]
		public bool AdvancedNaming
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000972E File Offset: 0x0000872E
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00009736 File Offset: 0x00008736
		[Description("Specifies the size of first volume in bytes.")]
		public long FirstVolumeSize
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000973F File Offset: 0x0000873F
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00009747 File Offset: 0x00008747
		[Description("Specifies the size of the volumes for archive splitting or spanning.")]
		public VolumeSize VolumeSize
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00009750 File Offset: 0x00008750
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00009758 File Offset: 0x00008758
		[Description("Specifies the custom size of the volumes for archive splitting or spanning.")]
		public long CustomVolumeSize
		{
			get
			{
				return this.d;
			}
			set
			{
				this.a(value);
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00009761 File Offset: 0x00008761
		public SpanningOptions()
		{
			this.a = true;
			this.b = 0L;
			this.c = VolumeSize.AutoDetect;
			this.d = 0L;
			this.e = false;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000978E File Offset: 0x0000878E
		internal void a(long A_0)
		{
			if (A_0 < 65536L)
			{
				this.d = 65536L;
				return;
			}
			this.d = A_0;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000097B0 File Offset: 0x000087B0
		public void Assign(object Source)
		{
			if (Source is SpanningOptions)
			{
				SpanningOptions spanningOptions = (SpanningOptions)Source;
				this.a = spanningOptions.a;
				this.b = spanningOptions.b;
				this.c = spanningOptions.c;
				this.d = spanningOptions.d;
				this.e = spanningOptions.e;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00009808 File Offset: 0x00008808
		internal long a(int A_0)
		{
			if (A_0 == 0 && this.b > 0L)
			{
				return this.b;
			}
			switch (this.c)
			{
			case VolumeSize.AutoDetect:
				return -1L;
			case VolumeSize.Custom:
				return this.d;
			case VolumeSize.Disk1_44MB:
				return 1457664L;
			case VolumeSize.Disk100MB:
				return 104857600L;
			case VolumeSize.Disk200MB:
				return 209715200L;
			case VolumeSize.Disk600MB:
				return 629145600L;
			case VolumeSize.Disk650MB:
				return 681574400L;
			case VolumeSize.Disk700MB:
				return 734003200L;
			case VolumeSize.Disk4700MB:
				return 4928307200L;
			default:
				return -1L;
			}
		}

		// Token: 0x04000125 RID: 293
		internal bool a;

		// Token: 0x04000126 RID: 294
		internal long b;

		// Token: 0x04000127 RID: 295
		internal VolumeSize c;

		// Token: 0x04000128 RID: 296
		internal long d;

		// Token: 0x04000129 RID: 297
		internal bool e;
	}
}
