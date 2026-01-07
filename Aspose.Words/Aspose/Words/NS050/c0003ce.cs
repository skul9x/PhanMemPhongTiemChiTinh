using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Aspose.Words.NS050
{
	// Token: 0x02000427 RID: 1063
	internal class c0003ce : c0003c9, ISerializable
	{
		// Token: 0x06002622 RID: 9762 RVA: 0x000D1558 File Offset: 0x000CF758
		public c0003ce(LinearGradientBrush lgBrush)
		{
			this.f0014b2 = lgBrush;
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x000D1568 File Offset: 0x000CF768
		protected c0003ce(SerializationInfo info, StreamingContext context)
		{
			LinearGradientBrush linearGradientBrush = this.f0014b2 = new LinearGradientBrush((PointF)info.GetValue("Point1", typeof(PointF)), (PointF)info.GetValue("Point2", typeof(PointF)), ((Color[])info.GetValue("LinearColors", typeof(Color[])))[0], ((Color[])info.GetValue("LinearColors", typeof(Color[])))[1]);
			linearGradientBrush.WrapMode = (WrapMode)info.GetValue("WrapMode", typeof(WrapMode));
			linearGradientBrush.Transform = ((c0003cc)info.GetValue("Transform", typeof(c0003cc))).p0002a0;
			switch ((int)info.GetValue("BlendType", typeof(int)))
			{
			case 0:
				linearGradientBrush.Blend = new Blend
				{
					Factors = (float[])info.GetValue("Factors", typeof(float[])),
					Positions = (float[])info.GetValue("Positions", typeof(float[]))
				};
				return;
			case 1:
				linearGradientBrush.InterpolationColors = new ColorBlend
				{
					Colors = (Color[])info.GetValue("Colors", typeof(Color[])),
					Positions = (float[])info.GetValue("Positions", typeof(float[]))
				};
				return;
			default:
				return;
			}
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x000D1710 File Offset: 0x000CF910
		[PermissionSet(SecurityAction.Demand, XML = "<PermissionSet class=\"System.Security.PermissionSet\"\r\nversion=\"1\">\r\n<IPermission class=\"System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"\r\nversion=\"1\"\r\nFlags=\"SerializationFormatter\"/>\r\n</PermissionSet>\r\n")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			LinearGradientBrush linearGradientBrush = (LinearGradientBrush)this.f0014b2;
			info.AddValue("WrapMode", linearGradientBrush.WrapMode);
			info.AddValue("LinearColors", linearGradientBrush.LinearColors);
			info.AddValue("Point1", new PointF(linearGradientBrush.Rectangle.Left, linearGradientBrush.Rectangle.Top));
			info.AddValue("Point2", new PointF(linearGradientBrush.Rectangle.Right, linearGradientBrush.Rectangle.Bottom));
			info.AddValue("Transform", new c0003cc(linearGradientBrush.Transform));
			info.AddValue("GammaCorrection", linearGradientBrush.GammaCorrection);
			if (linearGradientBrush.Blend != null)
			{
				info.AddValue("BlendType", 0);
				info.AddValue("Factors", linearGradientBrush.Blend.Factors);
				info.AddValue("Positions", linearGradientBrush.Blend.Positions);
				return;
			}
			if (linearGradientBrush.InterpolationColors != null)
			{
				info.AddValue("BlendType", 1);
				info.AddValue("Colors", linearGradientBrush.InterpolationColors.Colors);
				info.AddValue("Positions", linearGradientBrush.InterpolationColors.Positions);
			}
		}

		// Token: 0x04001FAA RID: 8106
		protected const string f0014bb = "Point1";

		// Token: 0x04001FAB RID: 8107
		protected const string f0014bc = "Point2";

		// Token: 0x04001FAC RID: 8108
		protected const string f0014bd = "LinearColors";

		// Token: 0x04001FAD RID: 8109
		protected const string f0014b4 = "WrapMode";

		// Token: 0x04001FAE RID: 8110
		protected const string f0014b5 = "Transform";

		// Token: 0x04001FAF RID: 8111
		protected const string f0014be = "BlendType";

		// Token: 0x04001FB0 RID: 8112
		protected const string f0014bf = "Factors";

		// Token: 0x04001FB1 RID: 8113
		protected const string f0014c0 = "Colors";

		// Token: 0x04001FB2 RID: 8114
		protected const string f0014c1 = "Positions";

		// Token: 0x04001FB3 RID: 8115
		protected const string f0014c2 = "GammaCorrection";
	}
}
