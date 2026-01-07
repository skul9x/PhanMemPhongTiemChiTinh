using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000229 RID: 553
	public class ColorIntensityBalanceCommandData
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x0000695C File Offset: 0x00005D5C
		internal unsafe ColorIntensityBalanceCommandData(IntPtr value)
		{
			IntPtr intPtr = value;
			_BALANCEDATA* ptr = (_BALANCEDATA*)intPtr.ToPointer();
			this._red = *(int*)(ptr + 4L / (long)sizeof(_BALANCEDATA));
			this._green = *(int*)(ptr + 8L / (long)sizeof(_BALANCEDATA));
			this._blue = *(int*)(ptr + 12L / (long)sizeof(_BALANCEDATA));
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00006934 File Offset: 0x00005D34
		public ColorIntensityBalanceCommandData(int red, int green, int blue)
		{
			this._red = red;
			this._green = green;
			this._blue = blue;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000690C File Offset: 0x00005D0C
		public ColorIntensityBalanceCommandData()
		{
			this._red = 0;
			this._green = 0;
			this._blue = 0;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x000069A4 File Offset: 0x00005DA4
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_BALANCEDATA* ptr = (_BALANCEDATA*)value.ToPointer();
			this._red = *(int*)(ptr + 4L / (long)sizeof(_BALANCEDATA));
			this._green = *(int*)(ptr + 8L / (long)sizeof(_BALANCEDATA));
			this._blue = *(int*)(ptr + 12L / (long)sizeof(_BALANCEDATA));
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000069E4 File Offset: 0x00005DE4
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_BALANCEDATA* ptr = (_BALANCEDATA*)value.ToPointer();
			*(int*)ptr = 16;
			*(int*)(ptr + 4L / (long)sizeof(_BALANCEDATA)) = this._red;
			*(int*)(ptr + 8L / (long)sizeof(_BALANCEDATA)) = this._green;
			*(int*)(ptr + 12L / (long)sizeof(_BALANCEDATA)) = this._blue;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00006A2C File Offset: 0x00005E2C
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x00006A40 File Offset: 0x00005E40
		public int Red
		{
			get
			{
				return this._red;
			}
			set
			{
				this._red = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00006A54 File Offset: 0x00005E54
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00006A68 File Offset: 0x00005E68
		public int Green
		{
			get
			{
				return this._green;
			}
			set
			{
				this._green = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00006A7C File Offset: 0x00005E7C
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00006A90 File Offset: 0x00005E90
		public int Blue
		{
			get
			{
				return this._blue;
			}
			set
			{
				this._blue = value;
			}
		}

		// Token: 0x04000545 RID: 1349
		private int _red;

		// Token: 0x04000546 RID: 1350
		private int _green;

		// Token: 0x04000547 RID: 1351
		private int _blue;
	}
}
