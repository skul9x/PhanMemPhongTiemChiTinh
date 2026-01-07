using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200021C RID: 540
	public class BalanceColorCommandFactor
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x00005880 File Offset: 0x00004C80
		internal unsafe BalanceColorCommandFactor(IntPtr value)
		{
			IntPtr intPtr = value;
			_BALANCING* ptr = (_BALANCING*)intPtr.ToPointer();
			this._toRed = *(double*)(ptr + 4L / (long)sizeof(_BALANCING));
			this._toGreen = *(double*)(ptr + 12L / (long)sizeof(_BALANCING));
			this._toBlue = *(double*)(ptr + 20L / (long)sizeof(_BALANCING));
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00005858 File Offset: 0x00004C58
		public BalanceColorCommandFactor(double toRed, double toGreen, double toBlue)
		{
			this._toRed = toRed;
			this._toGreen = toGreen;
			this._toBlue = toBlue;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00005818 File Offset: 0x00004C18
		public BalanceColorCommandFactor()
		{
			this._toRed = 0.0;
			this._toGreen = 0.0;
			this._toBlue = 0.0;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000058CC File Offset: 0x00004CCC
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_BALANCING* ptr = (_BALANCING*)value.ToPointer();
			this._toRed = *(double*)(ptr + 4L / (long)sizeof(_BALANCING));
			this._toGreen = *(double*)(ptr + 12L / (long)sizeof(_BALANCING));
			this._toBlue = *(double*)(ptr + 20L / (long)sizeof(_BALANCING));
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00005910 File Offset: 0x00004D10
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_BALANCING* ptr = (_BALANCING*)value.ToPointer();
			*(int*)ptr = 28;
			*(double*)(ptr + 4L / (long)sizeof(_BALANCING)) = this._toRed;
			*(double*)(ptr + 12L / (long)sizeof(_BALANCING)) = this._toGreen;
			*(double*)(ptr + 20L / (long)sizeof(_BALANCING)) = this._toBlue;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00005994 File Offset: 0x00004D94
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00005958 File Offset: 0x00004D58
		public double ToRed
		{
			get
			{
				return this._toRed;
			}
			set
			{
				this._toRed = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060003BA RID: 954 RVA: 0x000059A8 File Offset: 0x00004DA8
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0000596C File Offset: 0x00004D6C
		public double ToGreen
		{
			get
			{
				return this._toGreen;
			}
			set
			{
				this._toGreen = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060003BC RID: 956 RVA: 0x000059BC File Offset: 0x00004DBC
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00005980 File Offset: 0x00004D80
		public double ToBlue
		{
			get
			{
				return this._toBlue;
			}
			set
			{
				this._toBlue = value;
			}
		}

		// Token: 0x04000528 RID: 1320
		private double _toRed;

		// Token: 0x04000529 RID: 1321
		private double _toGreen;

		// Token: 0x0400052A RID: 1322
		private double _toBlue;
	}
}
