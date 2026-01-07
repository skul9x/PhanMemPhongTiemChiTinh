using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Aspose.Words.NS050
{
	// Token: 0x02000421 RID: 1057
	internal class c0003c8 : ISerializable
	{
		// Token: 0x0600260B RID: 9739 RVA: 0x000D0D7C File Offset: 0x000CEF7C
		public c0003c8(Pen pen)
		{
			this.f0014b1 = ((pen == null) ? new Pen(Color.Empty) : pen);
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x000D0D9C File Offset: 0x000CEF9C
		protected c0003c8(SerializationInfo info, StreamingContext context)
		{
			this.f0014b1 = new Pen(Color.Empty);
			if ((PenType)info.GetValue("PenType", typeof(PenType)) != PenType.HatchFill)
			{
				this.f0014b1.Color = (Color)info.GetValue("Color", typeof(Color));
			}
			this.f0014b1.Width = info.GetSingle("Width");
			this.f0014b1.Alignment = (PenAlignment)info.GetValue("Alignment", typeof(PenAlignment));
			this.f0014b1.StartCap = (LineCap)info.GetValue("StartCap", typeof(LineCap));
			this.f0014b1.EndCap = (LineCap)info.GetValue("EndCap", typeof(LineCap));
			this.f0014b1.DashCap = (DashCap)info.GetValue("DashCap", typeof(DashCap));
			this.f0014b1.DashOffset = info.GetSingle("DashOffset");
			this.f0014b1.DashStyle = (DashStyle)info.GetValue("DashStyle", typeof(DashStyle));
			this.f0014b1.LineJoin = (LineJoin)info.GetValue("LineJoin", typeof(LineJoin));
			this.f0014b1.MiterLimit = info.GetSingle("MiterLimit");
			if (((float[])info.GetValue("CompoundArray", typeof(float[]))).Length > 0)
			{
				this.f0014b1.CompoundArray = (float[])info.GetValue("CompoundArray", typeof(float[]));
			}
			if (this.f0014b1.DashStyle == DashStyle.Custom)
			{
				this.f0014b1.DashPattern = (float[])info.GetValue("DashPattern", typeof(float[]));
			}
			this.f0014b1.Brush = this.m000b77(info);
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x000D0FAC File Offset: 0x000CF1AC
		internal Brush m000b77(SerializationInfo p0)
		{
			c0003c9 c0003c = null;
			switch ((PenType)p0.GetValue("PenType", typeof(PenType)))
			{
			case PenType.SolidColor:
				c0003c = (c0003ca)p0.GetValue("Brush", typeof(c0003ca));
				break;
			case PenType.HatchFill:
				c0003c = (c0003cd)p0.GetValue("Brush", typeof(c0003cd));
				break;
			case PenType.TextureFill:
				c0003c = (c0003cb)p0.GetValue("Brush", typeof(c0003cb));
				break;
			}
			return c0003c.p00029f;
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x000D1048 File Offset: 0x000CF248
		protected internal void m000b78(SerializationInfo p0)
		{
			switch (this.f0014b1.PenType)
			{
			case PenType.SolidColor:
				p0.AddValue("Brush", new c0003ca((SolidBrush)this.f0014b1.Brush));
				return;
			case PenType.HatchFill:
				p0.AddValue("Brush", new c0003cd((HatchBrush)this.f0014b1.Brush));
				return;
			case PenType.TextureFill:
				p0.AddValue("Brush", new c0003cb((TextureBrush)this.f0014b1.Brush));
				return;
			default:
				return;
			}
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x000D10D8 File Offset: 0x000CF2D8
		[PermissionSet(SecurityAction.Demand, XML = "<PermissionSet class=\"System.Security.PermissionSet\"\r\nversion=\"1\">\r\n<IPermission class=\"System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"\r\nversion=\"1\"\r\nFlags=\"SerializationFormatter\"/>\r\n</PermissionSet>\r\n")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("PenType", this.f0014b1.PenType);
			if (this.f0014b1.PenType != PenType.HatchFill)
			{
				info.AddValue("Color", this.f0014b1.Color);
			}
			info.AddValue("Width", this.f0014b1.Width);
			info.AddValue("Alignment", this.f0014b1.Alignment);
			info.AddValue("StartCap", this.f0014b1.StartCap);
			info.AddValue("EndCap", this.f0014b1.EndCap);
			info.AddValue("DashCap", this.f0014b1.DashCap);
			info.AddValue("DashOffset", this.f0014b1.DashOffset);
			info.AddValue("DashStyle", this.f0014b1.DashStyle);
			info.AddValue("LineJoin", this.f0014b1.LineJoin);
			info.AddValue("MiterLimit", this.f0014b1.MiterLimit);
			info.AddValue("CompoundArray", this.f0014b1.CompoundArray);
			if (this.f0014b1.DashStyle == DashStyle.Custom)
			{
				info.AddValue("DashPattern", this.f0014b1.DashPattern);
			}
			this.m000b78(info);
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06002610 RID: 9744 RVA: 0x000D1250 File Offset: 0x000CF450
		public Pen p00029e
		{
			get
			{
				return this.f0014b1;
			}
		}

		// Token: 0x04001F91 RID: 8081
		protected const string f0014a3 = "Width";

		// Token: 0x04001F92 RID: 8082
		protected const string f0014a4 = "Color";

		// Token: 0x04001F93 RID: 8083
		protected const string f0014a5 = "Alignment";

		// Token: 0x04001F94 RID: 8084
		protected const string f0014a6 = "Brush";

		// Token: 0x04001F95 RID: 8085
		protected const string f0014a7 = "PenType";

		// Token: 0x04001F96 RID: 8086
		protected const string f0014a8 = "StartCap";

		// Token: 0x04001F97 RID: 8087
		protected const string f0014a9 = "EndCap";

		// Token: 0x04001F98 RID: 8088
		protected const string f0014aa = "DashCap";

		// Token: 0x04001F99 RID: 8089
		protected const string f0014ab = "DashOffset";

		// Token: 0x04001F9A RID: 8090
		protected const string f0014ac = "DashStyle";

		// Token: 0x04001F9B RID: 8091
		protected const string f0014ad = "LineJoin";

		// Token: 0x04001F9C RID: 8092
		protected const string f0014ae = "MiterLimit";

		// Token: 0x04001F9D RID: 8093
		protected const string f0014af = "CompoundArray";

		// Token: 0x04001F9E RID: 8094
		protected const string f0014b0 = "DashPattern";

		// Token: 0x04001F9F RID: 8095
		[NonSerialized]
		protected Pen f0014b1;
	}
}
