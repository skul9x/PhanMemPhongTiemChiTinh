using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200021B RID: 539
	public class CylinderCommand : RasterCommand
	{
		// Token: 0x0600041C RID: 1052 RVA: 0x00006D1C File Offset: 0x0000611C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_CylindricalBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Value, (uint)this.Type, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00006C94 File Offset: 0x00006094
		public CylinderCommand(int value, CylinderCommandType type)
		{
			this._type = type;
			this._value = value;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00006C70 File Offset: 0x00006070
		public CylinderCommand()
		{
			this._value = 0;
			this._type = CylinderCommandType.Horizontal;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00006CB8 File Offset: 0x000060B8
		public override string ToString()
		{
			return "Cylinder";
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00006CCC File Offset: 0x000060CC
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00006CE0 File Offset: 0x000060E0
		public CylinderCommandType Type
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00006CF4 File Offset: 0x000060F4
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x00006D08 File Offset: 0x00006108
		public int Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x04000563 RID: 1379
		private int _value;

		// Token: 0x04000564 RID: 1380
		private CylinderCommandType _type;
	}
}
