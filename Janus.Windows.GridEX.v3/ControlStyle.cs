using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000008 RID: 8
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ControlStyle : IJanusXmlLayoutsSupport, JNSAB
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x00026680 File Offset: 0x00024880
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (ButtonAppearance)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(ButtonAppearance), ButtonAppearance.Light3D);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Control);
			this.c = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.ControlText);
			this.k = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓊᓜᓎᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Highlight);
			this.l = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Window);
			this.d = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.ScrollBar);
			this.i = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓒᓗᓍᓘᓠᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Window);
			this.j = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᓀᓒᓗᓍᓘᓠᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.WindowText);
			this.a = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍ"), typeof(float), 0.667f);
			this.b = (float)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍ"), typeof(float), 0.5f);
			this.e();
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00026868 File Offset: 0x00024A68
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != ButtonAppearance.Light3D)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), this.a);
			}
			if (!this.b.Equals(SystemColors.Control))
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒬᓘᓕᓘᓛ"), this.b);
			}
			if (!this.c.Equals(SystemColors.ControlText))
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), this.c);
			}
			if (!this.k.Equals(SystemColors.Highlight))
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓊᓜᓎᒬᓘᓕᓘᓛ"), this.k);
			}
			if (this.ShouldSerializeHoverBlendColor())
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.l);
			}
			if (!this.d.Equals(SystemColors.ScrollBar))
			{
				info.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒬᓘᓕᓘᓛ"), this.d);
			}
			if (!this.i.Equals(SystemColors.Window))
			{
				info.AddValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒬᓘᓕᓘᓛ"), this.i);
			}
			if (!this.j.Equals(SystemColors.WindowText))
			{
				info.AddValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒽᓎᓡᓝᒬᓘᓕᓘᓛ"), this.j);
			}
			if (this.a != 0.667f)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍ"), this.a);
			}
			if (this.b != 0.5f)
			{
				info.AddValue(global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍ"), this.b);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00026A5C File Offset: 0x00024C5C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00026A5F File Offset: 0x00024C5F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00026A62 File Offset: 0x00024C62
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00026A68 File Offset: 0x00024C68
		internal ControlStyle(JNSB owner)
		{
			this.a = owner;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00026B38 File Offset: 0x00024D38
		private void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.h != null)
			{
				this.h.Dispose();
				this.h = null;
			}
			if (this.h != null)
			{
				this.h.Dispose();
				this.h = null;
			}
			if (this.i != null)
			{
				this.i.Dispose();
				this.i = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00026CFF File Offset: 0x00024EFF
		internal void b()
		{
			if (this.a != null)
			{
				this.a.c();
			}
			this.a();
			if (this.a != null)
			{
				this.a.b();
				this.a.a();
				this.a = null;
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00026D3F File Offset: 0x00024F3F
		private void c()
		{
			if (this.a != null)
			{
				this.a.OnControlStyleChanged();
			}
			if (this.a != null)
			{
				this.a(this, EventArgs.Empty);
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00026D6D File Offset: 0x00024F6D
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00026D86 File Offset: 0x00024F86
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00026DA0 File Offset: 0x00024FA0
		internal bool a()
		{
			return this.a != ButtonAppearance.Light3D || this.a != 0.667f || this.b != 0.5f || this.ShouldSerializeControlColor() || this.ShouldSerializeControlTextColor() || this.ShouldSerializeHoverBaseColor() || this.ShouldSerializeScrollBarColor() || this.ShouldSerializeWindowColor() || this.ShouldSerializeWindowTextColor() || this.ShouldSerializeHoverBlendColor();
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00026E10 File Offset: 0x00025010
		public void Reset()
		{
			this.a = ButtonAppearance.Light3D;
			this.a = 0.667f;
			this.b = 0.5f;
			this.ResetControlColor();
			this.ResetControlTextColor();
			this.ResetHoverBaseColor();
			this.ResetScrollBarColor();
			this.ResetWindowColor();
			this.ResetWindowTextColor();
			this.ResetHoverBlendColor();
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00026E64 File Offset: 0x00025064
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x00026E6C File Offset: 0x0002506C
		[DefaultValue(ButtonAppearance.Light3D)]
		[Description("Determines the 3D appearance of buttons and scrollbars.")]
		public ButtonAppearance ButtonAppearance
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ButtonAppearance), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.c();
				}
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00026EA1 File Offset: 0x000250A1
		private void a(Color A_1)
		{
			if (A_1.IsEmpty || A_1.A != 255)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00026EC0 File Offset: 0x000250C0
		internal Color a()
		{
			return this.a;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00026EC8 File Offset: 0x000250C8
		internal void b(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
					this.c();
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00026EFF File Offset: 0x000250FF
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00026F23 File Offset: 0x00025123
		[Description("Specifies the background color of buttons and scrollbars.")]
		public Color ControlColor
		{
			get
			{
				if (this.a != null && !this.ShouldSerializeControlColor())
				{
					return this.a.ControlColor;
				}
				return this.b;
			}
			set
			{
				this.a(value);
				if (value != this.b)
				{
					this.b = value;
					this.e();
				}
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00026F47 File Offset: 0x00025147
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlColor()
		{
			this.ControlColor = SystemColors.Control;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00026F54 File Offset: 0x00025154
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlColor()
		{
			return !this.b.Equals(SystemColors.Control);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00026F74 File Offset: 0x00025174
		internal JanusColorScheme a()
		{
			return this.a;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00026F7C File Offset: 0x0002517C
		internal void a(JanusColorScheme A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.d();
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00026F94 File Offset: 0x00025194
		internal void d()
		{
			this.e();
			this.b();
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00026FA4 File Offset: 0x000251A4
		private void e()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			JanusColorScheme janusColorScheme = this.a();
			if (janusColorScheme != null && !this.ShouldSerializeControlColor())
			{
				this.e(janusColorScheme.ControlDarkColor);
				this.c(this.ControlColor);
				this.f(JNSDI.a(Color.Black, janusColorScheme.ControlColor, 0.75f));
				this.d(JNSDI.a(Color.White, janusColorScheme.ControlColor, 0.75f));
			}
			else if (this.b == SystemColors.Control || this.b == SystemColors.Window)
			{
				this.e(SystemColors.ControlDark);
				this.f(SystemColors.ControlDarkDark);
				this.c(SystemColors.ControlLight);
				this.d(SystemColors.ControlLightLight);
			}
			else
			{
				this.e(JNSDI.a(Color.Black, this.b, 0.5f));
				this.f(JNSDI.a(Color.Black, this.b, 0.75f));
				this.c(this.b);
				this.d(JNSDI.a(Color.White, this.b, 0.75f));
			}
			this.g();
			this.c();
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000270EB File Offset: 0x000252EB
		internal Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.a);
			}
			return this.a;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0002710C File Offset: 0x0002530C
		internal Brush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.ControlColor);
			}
			return this.a;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0002712D File Offset: 0x0002532D
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x00027151 File Offset: 0x00025351
		[Description("Represents the foreground color of buttons and scrollbars.")]
		public Color ControlTextColor
		{
			get
			{
				if (this.a != null && !this.ShouldSerializeControlTextColor())
				{
					return this.a.ControlTextColor;
				}
				return this.c;
			}
			set
			{
				this.a(value);
				if (this.c != value)
				{
					this.c = value;
					this.f();
				}
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00027175 File Offset: 0x00025375
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlTextColor()
		{
			this.ControlTextColor = SystemColors.ControlText;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00027182 File Offset: 0x00025382
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlTextColor()
		{
			return !this.c.Equals(SystemColors.ControlText);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000271A2 File Offset: 0x000253A2
		private void f()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			this.c();
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000271DE File Offset: 0x000253DE
		internal Brush b()
		{
			if (this.b == null)
			{
				this.b = new SolidBrush(this.ControlTextColor);
			}
			return this.b;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x000271FF File Offset: 0x000253FF
		internal Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(this.ControlTextColor);
			}
			return this.b;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00027220 File Offset: 0x00025420
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x00027244 File Offset: 0x00025444
		[Description("Represents the background color of the ScrollBar.")]
		public Color ScrollBarColor
		{
			get
			{
				if (this.a != null && !this.ShouldSerializeScrollBarColor())
				{
					return this.a.ControlColor;
				}
				return this.d;
			}
			set
			{
				this.a(value);
				if (this.d != value)
				{
					this.d = value;
					this.g();
				}
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00027268 File Offset: 0x00025468
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetScrollBarColor()
		{
			this.ScrollBarColor = SystemColors.ScrollBar;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00027275 File Offset: 0x00025475
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeScrollBarColor()
		{
			return !this.d.Equals(SystemColors.ScrollBar);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00027298 File Offset: 0x00025498
		internal Brush c()
		{
			if (this.c == null)
			{
				if (this.ScrollBarColor.ToArgb() == this.ControlColor.ToArgb() || this.ScrollBarColor.Equals(SystemColors.ScrollBar))
				{
					Bitmap bitmap = new Bitmap(8, 8);
					for (int i = 0; i < bitmap.Width; i += 2)
					{
						for (int j = 0; j < bitmap.Height; j++)
						{
							try
							{
								if (j % 2 == 0)
								{
									bitmap.SetPixel(i, j, this.ControlColor);
								}
								else
								{
									bitmap.SetPixel(i, j, this.f);
								}
							}
							catch
							{
							}
						}
					}
					for (int i = 1; i < bitmap.Width; i += 2)
					{
						for (int j = 0; j < bitmap.Height; j++)
						{
							try
							{
								if (j % 2 == 0)
								{
									bitmap.SetPixel(i, j, this.f);
								}
								else
								{
									bitmap.SetPixel(i, j, this.ControlColor);
								}
							}
							catch
							{
							}
						}
					}
					this.c = new TextureBrush(bitmap);
					bitmap.Dispose();
					bitmap = null;
				}
				else
				{
					this.c = new SolidBrush(this.ScrollBarColor);
				}
			}
			return this.c;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x000273D8 File Offset: 0x000255D8
		private void g()
		{
			this.h();
			this.c();
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x000273E6 File Offset: 0x000255E6
		internal void h()
		{
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00027402 File Offset: 0x00025602
		internal void c(Color A_1)
		{
			this.a(A_1);
			if (this.e != A_1)
			{
				this.e = A_1;
				this.i();
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00027426 File Offset: 0x00025626
		internal Pen c()
		{
			if (this.c == null)
			{
				this.c = new Pen(this.e);
			}
			return this.c;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00027447 File Offset: 0x00025647
		private void i()
		{
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			this.c();
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00027469 File Offset: 0x00025669
		internal void d(Color A_1)
		{
			this.a(A_1);
			if (this.f != A_1)
			{
				this.f = A_1;
				this.j();
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0002748D File Offset: 0x0002568D
		internal Pen d()
		{
			if (this.d == null)
			{
				this.d = new Pen(this.f);
			}
			return this.d;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000274AE File Offset: 0x000256AE
		internal Brush d()
		{
			if (this.d == null)
			{
				this.d = new SolidBrush(this.f);
			}
			return this.d;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000274D0 File Offset: 0x000256D0
		private void j()
		{
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			this.g();
			this.c();
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0002751D File Offset: 0x0002571D
		internal Color b()
		{
			if (this.a != null && !this.ShouldSerializeControlColor())
			{
				return this.a.ControlDarkColor;
			}
			return this.g;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00027541 File Offset: 0x00025741
		internal void e(Color A_1)
		{
			this.a(A_1);
			if (this.g != A_1)
			{
				this.g = A_1;
				this.k();
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00027565 File Offset: 0x00025765
		internal Pen e()
		{
			if (this.e == null)
			{
				this.e = new Pen(this.b());
			}
			return this.e;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00027586 File Offset: 0x00025786
		internal Brush e()
		{
			if (this.e == null)
			{
				this.e = new SolidBrush(this.b());
			}
			return this.e;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x000275A7 File Offset: 0x000257A7
		private void k()
		{
			if (this.e != null)
			{
				this.e.Dispose();
				this.e = null;
			}
			this.c();
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000275C9 File Offset: 0x000257C9
		internal void f(Color A_1)
		{
			this.a(A_1);
			if (this.h != A_1)
			{
				this.h = A_1;
				this.l();
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x000275ED File Offset: 0x000257ED
		internal Pen f()
		{
			if (this.f == null)
			{
				this.f = new Pen(this.h);
			}
			return this.f;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0002760E File Offset: 0x0002580E
		private void l()
		{
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			this.g();
			this.c();
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00027636 File Offset: 0x00025836
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0002765A File Offset: 0x0002585A
		[Description("Represents the background color of dropdown windows.")]
		public Color WindowColor
		{
			get
			{
				if (this.a() != null && !this.ShouldSerializeWindowColor())
				{
					return this.a().WindowColor;
				}
				return this.i;
			}
			set
			{
				this.a(value);
				if (value != this.i)
				{
					this.i = value;
					this.m();
				}
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0002767E File Offset: 0x0002587E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWindowColor()
		{
			this.WindowColor = SystemColors.Window;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0002768B File Offset: 0x0002588B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWindowColor()
		{
			return !this.i.Equals(SystemColors.Window);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x000276AB File Offset: 0x000258AB
		internal Brush f()
		{
			if (this.f == null)
			{
				this.f = new SolidBrush(this.WindowColor);
			}
			return this.f;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x000276CC File Offset: 0x000258CC
		private void m()
		{
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			this.c();
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x000276EE File Offset: 0x000258EE
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x00027712 File Offset: 0x00025912
		[Description("Represents the foreground color of dropdown windows.")]
		public Color WindowTextColor
		{
			get
			{
				if (this.a != null && !this.ShouldSerializeWindowTextColor())
				{
					return this.a.WindowTextColor;
				}
				return this.j;
			}
			set
			{
				this.a(value);
				if (this.j != value)
				{
					this.j = value;
					this.n();
				}
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00027736 File Offset: 0x00025936
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWindowTextColor()
		{
			this.WindowTextColor = SystemColors.WindowText;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00027743 File Offset: 0x00025943
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWindowTextColor()
		{
			return !this.j.Equals(SystemColors.WindowText);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00027763 File Offset: 0x00025963
		internal Brush g()
		{
			if (this.g == null)
			{
				this.g = new SolidBrush(this.WindowTextColor);
			}
			return this.g;
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00027784 File Offset: 0x00025984
		internal Pen g()
		{
			if (this.g == null)
			{
				this.g = new Pen(this.WindowTextColor);
			}
			return this.g;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000277A5 File Offset: 0x000259A5
		private void n()
		{
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			if (this.g != null)
			{
				this.g.Dispose();
				this.g = null;
			}
			this.c();
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000277E1 File Offset: 0x000259E1
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x000277E9 File Offset: 0x000259E9
		[Description("Indicates the color that will be blended with the HoverBlendColor when a flat apperance is used.")]
		public Color HoverBaseColor
		{
			get
			{
				return this.k;
			}
			set
			{
				this.a(value);
				if (this.k != value)
				{
					this.k = value;
					this.o();
				}
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0002780D File Offset: 0x00025A0D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBaseColor()
		{
			this.HoverBaseColor = SystemColors.Highlight;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0002781A File Offset: 0x00025A1A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBaseColor()
		{
			return !this.k.Equals(SystemColors.Highlight);
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0002783A File Offset: 0x00025A3A
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x00027842 File Offset: 0x00025A42
		[Description("Represents the color that will be blended with the HoverBaseColor when a flat appearance is used.")]
		public Color HoverBlendColor
		{
			get
			{
				return this.l;
			}
			set
			{
				this.a(value);
				if (!this.l.Equals(value))
				{
					this.l = value;
					this.o();
				}
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00027871 File Offset: 0x00025A71
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBlendColor()
		{
			this.l = SystemColors.Window;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00027880 File Offset: 0x00025A80
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBlendColor()
		{
			return !this.HoverBlendColor.Equals(SystemColors.Window);
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x000278AE File Offset: 0x00025AAE
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x000278B8 File Offset: 0x00025AB8
		[DefaultValue(0.667f)]
		[Description("Indicates the percentage of the HoverBlendColor to blend wiht the HoverBaseColor.")]
		public float HoverBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᓟᓊᓕᓞᓎ"), global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
				}
				if (this.a != value)
				{
					this.a = value;
					this.o();
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00027905 File Offset: 0x00025B05
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00027910 File Offset: 0x00025B10
		[Description("Indicates the percentage of the HoverBlendColor to blend with the HoverBaseColor when the mouse is captured by the button.")]
		[DefaultValue(0.5f)]
		public float HoverSelectedBlend
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᓟᓊᓕᓞᓎ"), global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
				}
				if (this.b != value)
				{
					this.b = value;
					this.o();
				}
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0002795D File Offset: 0x00025B5D
		internal Brush h()
		{
			if (this.h == null)
			{
				this.h = new SolidBrush(ControlStyle.a(this.l, this.k, this.a));
			}
			return this.h;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0002798F File Offset: 0x00025B8F
		internal Brush i()
		{
			if (this.i == null)
			{
				this.i = new SolidBrush(ControlStyle.a(this.l, this.k, this.b));
			}
			return this.i;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000279C2 File Offset: 0x00025BC2
		internal Pen h()
		{
			if (this.h == null)
			{
				this.h = new Pen(this.k);
			}
			return this.h;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000279E4 File Offset: 0x00025BE4
		private static Color a(Color A_0, Color A_1, float A_2)
		{
			int red = (int)((float)A_0.R * A_2 + (float)A_1.R * (1f - A_2));
			int green = (int)((float)A_0.G * A_2 + (float)A_1.G * (1f - A_2));
			int blue = (int)((float)A_0.B * A_2 + (float)A_1.B * (1f - A_2));
			return Color.FromArgb(red, green, blue);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00027A50 File Offset: 0x00025C50
		private void o()
		{
			if (this.h != null)
			{
				this.h.Dispose();
				this.h = null;
			}
			if (this.i != null)
			{
				this.i.Dispose();
				this.i = null;
			}
			if (this.h != null)
			{
				this.h.Dispose();
				this.h = null;
			}
			this.c();
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00027AB4 File Offset: 0x00025CB4
		internal void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			Brush brush = this.a();
			this.b();
			if (A_4)
			{
				switch (this.a)
				{
				case ButtonAppearance.Regular:
					A_2 = JNSDI.a(A_1, this.e(), A_2);
					break;
				case ButtonAppearance.Light3D:
				case ButtonAppearance.PopUp:
					A_2 = JNSDI.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				case ButtonAppearance.Flat:
				case ButtonAppearance.FlatBorderless:
					brush = this.i();
					A_2 = JNSDI.a(A_1, this.h(), A_2);
					break;
				}
			}
			else
			{
				switch (this.a)
				{
				case ButtonAppearance.Regular:
					A_2 = JNSDI.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case ButtonAppearance.Light3D:
					A_2 = JNSDI.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				case ButtonAppearance.Flat:
					if (A_3)
					{
						A_2 = JNSDI.a(A_1, this.h(), A_2);
						brush = this.h();
					}
					else if (this.a != null)
					{
						A_2 = JNSDI.a(A_1, this.a(), A_2);
					}
					else
					{
						A_2 = JNSDI.a(A_1, this.e(), A_2);
					}
					break;
				case ButtonAppearance.FlatBorderless:
					if (A_3)
					{
						A_2 = JNSDI.a(A_1, this.h(), A_2);
						brush = this.h();
					}
					break;
				case ButtonAppearance.PopUp:
					if (A_3)
					{
						A_2 = JNSDI.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else if (this.a != null)
					{
						A_2 = JNSDI.a(A_1, this.a(), A_2);
					}
					else
					{
						A_2 = JNSDI.a(A_1, this.e(), A_2);
					}
					break;
				}
			}
			A_1.FillRectangle(brush, A_2);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00027C24 File Offset: 0x00025E24
		internal void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			Brush brush = this.a();
			if (this.a == ButtonAppearance.Flat || this.a == ButtonAppearance.FlatBorderless)
			{
				if (A_4)
				{
					brush = this.i();
				}
				else if (A_3)
				{
					brush = this.h();
				}
			}
			A_1.FillRectangle(brush, A_2);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00027C6C File Offset: 0x00025E6C
		internal void c(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			if (!A_4)
			{
				switch (this.a)
				{
				case ButtonAppearance.Regular:
					JNSDI.a(A_1, this, A_2, BorderStyle.Raised);
					return;
				case ButtonAppearance.Light3D:
					JNSDI.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					return;
				case ButtonAppearance.Flat:
					if (A_3)
					{
						JNSDI.a(A_1, this.h(), A_2);
						return;
					}
					if (this.a != null)
					{
						JNSDI.a(A_1, this.a(), A_2);
						return;
					}
					JNSDI.a(A_1, this.e(), A_2);
					return;
				case ButtonAppearance.FlatBorderless:
					if (A_3)
					{
						JNSDI.a(A_1, this.h(), A_2);
						return;
					}
					break;
				case ButtonAppearance.PopUp:
					if (A_3)
					{
						JNSDI.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
						return;
					}
					if (this.a != null)
					{
						JNSDI.a(A_1, this.a(), A_2);
						return;
					}
					JNSDI.a(A_1, this.e(), A_2);
					break;
				default:
					return;
				}
				return;
			}
			switch (this.a)
			{
			case ButtonAppearance.Regular:
				JNSDI.a(A_1, this.e(), A_2);
				return;
			case ButtonAppearance.Light3D:
			case ButtonAppearance.PopUp:
				JNSDI.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
				return;
			case ButtonAppearance.Flat:
			case ButtonAppearance.FlatBorderless:
				JNSDI.a(A_1, this.h(), A_2);
				return;
			default:
				return;
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00027D80 File Offset: 0x00025F80
		internal void a(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5)
		{
			if (A_4 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			if (A_5)
			{
				ControlStyle.a(A_1, A_2.Width, A_2, A_3, this.b());
				return;
			}
			if (this.b())
			{
				ControlStyle.a(A_1, A_2.Width, A_2, A_3, this.e());
				return;
			}
			A_2.Offset(1, 1);
			ControlStyle.a(A_1, A_2.Width, A_2, A_3, this.d());
			A_2.Offset(-1, -1);
			ControlStyle.a(A_1, A_2.Width, A_2, A_3, this.e());
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00027E18 File Offset: 0x00026018
		internal void b(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5)
		{
			if (A_4 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			bool flag = false;
			JNSDD jnsdd = this.a(GridStyleArea.EditControls);
			Pen pen;
			if (!A_5)
			{
				if (jnsdd.a() != null)
				{
					pen = new Pen(jnsdd.a().DisabledForegroundColor);
					flag = true;
				}
				else
				{
					pen = this.e();
				}
				if (this.b() || jnsdd.a() != null)
				{
					ControlStyle.b(A_1, A_2.Height, A_2, A_3, pen);
				}
				else
				{
					A_2.Offset(1, 1);
					ControlStyle.b(A_1, A_2.Height, A_2, A_3, this.d());
					A_2.Offset(-1, -1);
					ControlStyle.b(A_1, A_2.Height, A_2, A_3, pen);
				}
			}
			else
			{
				if (jnsdd.a() != null)
				{
					pen = new Pen(jnsdd.a().ControlTextColor);
					flag = true;
				}
				else
				{
					pen = this.b();
				}
				ControlStyle.b(A_1, A_2.Height, A_2, A_3, pen);
			}
			if (flag)
			{
				pen.Dispose();
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00027F04 File Offset: 0x00026104
		internal bool b()
		{
			return this.a == ButtonAppearance.Flat || this.a == ButtonAppearance.FlatBorderless;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00027F1B File Offset: 0x0002611B
		internal bool a(bool A_1)
		{
			return A_1 || (this.a == ButtonAppearance.Flat || this.a == ButtonAppearance.FlatBorderless || this.a == ButtonAppearance.PopUp);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00027F40 File Offset: 0x00026140
		internal void d(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			int num = A_2.Height / 2;
			if (num % 2 == 0)
			{
				num--;
			}
			num -= 2;
			int num2 = num / 2 + 1;
			int num3 = A_2.Top + (A_2.Height - num) / 2 - 1;
			if (A_3 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			JNSDD jnsdd = this.a(GridStyleArea.EditControls);
			Rectangle a_ = new Rectangle(A_2.Left + (A_2.Width - (num + num2 + 1)) / 2, A_2.Top, num2, A_2.Height);
			bool flag = false;
			Pen pen = null;
			if (!A_4)
			{
				if (this.b() || jnsdd.a() != null)
				{
					if (jnsdd.a() != null)
					{
						pen = new Pen(jnsdd.a().DisabledForegroundColor);
						flag = true;
					}
					else
					{
						pen = this.e();
					}
					ControlStyle.b(A_1, A_2.Height, a_, 1, pen);
					ControlStyle.a(A_1, a_.Right + 1, num3, num, pen);
				}
				else
				{
					a_.Offset(1, 1);
					ControlStyle.b(A_1, A_2.Height, a_, 1, this.d());
					ControlStyle.a(A_1, a_.Right + 1, num3 + 1, num, this.d());
					a_.Offset(-1, -1);
					ControlStyle.b(A_1, A_2.Height, a_, 1, this.e());
					ControlStyle.a(A_1, a_.Right + 1, num3, num, this.e());
				}
			}
			else
			{
				if (jnsdd.a() != null)
				{
					pen = new Pen(jnsdd.a().ControlTextColor);
					flag = true;
				}
				else
				{
					pen = this.b();
				}
				ControlStyle.b(A_1, A_2.Height, a_, 1, pen);
				if (flag)
				{
					ControlStyle.a(A_1, a_.Right + 1, num3, num, jnsdd);
				}
				else
				{
					ControlStyle.a(A_1, a_.Right + 1, num3, num, pen);
				}
			}
			if (flag && pen != null)
			{
				pen.Dispose();
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0002811C File Offset: 0x0002631C
		internal void e(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			if (A_3 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			if (A_4)
			{
				ControlStyle.a(A_1, A_2, this.b());
				return;
			}
			if (this.b())
			{
				ControlStyle.a(A_1, A_2, this.e());
				return;
			}
			A_2.Offset(1, 1);
			ControlStyle.a(A_1, A_2, this.d());
			A_2.Offset(-1, -1);
			ControlStyle.a(A_1, A_2, this.e());
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00028194 File Offset: 0x00026394
		internal static void a(Graphics A_0, Rectangle A_1, Brush A_2)
		{
			A_1 = new Rectangle(A_1.Right - 5, A_1.Bottom - 5, 2, 2);
			A_0.FillRectangle(A_2, A_1);
			A_1.X -= 3;
			A_0.FillRectangle(A_2, A_1);
			A_1.X -= 3;
			A_0.FillRectangle(A_2, A_1);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000281F4 File Offset: 0x000263F4
		internal void c(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5)
		{
			int num = A_2.Height / 2;
			if (num % 2 == 0)
			{
				num--;
			}
			int num2 = num / 2 + 1;
			int num3 = A_2.Top + (A_2.Height - num) / 2;
			int num4 = num2 / 2;
			int num5 = num4 * 2 + num2;
			int num6;
			if (A_3 == -1)
			{
				num6 = A_2.Left + (A_2.Width - num5) / 2;
			}
			else
			{
				num6 = A_2.Right - (A_2.Width - num5) / 2 - num4;
			}
			if (A_4 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			Rectangle a_;
			if (A_3 == -1)
			{
				a_ = new Rectangle(num6 + num4 * 2, A_2.Top, num2, A_2.Height);
			}
			else
			{
				a_ = new Rectangle(num6 - num4 - num2, A_2.Top, num2, A_2.Height);
			}
			bool flag = false;
			JNSDD jnsdd = this.a(GridStyleArea.EditControls);
			if (!A_5)
			{
				Pen pen;
				if (jnsdd.a() != null)
				{
					pen = new Pen(this.a(GridStyleArea.EditControls).a().DisabledForegroundColor);
					flag = true;
				}
				else
				{
					pen = this.e();
				}
				if (!this.b() && jnsdd.a() == null)
				{
					a_.Offset(1, 1);
					ControlStyle.b(A_1, A_2.Height, a_, A_3, this.d());
					ControlStyle.a(A_1, num6 + 1, num3 + 1, num, num4, this.d());
					a_.Offset(-1, -1);
					ControlStyle.b(A_1, A_2.Height, a_, A_3, this.e());
					ControlStyle.a(A_1, num6, num3, num, num4, this.e());
					return;
				}
				ControlStyle.b(A_1, A_2.Height, a_, A_3, pen);
				ControlStyle.a(A_1, num6, num3, num, num4, pen);
				if (flag)
				{
					pen.Dispose();
					return;
				}
			}
			else
			{
				Pen pen;
				if (this.a(GridStyleArea.EditControls).a() != null)
				{
					pen = new Pen(this.a(GridStyleArea.EditControls).a().ControlTextColor);
					flag = true;
				}
				else
				{
					pen = this.b();
				}
				ControlStyle.b(A_1, A_2.Height, a_, A_3, pen);
				ControlStyle.a(A_1, num6, num3, num, num4, pen);
				if (flag)
				{
					pen.Dispose();
				}
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00028408 File Offset: 0x00026608
		private static void a(Graphics A_0, int A_1, int A_2, int A_3, int A_4, Pen A_5)
		{
			for (int i = 0; i < A_4; i++)
			{
				A_0.DrawLine(A_5, A_1 + i, A_2, A_1 + i, A_2 + A_3 - 1);
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00028438 File Offset: 0x00026638
		private static void a(Graphics A_0, int A_1, int A_2, int A_3, Pen A_4)
		{
			Rectangle rectangle = new Rectangle(A_1 + 1, A_2 + 1, A_3 - 1, A_3 - 1);
			A_0.DrawLine(A_4, rectangle.Left + 1, rectangle.Top + 1, rectangle.Right - 1, rectangle.Bottom - 1);
			A_0.DrawLine(A_4, rectangle.Left + 1, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Top + 1);
			A_0.DrawLine(A_4, rectangle.Left, rectangle.Top + rectangle.Height / 2, rectangle.Right, rectangle.Top + rectangle.Height / 2);
			A_0.DrawLine(A_4, rectangle.Left + rectangle.Width / 2, rectangle.Top, rectangle.Left + rectangle.Width / 2, rectangle.Bottom);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00028520 File Offset: 0x00026720
		private static void a(Graphics A_0, int A_1, int A_2, int A_3, JNSDD A_4)
		{
			Rectangle rectangle = new Rectangle(A_1 + 1, A_2 + 1, A_3 - 1, A_3 - 1);
			rectangle.Inflate(1, 1);
			Pen pen = new Pen(A_4.a().a(GridColors.HotElement));
			Pen pen2 = new Pen(A_4.a().a(GridColors.HotElementGradient));
			SmoothingMode smoothingMode = A_0.SmoothingMode;
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			A_0.DrawLine(pen2, rectangle.Left + 1, rectangle.Top + 1, rectangle.Right - 1, rectangle.Bottom - 1);
			A_0.DrawLine(pen2, rectangle.Left + 1, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Top + 1);
			A_0.DrawLine(pen, rectangle.Left, rectangle.Top + rectangle.Height / 2, rectangle.Right, rectangle.Top + rectangle.Height / 2);
			A_0.DrawLine(pen, rectangle.Left + rectangle.Width / 2, rectangle.Top, rectangle.Left + rectangle.Width / 2, rectangle.Bottom);
			pen.Dispose();
			pen2.Dispose();
			A_0.SmoothingMode = smoothingMode;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00028658 File Offset: 0x00026858
		internal static void a(Graphics A_0, int A_1, Rectangle A_2, int A_3, Pen A_4)
		{
			int i = A_1 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_3 > 0)
			{
				num2 = A_2.Top + (A_2.Height - num) / 2;
			}
			else
			{
				num2 = A_2.Top + (A_2.Height - num) / 2 + num - 1;
			}
			int num3 = A_2.Left + (A_2.Width - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_0.DrawLine(A_4, num3, num2 - A_3, num3, num2);
				}
				else
				{
					A_0.DrawLine(A_4, num3, num2, num3 + i - 1, num2);
				}
				num3++;
				i -= 2;
				num2 += A_3;
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000286F4 File Offset: 0x000268F4
		private static void b(Graphics A_0, int A_1, Rectangle A_2, int A_3, Pen A_4)
		{
			int i = A_1 / 2;
			if (i % 2 == 0)
			{
				i--;
			}
			int num = i / 2 + 1;
			int num2;
			if (A_3 > 0)
			{
				num2 = A_2.Left + (A_2.Width - num) / 2;
			}
			else
			{
				num2 = A_2.Left + (A_2.Width - num) / 2 + num - 1;
			}
			int num3 = A_2.Top + (A_2.Height - i) / 2;
			while (i >= 0)
			{
				if (i == 1)
				{
					A_0.DrawLine(A_4, num2 - A_3, num3, num2, num3);
				}
				else
				{
					A_0.DrawLine(A_4, num2, num3, num2, num3 + i - 1);
				}
				num2 += A_3;
				i -= 2;
				num3++;
			}
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00028790 File Offset: 0x00026990
		internal JNSO a()
		{
			if (this.a == null)
			{
				this.a = new JNSO(this);
			}
			return this.a;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000287AC File Offset: 0x000269AC
		internal VisualStyle a()
		{
			if (this.a != null)
			{
				return JNSDI.a(this.a.VisualStyle);
			}
			return this.a;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x000287CD File Offset: 0x000269CD
		internal void a(VisualStyle A_1)
		{
			if (A_1 == VisualStyle.Default)
			{
				A_1 = VisualStyle.Standard;
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000287E5 File Offset: 0x000269E5
		internal Office2007ColorScheme a()
		{
			if (this.a != null)
			{
				return JNSDI.a(this.a.Office2007ColorScheme);
			}
			return this.a;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00028806 File Offset: 0x00026A06
		internal void a(Office2007ColorScheme A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00028818 File Offset: 0x00026A18
		internal Color c()
		{
			if (this.a != null)
			{
				return this.a.Office2007CustomColor;
			}
			return this.m;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00028834 File Offset: 0x00026A34
		internal void g(Color A_1)
		{
			if (A_1 != this.m)
			{
				this.m = A_1;
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0002884C File Offset: 0x00026A4C
		internal bool c()
		{
			if (this.a is GridEX)
			{
				return ((GridEX)this.a).FlatBorderInHeaders;
			}
			if (this.a is GridEXPrintDocument)
			{
				GridEXPrintDocument gridEXPrintDocument = (GridEXPrintDocument)this.a;
				if (gridEXPrintDocument.GridEX != null)
				{
					return gridEXPrintDocument.GridEX.FlatBorderInHeaders || gridEXPrintDocument.GridEX.HeaderFormatStyle.Appearance != Appearance.Flat;
				}
			}
			return true;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000288C0 File Offset: 0x00026AC0
		internal void a(Graphics A_1, Rectangle A_2, BorderStyle A_3, bool A_4)
		{
			if (A_3 == BorderStyle.None)
			{
				return;
			}
			JNSDD jnsdd = this.a().a();
			Rectangle a_ = A_2;
			if (jnsdd != null && jnsdd.a())
			{
				if (A_3 != BorderStyle.None)
				{
					Pen pen;
					if (A_4)
					{
						pen = new Pen(jnsdd.a().a(GridColors.ControlBorder));
					}
					else
					{
						pen = new Pen(jnsdd.a().a(GridColors.DisabledBorder));
					}
					a_ = JNSDI.a(A_1, pen, a_);
					pen.Dispose();
					return;
				}
			}
			else
			{
				if (jnsdd != null && jnsdd.b)
				{
					Pen pen2;
					if (A_4)
					{
						pen2 = new Pen(jnsdd.a().a(GridColors.ControlBorder));
					}
					else
					{
						pen2 = new Pen(JNSDI.a(SystemColors.ControlDark, jnsdd.a().a(GridColors.Control), 0.35f));
					}
					JNSDI.a(A_1, pen2, a_);
					pen2.Dispose();
					a_.Inflate(-1, -1);
					if (A_4)
					{
						pen2 = new Pen(SystemColors.Window);
					}
					else
					{
						pen2 = new Pen(JNSDI.a(SystemColors.Window, SystemColors.ControlDark, 0.85f));
					}
					JNSDI.a(A_1, pen2, a_);
					pen2.Dispose();
					return;
				}
				JNSDI.a(A_1, this, a_, A_3);
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000289D5 File Offset: 0x00026BD5
		internal JNSDD a(GridStyleArea A_1)
		{
			if (this.a != null)
			{
				return this.a.GetDrawingStyle(A_1);
			}
			return new JNSDD(null, true);
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x000289F3 File Offset: 0x00026BF3
		Font JNSAB.DefaultFont
		{
			get
			{
				if (this.a != null)
				{
					return this.a.ControlStyleFont;
				}
				return (Font)Control.DefaultFont.Clone();
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00028A18 File Offset: 0x00026C18
		bool JNSAB.RightToLeft
		{
			get
			{
				return this.a != null && this.a.IsRightToLeft;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00028A2F File Offset: 0x00026C2F
		GridEXPrintDocument JNSAB.PrintDocument
		{
			get
			{
				if (this.a is GridEXPrintDocument)
				{
					return (GridEXPrintDocument)this.a;
				}
				return null;
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00028A4B File Offset: 0x00026C4B
		ImageList JNSAB.GetImageList()
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a.GetImageList();
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00028A62 File Offset: 0x00026C62
		bool JNSAB.IsPrinting()
		{
			return this.a is PrintDocument;
		}

		// Token: 0x0400015B RID: 347
		internal const float _Deleted;

		// Token: 0x0400015C RID: 348
		internal const float $FD$B9E;

		// Token: 0x0400015D RID: 349
		internal JNSB a;

		// Token: 0x0400015E RID: 350
		private EventHandler a;

		// Token: 0x0400015F RID: 351
		private ButtonAppearance a = ButtonAppearance.Light3D;

		// Token: 0x04000160 RID: 352
		private Color a = SystemColors.WindowFrame;

		// Token: 0x04000161 RID: 353
		private Color b = SystemColors.Control;

		// Token: 0x04000162 RID: 354
		private JanusColorScheme a;

		// Token: 0x04000163 RID: 355
		private Pen a;

		// Token: 0x04000164 RID: 356
		private Brush a;

		// Token: 0x04000165 RID: 357
		private Color c = SystemColors.ControlText;

		// Token: 0x04000166 RID: 358
		private Brush b;

		// Token: 0x04000167 RID: 359
		private Pen b;

		// Token: 0x04000168 RID: 360
		private Color d = SystemColors.ScrollBar;

		// Token: 0x04000169 RID: 361
		private Brush c;

		// Token: 0x0400016A RID: 362
		private Color e = SystemColors.ControlLight;

		// Token: 0x0400016B RID: 363
		private Pen c;

		// Token: 0x0400016C RID: 364
		private Color f = SystemColors.ControlLightLight;

		// Token: 0x0400016D RID: 365
		private Pen d;

		// Token: 0x0400016E RID: 366
		private Brush d;

		// Token: 0x0400016F RID: 367
		private Color g = SystemColors.ControlDark;

		// Token: 0x04000170 RID: 368
		private Pen e;

		// Token: 0x04000171 RID: 369
		private Brush e;

		// Token: 0x04000172 RID: 370
		private Color h = SystemColors.ControlDarkDark;

		// Token: 0x04000173 RID: 371
		private Pen f;

		// Token: 0x04000174 RID: 372
		private Color i = SystemColors.Window;

		// Token: 0x04000175 RID: 373
		private Brush f;

		// Token: 0x04000176 RID: 374
		private Color j = SystemColors.WindowText;

		// Token: 0x04000177 RID: 375
		private Brush g;

		// Token: 0x04000178 RID: 376
		private Pen g;

		// Token: 0x04000179 RID: 377
		private Color k = SystemColors.Highlight;

		// Token: 0x0400017A RID: 378
		private Color l = SystemColors.Window;

		// Token: 0x0400017B RID: 379
		private float a = 0.667f;

		// Token: 0x0400017C RID: 380
		private float b = 0.5f;

		// Token: 0x0400017D RID: 381
		private Brush h;

		// Token: 0x0400017E RID: 382
		private Brush i;

		// Token: 0x0400017F RID: 383
		private Pen h;

		// Token: 0x04000180 RID: 384
		private JNSO a;

		// Token: 0x04000181 RID: 385
		private VisualStyle a = VisualStyle.Standard;

		// Token: 0x04000182 RID: 386
		private Office2007ColorScheme a;

		// Token: 0x04000183 RID: 387
		private Color m = Color.Empty;
	}
}
