using System;
using System.Drawing;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x0200011B RID: 283
	internal class c00025f : c000039
	{
		// Token: 0x06000B7C RID: 2940 RVA: 0x0002FC80 File Offset: 0x0002DE80
		internal c00025f() : base(enum00003a.f00006c, 1)
		{
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0002FC90 File Offset: 0x0002DE90
		protected override void DoRead(BinaryReader reader)
		{
			this.f000bc1.X = reader.ReadInt32();
			this.f000bc1.Y = reader.ReadInt32();
			this.f000bc2.Width = reader.ReadInt32() - this.f000bc1.X;
			this.f000bc2.Height = reader.ReadInt32() - this.f000bc1.Y;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0002FCFC File Offset: 0x0002DEFC
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000bc1.X);
			writer.Write(this.f000bc1.Y);
			writer.Write(this.f000bc1.X + this.f000bc2.Width);
			writer.Write(this.f000bc1.Y + this.f000bc2.Height);
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x0002FD68 File Offset: 0x0002DF68
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x0002FD70 File Offset: 0x0002DF70
		internal Point p0001c5
		{
			get
			{
				return this.f000bc1;
			}
			set
			{
				this.f000bc1 = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0002FD7C File Offset: 0x0002DF7C
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x0002FD84 File Offset: 0x0002DF84
		internal Size p0001c6
		{
			get
			{
				return this.f000bc2;
			}
			set
			{
				this.f000bc2 = value;
			}
		}

		// Token: 0x0400090D RID: 2317
		private Point f000bc1;

		// Token: 0x0400090E RID: 2318
		private Size f000bc2;
	}
}
