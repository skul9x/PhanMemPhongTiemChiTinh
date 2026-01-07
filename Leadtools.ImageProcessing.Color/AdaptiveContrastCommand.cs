using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200020A RID: 522
	public class AdaptiveContrastCommand : RasterCommand
	{
		// Token: 0x06000358 RID: 856 RVA: 0x00004FD4 File Offset: 0x000043D4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_AdaptiveContrastBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Dimension, (uint)this.Amount, (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00004F20 File Offset: 0x00004320
		public AdaptiveContrastCommand(int dimension, int amount, AdaptiveContrastCommandType type)
		{
			this._dimension = dimension;
			this._amount = amount;
			this._type = type;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00004EF4 File Offset: 0x000042F4
		public AdaptiveContrastCommand()
		{
			this._dimension = 3;
			this._amount = 200;
			this._type = AdaptiveContrastCommandType.Exponential;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00004F48 File Offset: 0x00004348
		public override string ToString()
		{
			return "Adaptive Contrast";
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00004F5C File Offset: 0x0000435C
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00004F98 File Offset: 0x00004398
		public int Dimension
		{
			get
			{
				return this._dimension;
			}
			set
			{
				this._dimension = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00004F70 File Offset: 0x00004370
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00004FAC File Offset: 0x000043AC
		public int Amount
		{
			get
			{
				return this._amount;
			}
			set
			{
				this._amount = value;
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00004F84 File Offset: 0x00004384
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00004FC0 File Offset: 0x000043C0
		public AdaptiveContrastCommandType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x040004CE RID: 1230
		private int _dimension;

		// Token: 0x040004CF RID: 1231
		private int _amount;

		// Token: 0x040004D0 RID: 1232
		private AdaptiveContrastCommandType _type;
	}
}
