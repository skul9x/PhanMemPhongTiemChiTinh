using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Aspose.Words.NS050
{
	// Token: 0x02000428 RID: 1064
	internal class c0003cf : c0003c9, ISerializable
	{
		// Token: 0x06002625 RID: 9765 RVA: 0x000D185C File Offset: 0x000CFA5C
		public c0003cf(PathGradientBrush pgBrush)
		{
			this.f0014b2 = pgBrush;
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x000D186C File Offset: 0x000CFA6C
		protected c0003cf(SerializationInfo info, StreamingContext context)
		{
			PointF[] array = new PointF[4];
			array[0] = (PointF)info.GetValue("Point1", typeof(PointF));
			array[2] = (PointF)info.GetValue("Point2", typeof(PointF));
			array[1] = new PointF(array[2].X, array[0].Y);
			array[3] = new PointF(array[0].X, array[2].Y);
			PathGradientBrush pathGradientBrush = this.f0014b2 = new PathGradientBrush(array);
			pathGradientBrush.CenterColor = (Color)info.GetValue("CenterColor", typeof(Color));
			pathGradientBrush.CenterPoint = (PointF)info.GetValue("CenterPoint", typeof(PointF));
			pathGradientBrush.WrapMode = (WrapMode)info.GetValue("WrapMode", typeof(WrapMode));
			pathGradientBrush.Transform = ((c0003cc)info.GetValue("Transform", typeof(c0003cc))).p0002a0;
			pathGradientBrush.InterpolationColors = new ColorBlend
			{
				Colors = (Color[])info.GetValue("Colors", typeof(Color[])),
				Positions = (float[])info.GetValue("Positions", typeof(float[]))
			};
			pathGradientBrush.SurroundColors = (Color[])info.GetValue("SurroundColors", typeof(Color[]));
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x000D1A24 File Offset: 0x000CFC24
		[PermissionSet(SecurityAction.Demand, XML = "<PermissionSet class=\"System.Security.PermissionSet\"\r\nversion=\"1\">\r\n<IPermission class=\"System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"\r\nversion=\"1\"\r\nFlags=\"SerializationFormatter\"/>\r\n</PermissionSet>\r\n")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			PathGradientBrush pathGradientBrush = (PathGradientBrush)this.f0014b2;
			Color[] array = new Color[4];
			info.AddValue("Transform", new c0003cc(pathGradientBrush.Transform));
			info.AddValue("WrapMode", pathGradientBrush.WrapMode);
			info.AddValue("Point1", new PointF(pathGradientBrush.Rectangle.Left, pathGradientBrush.Rectangle.Top));
			info.AddValue("Point2", new PointF(pathGradientBrush.Rectangle.Right, pathGradientBrush.Rectangle.Bottom));
			int num = pathGradientBrush.SurroundColors.Length;
			if (num > 4)
			{
				num = 4;
			}
			Array.Copy(pathGradientBrush.SurroundColors, array, num);
			info.AddValue("SurroundColors", array);
			info.AddValue("CenterColor", pathGradientBrush.CenterColor);
			info.AddValue("CenterPoint", pathGradientBrush.CenterPoint);
			info.AddValue("Colors", pathGradientBrush.InterpolationColors.Colors);
			info.AddValue("Positions", pathGradientBrush.InterpolationColors.Positions);
		}

		// Token: 0x04001FB4 RID: 8116
		protected const string f0014bb = "Point1";

		// Token: 0x04001FB5 RID: 8117
		protected const string f0014bc = "Point2";

		// Token: 0x04001FB6 RID: 8118
		protected const string f0014c3 = "CenterColor";

		// Token: 0x04001FB7 RID: 8119
		protected const string f0014c4 = "CenterPoint";

		// Token: 0x04001FB8 RID: 8120
		protected const string f0014b4 = "WrapMode";

		// Token: 0x04001FB9 RID: 8121
		protected const string f0014b5 = "Transform";

		// Token: 0x04001FBA RID: 8122
		protected const string f0014c0 = "Colors";

		// Token: 0x04001FBB RID: 8123
		protected const string f0014c1 = "Positions";

		// Token: 0x04001FBC RID: 8124
		protected const string f0014c5 = "SurroundColors";

		// Token: 0x04001FBD RID: 8125
		protected const int f0014c6 = 4;
	}
}
