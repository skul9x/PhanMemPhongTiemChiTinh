using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000219 RID: 537
	public class ColoredPencilExtendedCommand : RasterCommand
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x00006BFC File Offset: 0x00005FFC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ColoredPencilBitmapExt((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this._size, (uint)this._strength, (uint)this._threshold, (uint)this._pencilRoughness, (uint)this._strokeLength, (uint)this._paperRoughness, this._angle, (uint)this._flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00006A58 File Offset: 0x00005E58
		public ColoredPencilExtendedCommand(int size, int strength, int threshold, int pencilRoughness, int strokeLength, int paperRoughness, int angle, ColoredPencilExtendedCommandFlags flags)
		{
			this._size = size;
			this._strength = strength;
			this._threshold = threshold;
			this._pencilRoughness = pencilRoughness;
			this._strokeLength = strokeLength;
			this._paperRoughness = paperRoughness;
			this._angle = angle;
			this._flags = flags;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00006A04 File Offset: 0x00005E04
		public ColoredPencilExtendedCommand()
		{
			this._size = 5;
			this._strength = 4;
			this._threshold = 0;
			this._pencilRoughness = 250;
			this._strokeLength = 15;
			this._paperRoughness = 100;
			this._angle = -45;
			this._flags = (ColoredPencilExtendedCommandFlags)17;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00006AA8 File Offset: 0x00005EA8
		public override string ToString()
		{
			return "Colored Pencil Extended";
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00006ABC File Offset: 0x00005EBC
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x00006AD0 File Offset: 0x00005ED0
		public int Size
		{
			get
			{
				return this._size;
			}
			set
			{
				this._size = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x00006AE4 File Offset: 0x00005EE4
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x00006AF8 File Offset: 0x00005EF8
		public int Strength
		{
			get
			{
				return this._strength;
			}
			set
			{
				this._strength = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00006B0C File Offset: 0x00005F0C
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00006B20 File Offset: 0x00005F20
		public int Threshold
		{
			get
			{
				return this._threshold;
			}
			set
			{
				this._threshold = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00006B34 File Offset: 0x00005F34
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x00006B48 File Offset: 0x00005F48
		public int PencilRoughness
		{
			get
			{
				return this._pencilRoughness;
			}
			set
			{
				this._pencilRoughness = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00006B5C File Offset: 0x00005F5C
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x00006B70 File Offset: 0x00005F70
		public int StrokeLength
		{
			get
			{
				return this._strokeLength;
			}
			set
			{
				this._strokeLength = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00006B84 File Offset: 0x00005F84
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00006B98 File Offset: 0x00005F98
		public int PaperRoughness
		{
			get
			{
				return this._paperRoughness;
			}
			set
			{
				this._paperRoughness = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00006BAC File Offset: 0x00005FAC
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x00006BC0 File Offset: 0x00005FC0
		public int Angle
		{
			get
			{
				return this._angle;
			}
			set
			{
				this._angle = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00006BD4 File Offset: 0x00005FD4
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x00006BE8 File Offset: 0x00005FE8
		public ColoredPencilExtendedCommandFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x04000557 RID: 1367
		private int _size;

		// Token: 0x04000558 RID: 1368
		private int _strength;

		// Token: 0x04000559 RID: 1369
		private int _threshold;

		// Token: 0x0400055A RID: 1370
		private int _pencilRoughness;

		// Token: 0x0400055B RID: 1371
		private int _strokeLength;

		// Token: 0x0400055C RID: 1372
		private int _paperRoughness;

		// Token: 0x0400055D RID: 1373
		private int _angle;

		// Token: 0x0400055E RID: 1374
		private ColoredPencilExtendedCommandFlags _flags;
	}
}
