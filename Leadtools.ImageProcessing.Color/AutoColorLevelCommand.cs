using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000218 RID: 536
	public class AutoColorLevelCommand : RasterCommand
	{
		// Token: 0x060003A2 RID: 930 RVA: 0x00005714 File Offset: 0x00004B14
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_LVLCLR lvlclr = 84;
				int num = <Module>.L_AutoColorLevelBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), &lvlclr, (uint)this._blackClip, (uint)this._whiteClip, (uint)(this._type | (AutoColorLevelCommandType)this._flag));
				this._master.SetColorLevel(*(ref lvlclr + 4), *(ref lvlclr + 8), *(ref lvlclr + 12), *(ref lvlclr + 16), *(ref lvlclr + 20));
				this._red.SetColorLevel(*(ref lvlclr + 24), *(ref lvlclr + 28), *(ref lvlclr + 32), *(ref lvlclr + 36), *(ref lvlclr + 40));
				this._green.SetColorLevel(*(ref lvlclr + 44), *(ref lvlclr + 48), *(ref lvlclr + 52), *(ref lvlclr + 56), *(ref lvlclr + 60));
				this._blue.SetColorLevel(*(ref lvlclr + 64), *(ref lvlclr + 68), *(ref lvlclr + 72), *(ref lvlclr + 76), *(ref lvlclr + 80));
				result = num;
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000055B4 File Offset: 0x000049B4
		public AutoColorLevelCommand(int blackClip, int whiteClip, AutoColorLevelCommandType type, AutoColorLevelCommandFlags flag)
		{
			this._master = new ColorLevelCommandData();
			this._red = new ColorLevelCommandData();
			this._green = new ColorLevelCommandData();
			this._blue = new ColorLevelCommandData();
			this._type = type;
			this._flag = flag;
			this._blackClip = blackClip;
			this._whiteClip = whiteClip;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00005554 File Offset: 0x00004954
		public AutoColorLevelCommand(AutoColorLevelCommandType type, AutoColorLevelCommandFlags flag)
		{
			this._master = new ColorLevelCommandData();
			this._red = new ColorLevelCommandData();
			this._green = new ColorLevelCommandData();
			this._blue = new ColorLevelCommandData();
			this._type = type;
			this._flag = flag;
			this._blackClip = 50;
			this._whiteClip = 50;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x000054F4 File Offset: 0x000048F4
		public AutoColorLevelCommand()
		{
			this._master = new ColorLevelCommandData();
			this._red = new ColorLevelCommandData();
			this._green = new ColorLevelCommandData();
			this._blue = new ColorLevelCommandData();
			this._type = AutoColorLevelCommandType.Level;
			this._flag = AutoColorLevelCommandFlags.None;
			this._blackClip = 50;
			this._whiteClip = 50;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00005610 File Offset: 0x00004A10
		public override string ToString()
		{
			return "Auto Color Level";
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00005624 File Offset: 0x00004A24
		public ColorLevelCommandData Master
		{
			get
			{
				return this._master;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00005638 File Offset: 0x00004A38
		public ColorLevelCommandData Red
		{
			get
			{
				return this._red;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000564C File Offset: 0x00004A4C
		public ColorLevelCommandData Green
		{
			get
			{
				return this._green;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00005660 File Offset: 0x00004A60
		public ColorLevelCommandData Blue
		{
			get
			{
				return this._blue;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0000569C File Offset: 0x00004A9C
		// (set) Token: 0x060003AC RID: 940 RVA: 0x000056B0 File Offset: 0x00004AB0
		public AutoColorLevelCommandType Type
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00005674 File Offset: 0x00004A74
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00005688 File Offset: 0x00004A88
		public AutoColorLevelCommandFlags Flag
		{
			get
			{
				return this._flag;
			}
			set
			{
				this._flag = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060003AF RID: 943 RVA: 0x000056C4 File Offset: 0x00004AC4
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x000056D8 File Offset: 0x00004AD8
		public int BlackClip
		{
			get
			{
				return this._blackClip;
			}
			set
			{
				this._blackClip = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x000056EC File Offset: 0x00004AEC
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00005700 File Offset: 0x00004B00
		public int WhiteClip
		{
			get
			{
				return this._whiteClip;
			}
			set
			{
				this._whiteClip = value;
			}
		}

		// Token: 0x04000511 RID: 1297
		private ColorLevelCommandData _master;

		// Token: 0x04000512 RID: 1298
		private ColorLevelCommandData _red;

		// Token: 0x04000513 RID: 1299
		private ColorLevelCommandData _green;

		// Token: 0x04000514 RID: 1300
		private ColorLevelCommandData _blue;

		// Token: 0x04000515 RID: 1301
		private int _blackClip;

		// Token: 0x04000516 RID: 1302
		private int _whiteClip;

		// Token: 0x04000517 RID: 1303
		private AutoColorLevelCommandType _type;

		// Token: 0x04000518 RID: 1304
		private AutoColorLevelCommandFlags _flag;
	}
}
