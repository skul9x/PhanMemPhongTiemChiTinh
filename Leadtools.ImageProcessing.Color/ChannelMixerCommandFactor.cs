using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000226 RID: 550
	public class ChannelMixerCommandFactor
	{
		// Token: 0x060003FF RID: 1023 RVA: 0x00006508 File Offset: 0x00005908
		internal unsafe ChannelMixerCommandFactor(IntPtr value)
		{
			IntPtr intPtr = value;
			_COLORDATA* ptr = (_COLORDATA*)intPtr.ToPointer();
			this._red = *(int*)(ptr + 4L / (long)sizeof(_COLORDATA));
			this._green = *(int*)(ptr + 8L / (long)sizeof(_COLORDATA));
			this._blue = *(int*)(ptr + 12L / (long)sizeof(_COLORDATA));
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x000064D8 File Offset: 0x000058D8
		public ChannelMixerCommandFactor(int red, int green, int blue, int constant)
		{
			this._red = red;
			this._green = green;
			this._blue = blue;
			this._constant = constant;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000064A8 File Offset: 0x000058A8
		public ChannelMixerCommandFactor()
		{
			this._red = 0;
			this._green = 0;
			this._blue = 0;
			this._constant = 0;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00006550 File Offset: 0x00005950
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_COLORDATA* ptr = (_COLORDATA*)value.ToPointer();
			this._red = *(int*)(ptr + 4L / (long)sizeof(_COLORDATA));
			this._green = *(int*)(ptr + 8L / (long)sizeof(_COLORDATA));
			this._blue = *(int*)(ptr + 12L / (long)sizeof(_COLORDATA));
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00006590 File Offset: 0x00005990
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_COLORDATA* ptr = (_COLORDATA*)value.ToPointer();
			*(int*)ptr = 20;
			*(int*)(ptr + 4L / (long)sizeof(_COLORDATA)) = this._red;
			*(int*)(ptr + 8L / (long)sizeof(_COLORDATA)) = this._green;
			*(int*)(ptr + 12L / (long)sizeof(_COLORDATA)) = this._blue;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00006628 File Offset: 0x00005A28
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x000065D8 File Offset: 0x000059D8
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000663C File Offset: 0x00005A3C
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x000065EC File Offset: 0x000059EC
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00006650 File Offset: 0x00005A50
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00006600 File Offset: 0x00005A00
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00006664 File Offset: 0x00005A64
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00006614 File Offset: 0x00005A14
		public int Constant
		{
			get
			{
				return this._constant;
			}
			set
			{
				this._constant = value;
			}
		}

		// Token: 0x0400053D RID: 1341
		private int _red;

		// Token: 0x0400053E RID: 1342
		private int _green;

		// Token: 0x0400053F RID: 1343
		private int _blue;

		// Token: 0x04000540 RID: 1344
		private int _constant;
	}
}
