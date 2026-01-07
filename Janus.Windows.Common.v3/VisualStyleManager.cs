using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.Common.Design;

namespace Janus.Windows.Common
{
	// Token: 0x02000012 RID: 18
	[Designer(typeof(VisualStyleManagerDesigner))]
	public class VisualStyleManager : Component
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000069E4 File Offset: 0x000059E4
		public static bool DefaultUseCompatibleTextRendering
		{
			get
			{
				if (VisualStyleManager.a == null)
				{
					Label label = new Label();
					VisualStyleManager.a = new bool?(label.UseCompatibleTextRendering);
					label.Dispose();
				}
				return VisualStyleManager.a.Value;
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006A23 File Offset: 0x00005A23
		public VisualStyleManager()
		{
			this.a();
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006A31 File Offset: 0x00005A31
		public VisualStyleManager(IContainer container)
		{
			container.Add(this);
			this.a();
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006A46 File Offset: 0x00005A46
		private void a()
		{
			this.a = new JanusColorSchemeCollection(this);
			this.a = global::a.a("");
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006A78 File Offset: 0x00005A78
		private void a(object A_1, EventArgs A_2)
		{
			foreach (object obj in this.a)
			{
				JanusColorScheme colorScheme = (JanusColorScheme)obj;
				this.OnColorSchemeChanged(new ColorSchemeChangedEventArgs(colorScheme));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006AD8 File Offset: 0x00005AD8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public JanusColorSchemeCollection ColorSchemes
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006AE0 File Offset: 0x00005AE0
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00006AE8 File Offset: 0x00005AE8
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[DefaultValue("")]
		public string DefaultColorScheme
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.OnColorSchemeChanged(new ColorSchemeChangedEventArgs(this.ColorSchemes[this.a]));
				}
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006B1B File Offset: 0x00005B1B
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				VisualStyleManager.Office2007DefaultChanged -= this.a;
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006B38 File Offset: 0x00005B38
		public void AddControl(Control ctl, bool includeChildren)
		{
			if (ctl is ISupportVisualStyles)
			{
				ISupportVisualStyles supportVisualStyles = (ISupportVisualStyles)ctl;
				supportVisualStyles.VisualStyleManager = this;
				supportVisualStyles.ColorScheme = null;
			}
			if (includeChildren)
			{
				foreach (object obj in ctl.Controls)
				{
					Control ctl2 = (Control)obj;
					this.AddControl(ctl2, true);
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006BB4 File Offset: 0x00005BB4
		public void AddControl(Control ctl, string colorScheme, bool includeChildren)
		{
			if (ctl is ISupportVisualStyles)
			{
				ISupportVisualStyles supportVisualStyles = (ISupportVisualStyles)ctl;
				supportVisualStyles.VisualStyleManager = this;
				supportVisualStyles.ColorScheme = colorScheme;
			}
			if (includeChildren)
			{
				foreach (object obj in ctl.Controls)
				{
					Control control = (Control)obj;
					this.AddControl(ctl, colorScheme, true);
				}
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006C30 File Offset: 0x00005C30
		internal void a(JanusColorScheme A_1)
		{
			this.OnColorSchemeChanged(new ColorSchemeChangedEventArgs(A_1));
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000F9 RID: 249 RVA: 0x00006C3E File Offset: 0x00005C3E
		// (remove) Token: 0x060000FA RID: 250 RVA: 0x00006C57 File Offset: 0x00005C57
		public event ColorSchemeChangedEventHandler ColorSchemeChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (ColorSchemeChangedEventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (ColorSchemeChangedEventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006C70 File Offset: 0x00005C70
		protected virtual void OnColorSchemeChanged(ColorSchemeChangedEventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00006C87 File Offset: 0x00005C87
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00006C90 File Offset: 0x00005C90
		public static Office2007ColorScheme DefaultOffice2007ColorScheme
		{
			get
			{
				return VisualStyleManager.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == Office2007ColorScheme.Default)
				{
					value = Office2007ColorScheme.Blue;
				}
				if (VisualStyleManager.a != value)
				{
					VisualStyleManager.a = value;
					VisualStyleManager.a(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎ"));
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00006CDD File Offset: 0x00005CDD
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00006CE4 File Offset: 0x00005CE4
		public static Color DefaultOffice2007CustomColor
		{
			get
			{
				return VisualStyleManager.a;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException(global::a.a("ᒬᓘᓕᓘᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓎᓖᓙᓝᓢ"));
				}
				if (value.A != 255)
				{
					throw new ArgumentException(global::a.a("ᒬᓘᓕᓘᓛᒉᓖᓞᓜᓝᒉᓋᓎᒉᓜᓘᓕᓒᓍ"));
				}
				if (value != VisualStyleManager.a)
				{
					VisualStyleManager.a = value;
					VisualStyleManager.a(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛ"));
				}
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000100 RID: 256 RVA: 0x00006D4A File Offset: 0x00005D4A
		// (remove) Token: 0x06000101 RID: 257 RVA: 0x00006D61 File Offset: 0x00005D61
		public static event EventHandler Office2007DefaultChanged
		{
			add
			{
				VisualStyleManager.a = (Delegate.Combine(VisualStyleManager.a, value) as EventHandler);
			}
			remove
			{
				VisualStyleManager.a = (Delegate.Remove(VisualStyleManager.a, value) as EventHandler);
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00006D78 File Offset: 0x00005D78
		private static void a(string A_0)
		{
			Office2007SchemeInformation.a();
			if (VisualStyleManager.a != null)
			{
				VisualStyleManager.a(null, EventArgs.Empty);
			}
		}

		// Token: 0x04000072 RID: 114
		private static bool? a;

		// Token: 0x04000073 RID: 115
		private JanusColorSchemeCollection a;

		// Token: 0x04000074 RID: 116
		private string a;

		// Token: 0x04000075 RID: 117
		private ColorSchemeChangedEventHandler a;

		// Token: 0x04000076 RID: 118
		private static Office2007ColorScheme a = Office2007ColorScheme.Blue;

		// Token: 0x04000077 RID: 119
		private static Color a = SystemColors.Control;

		// Token: 0x04000078 RID: 120
		private static EventHandler a;
	}
}
