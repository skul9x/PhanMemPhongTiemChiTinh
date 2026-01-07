using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200002F RID: 47
	[ToolboxItem(false)]
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	public class MaskEdit : TextBox
	{
		// Token: 0x06000AA5 RID: 2725 RVA: 0x00052FE4 File Offset: 0x000511E4
		internal static string a(object A_0, string A_1)
		{
			if (A_1 == null || A_1.Length == 0)
			{
				return string.Concat(A_0);
			}
			if (MaskEdit.a == null)
			{
				MaskEdit.a = new MaskEdit(false);
			}
			MaskEdit.a.Text = global::a.a("");
			MaskEdit.a.Mask = A_1;
			MaskEdit.a.Text = string.Concat(A_0);
			return MaskEdit.a.b(false);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00053050 File Offset: 0x00051250
		public MaskEdit()
		{
			this.a = JNSDI.a(this);
			base.AcceptsTab = false;
			this.b = true;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x000530B8 File Offset: 0x000512B8
		internal MaskEdit(bool checkLicense)
		{
			this.b = true;
			if (checkLicense)
			{
				this.a = JNSDI.a(this);
			}
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0005311A File Offset: 0x0005131A
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00053139 File Offset: 0x00051339
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x00053141 File Offset: 0x00051341
		[DefaultValue(false)]
		public bool Numeric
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
				}
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00053154 File Offset: 0x00051354
		protected override void OnEnter(EventArgs e)
		{
			if (this.g)
			{
				this.d = false;
				this.a(this.b(true));
				this.d = true;
			}
			if (!this.h() && this.b)
			{
				base.SelectAll();
			}
			base.OnEnter(e);
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x000531A1 File Offset: 0x000513A1
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x000531AC File Offset: 0x000513AC
		[DefaultValue("")]
		[Localizable(true)]
		[Editor(typeof(InputMaskEditor), typeof(UITypeEditor))]
		public string Mask
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					string text;
					if (this.g)
					{
						text = this.Text;
					}
					else
					{
						text = base.Text;
					}
					this.a = value;
					this.b();
					if (this.g)
					{
						if (!this.a(text, false))
						{
							this.a(0, this.a.Length);
						}
						this.a(this.b(this.Focused));
						return;
					}
					this.Text = text;
				}
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00053227 File Offset: 0x00051427
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00053230 File Offset: 0x00051430
		protected override void OnLeave(EventArgs e)
		{
			if (this.g)
			{
				this.d = false;
				this.a(this.b(false));
				this.d = true;
			}
			base.OnLeave(e);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0005325C File Offset: 0x0005145C
		private bool a(string A_1, bool A_2)
		{
			return this.b(A_1, A_2) || this.c(A_1, A_2);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00053278 File Offset: 0x00051478
		private bool b(string A_1, bool A_2)
		{
			if (A_1.Length > this.a.Length)
			{
				return false;
			}
			this.a(0, this.a.Length);
			int num = 0;
			if (this.e)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					if (A_1.Length > num)
					{
						if (this.a[i].g)
						{
							if (A_1.Substring(num, 1) != this.a[i].a)
							{
								return false;
							}
							num++;
						}
						else if (!this.b(i, A_1[num]))
						{
							if (this.a[i].a)
							{
								return A_2 && char.IsSeparator(A_1[num]);
							}
						}
						else
						{
							this.a[i].a = A_1.Substring(num, 1);
							num++;
						}
					}
				}
			}
			else
			{
				num = A_1.Length - 1;
				for (int j = this.a.Length - 1; j >= 0; j--)
				{
					if (num >= 0)
					{
						if (this.a[j].g)
						{
							if (A_1.Substring(num, 1) != this.a[j].a)
							{
								return false;
							}
							num--;
						}
						else if (!this.b(j, A_1[num]))
						{
							if (this.a[j].a)
							{
								return A_2 && char.IsSeparator(A_1[num]);
							}
						}
						else
						{
							this.a[j].a = A_1.Substring(num, 1);
							num--;
						}
					}
				}
			}
			return this.a(A_2);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00053430 File Offset: 0x00051630
		private bool a(bool A_1)
		{
			if (this.g)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					if (!this.a[i].g)
					{
						if (this.a[i].a && this.a[i].a != null && this.a[i].a.Length == 0)
						{
							return false;
						}
						if (this.a[i].a != null && this.a[i].a.Length > 0 && !this.b(i, this.a[i].a[0]))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00053508 File Offset: 0x00051708
		public bool IsTextValid()
		{
			if (this.a.Length <= 0)
			{
				return true;
			}
			if (!this.g)
			{
				return false;
			}
			bool includeLiterals = this.f;
			this.IncludeLiterals = false;
			string text = this.Text;
			this.IncludeLiterals = includeLiterals;
			return text.Length == 0 || this.a(true);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0005355C File Offset: 0x0005175C
		private bool c(string A_1, bool A_2)
		{
			this.a(0, this.a.Length);
			if (this.e)
			{
				int num = 0;
				for (int i = 0; i < this.a.Length; i++)
				{
					if (A_1.Length > num && !this.a[i].g)
					{
						if (!this.b(i, A_1[num]))
						{
							return false;
						}
						this.a[i].a = A_1.Substring(num, 1);
						num++;
					}
				}
				if (num < A_1.Length)
				{
					return false;
				}
			}
			else
			{
				int num = A_1.Length - 1;
				for (int j = this.a.Length - 1; j >= 0; j--)
				{
					if (num >= 0 && !this.a[j].g)
					{
						if (!this.b(j, A_1[num]))
						{
							return false;
						}
						this.a[j].a = A_1.Substring(num, 1);
						num--;
					}
				}
				if (num != -1)
				{
					return false;
				}
			}
			return this.a(A_2);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0005365C File Offset: 0x0005185C
		private string b(bool A_1)
		{
			if (this.g)
			{
				char value = this.a;
				if (!A_1)
				{
					value = ' ';
				}
				StringBuilder stringBuilder = new StringBuilder(this.a.Length);
				for (int i = 0; i < this.a.Length; i++)
				{
					if (this.a[i].a == null || this.a[i].a.Length == 0)
					{
						stringBuilder.Append(value);
					}
					else
					{
						stringBuilder.Append(this.a[i].a);
					}
				}
				if (this.a())
				{
					stringBuilder.Append(global::a.a("ᒉ"));
				}
				return stringBuilder.ToString();
			}
			return base.Text;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00053715 File Offset: 0x00051915
		private bool a()
		{
			return Environment.OSVersion.Platform == PlatformID.Win32NT && Environment.OSVersion.Version.Major <= 4;
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0005373C File Offset: 0x0005193C
		private void b()
		{
			int num = 0;
			num++;
			if (this.a.Length > 0)
			{
				bool flag = false;
				this.e = true;
				this.g = true;
				int num2 = 0;
				for (int i = 0; i < this.a.Length; i++)
				{
					string text = this.a.Substring(i, 1);
					if (!flag)
					{
						if (text == global::a.a("ᓅ"))
						{
							flag = true;
						}
						else if (text != global::a.a("ᒊ"))
						{
							num2++;
						}
					}
					else
					{
						num2++;
						flag = false;
					}
				}
				flag = false;
				this.a = new MaskEdit.a[num2];
				int num3 = 0;
				for (int j = 0; j < this.a.Length; j++)
				{
					string text2 = this.a.Substring(j, 1);
					if (!flag)
					{
						if (text2 != global::a.a("ᓅ"))
						{
							string key;
							if ((key = text2) == null)
							{
								goto IL_4BC;
							}
							if (<PrivateImplementationDetails>{993AA0B8-4504-432D-8B1F-200988F73949}.a == null)
							{
								<PrivateImplementationDetails>{993AA0B8-4504-432D-8B1F-200988F73949}.a = new Dictionary<string, int>(14)
								{
									{
										global::a.a("ᒊ"),
										0
									},
									{
										global::a.a("ᒙ"),
										1
									},
									{
										global::a.a("ᒢ"),
										2
									},
									{
										global::a.a("ᒌ"),
										3
									},
									{
										global::a.a("ᒵ"),
										4
									},
									{
										global::a.a("ᒨ"),
										5
									},
									{
										global::a.a("ᒪ"),
										6
									},
									{
										global::a.a("ᓊ"),
										7
									},
									{
										global::a.a("ᒏ"),
										8
									},
									{
										global::a.a("ᒬ"),
										9
									},
									{
										global::a.a("ᒗ"),
										10
									},
									{
										global::a.a("ᒕ"),
										11
									},
									{
										global::a.a("ᒣ"),
										12
									},
									{
										global::a.a("ᒘ"),
										13
									}
								};
							}
							int num4;
							if (!<PrivateImplementationDetails>{993AA0B8-4504-432D-8B1F-200988F73949}.a.TryGetValue(key, out num4))
							{
								goto IL_4BC;
							}
							switch (num4)
							{
							case 0:
								this.e = false;
								goto IL_51E;
							case 1:
								this.a[num3].a = true;
								this.a[num3].c = true;
								break;
							case 2:
								this.a[num3].c = true;
								this.a[num3].e = true;
								this.a[num3].d = true;
								break;
							case 3:
								this.a[num3].c = true;
								this.a[num3].e = true;
								this.a[num3].d = true;
								break;
							case 4:
								this.a[num3].a = true;
								this.a[num3].b = true;
								break;
							case 5:
								this.a[num3].b = true;
								break;
							case 6:
								this.a[num3].a = true;
								this.a[num3].c = true;
								this.a[num3].b = true;
								break;
							case 7:
								this.a[num3].c = true;
								this.a[num3].b = true;
								break;
							case 8:
								this.a[num3].a = true;
								this.a[num3].f = true;
								break;
							case 9:
								this.a[num3].f = true;
								break;
							case 10:
								this.a[num3].g = true;
								this.a[num3].a = JNSDI.a().NumberFormat.NumberDecimalSeparator;
								break;
							case 11:
								this.a[num3].g = true;
								this.a[num3].a = JNSDI.a().NumberFormat.NumberGroupSeparator;
								break;
							case 12:
								this.a[num3].g = true;
								this.a[num3].a = JNSDI.a().DateTimeFormat.TimeSeparator;
								break;
							case 13:
								this.a[num3].g = true;
								this.a[num3].a = JNSDI.a().DateTimeFormat.DateSeparator;
								break;
							default:
								goto IL_4BC;
							}
							IL_4E3:
							num3++;
							goto IL_51E;
							IL_4BC:
							this.a[num3].g = true;
							this.a[num3].a = text2;
							goto IL_4E3;
						}
						flag = true;
					}
					else
					{
						this.a[num3].g = true;
						this.a[num3].a = text2;
						num3++;
						flag = false;
					}
					IL_51E:;
				}
				return;
			}
			this.g = false;
			this.a = new MaskEdit.a[0];
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x00053C93 File Offset: 0x00051E93
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x00053C9B File Offset: 0x00051E9B
		[DefaultValue('_')]
		public char PromptChar
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x00053CAD File Offset: 0x00051EAD
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x00053CB5 File Offset: 0x00051EB5
		[DefaultValue(true)]
		public bool IncludeLiterals
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value != this.f)
				{
					this.f = value;
				}
			}
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00053CC8 File Offset: 0x00051EC8
		internal void c()
		{
			string text = this.b(true);
			this.b(text.Length, 0);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00053CEC File Offset: 0x00051EEC
		private string d()
		{
			if (!this.g)
			{
				return base.Text;
			}
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder(this.a.Length);
			for (int i = 0; i < this.a.Length; i++)
			{
				if (this.a[i].a != null && this.a[i].a.Length != 0 && (this.f || !this.a[i].g))
				{
					stringBuilder.Append(this.a[i].a);
					if (!this.a[i].g)
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				return global::a.a("");
			}
			switch (base.CharacterCasing)
			{
			case CharacterCasing.Upper:
				return stringBuilder.ToString().ToUpper();
			case CharacterCasing.Lower:
				return stringBuilder.ToString().ToLower();
			default:
				return stringBuilder.ToString();
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00053DEC File Offset: 0x00051FEC
		[Browsable(false)]
		public string UnmaskedText
		{
			get
			{
				if (this.g)
				{
					StringBuilder stringBuilder = new StringBuilder(this.a.Length);
					for (int i = 0; i < this.a.Length; i++)
					{
						if (this.a[i].a != null && this.a[i].a.Length != 0 && !this.a[i].g)
						{
							stringBuilder.Append(this.a[i].a);
						}
					}
					return stringBuilder.ToString();
				}
				return base.Text;
			}
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00053E85 File Offset: 0x00052085
		internal string e()
		{
			return this.b(false);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00053E8E File Offset: 0x0005208E
		internal string f()
		{
			return this.d();
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00053E96 File Offset: 0x00052096
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x00053EB8 File Offset: 0x000520B8
		public override string Text
		{
			get
			{
				if (this.j || base.DesignMode)
				{
					return base.Text;
				}
				return this.d();
			}
			set
			{
				bool flag = value != this.d();
				this.h = true;
				if (this.a != null && this.a.Length > 0)
				{
					this.a(0, this.a.Length);
					this.g = true;
				}
				if (this.g)
				{
					if (value == null || value.Length == 0)
					{
						this.a(0, this.a.Length);
						this.a(this.b(this.Focused));
					}
					else if (this.a(value, true))
					{
						this.a(this.b(this.Focused));
					}
					else
					{
						this.g = false;
						this.a(value);
					}
				}
				else if (value == null || value.Length == 0)
				{
					if (this.a != null && this.a.Length > 0)
					{
						this.a(0, this.a.Length);
						this.g = true;
						this.a(this.b(this.Focused));
					}
					else
					{
						this.a(value);
					}
				}
				else
				{
					this.a(value);
				}
				this.h = false;
				base.Modified = false;
				if (flag)
				{
					base.OnTextChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00053FE0 File Offset: 0x000521E0
		private int a(int A_1)
		{
			A_1++;
			while (A_1 < this.a.Length && this.a[A_1].g)
			{
				A_1++;
			}
			return A_1;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00054010 File Offset: 0x00052210
		private bool a(int A_1, char A_2)
		{
			if (!this.g)
			{
				return false;
			}
			if (A_1 < 0 || A_1 >= this.a.Length)
			{
				return false;
			}
			if (this.a[A_1].g)
			{
				return this.a(this.a(A_1), A_2);
			}
			if (this.b(A_1, A_2))
			{
				this.a[A_1].a = A_2.ToString(JNSDI.a());
				return true;
			}
			return false;
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00054084 File Offset: 0x00052284
		private void b(int A_1)
		{
			if (this.g && A_1 >= 0 && A_1 < this.a.Length && !this.a[A_1].g)
			{
				this.a[A_1].a = global::a.a("");
			}
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x000540D8 File Offset: 0x000522D8
		private void a(int A_1, int A_2)
		{
			if (A_2 <= 0)
			{
				A_2 = 1;
			}
			for (int i = A_1; i < A_1 + A_2; i++)
			{
				this.b(i);
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00054104 File Offset: 0x00052304
		private bool b(int A_1, char A_2)
		{
			return this.a[A_1].f || (this.a[A_1].c && char.GetUnicodeCategory(A_2) == UnicodeCategory.DecimalDigitNumber) || (this.a[A_1].b && (char.GetUnicodeCategory(A_2) == UnicodeCategory.LowercaseLetter || char.GetUnicodeCategory(A_2) == UnicodeCategory.UppercaseLetter)) || (this.a[A_1].d && char.GetUnicodeCategory(A_2) == UnicodeCategory.SpaceSeparator) || (this.a[A_1].e && (A_2.ToString(JNSDI.a()) == global::a.a("ᒔ") || A_2.ToString(JNSDI.a()) == global::a.a("ᒖ")));
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x000541D9 File Offset: 0x000523D9
		internal bool g()
		{
			return this.h();
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000541E4 File Offset: 0x000523E4
		private bool h()
		{
			for (Control control = JNSDI.b(this); control != null; control = JNSDI.b(control))
			{
				if (control is JNSD)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00054210 File Offset: 0x00052410
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool IsInputKey(Keys keyData)
		{
			switch (keyData)
			{
			case Keys.Prior:
			case Keys.Next:
			case Keys.End:
			case Keys.Home:
			case Keys.Up:
			case Keys.Down:
				if (this.i)
				{
					return false;
				}
				break;
			case Keys.Left:
			case Keys.Right:
				if (!this.h())
				{
					return base.IsInputKey(keyData);
				}
				break;
			}
			if (keyData == Keys.Return)
			{
				return false;
			}
			if (keyData != Keys.Escape)
			{
				switch (keyData)
				{
				case Keys.Prior:
				case Keys.Next:
					return false;
				case Keys.Left:
					return (base.SelectionStart != 0 || base.SelectionLength != 0) && base.IsInputKey(keyData);
				case Keys.Up:
				case Keys.Down:
					if (base.Multiline && this.h())
					{
						if (keyData == Keys.Up)
						{
							if (this.GetLineFromCharIndex(base.SelectionStart) == 0)
							{
								return false;
							}
						}
						else if (this.GetLineFromCharIndex(base.SelectionStart) == this.GetLineFromCharIndex(this.Text.Length))
						{
							return false;
						}
						return base.IsInputKey(keyData);
					}
					return !this.g() && base.IsInputKey(keyData);
				case Keys.Right:
					return (base.SelectionStart != base.Text.Length || base.SelectionLength != 0) && base.IsInputKey(keyData);
				}
				return base.IsInputKey(keyData);
			}
			return false;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0005434C File Offset: 0x0005254C
		private void a(string A_1)
		{
			this.j = true;
			bool modified = base.Modified;
			if (!this.h)
			{
				this.h = true;
				base.Text = A_1;
				this.h = false;
				base.Modified = modified;
				if (this.d)
				{
					base.OnTextChanged(EventArgs.Empty);
				}
			}
			else
			{
				base.Text = A_1;
				base.Modified = modified;
			}
			this.j = false;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000543B8 File Offset: 0x000525B8
		protected override void OnTextChanged(EventArgs e)
		{
			if (this.d)
			{
				this.k = (this.a > 0);
				if (!this.h)
				{
					base.OnTextChanged(e);
				}
				if (this.a > 0)
				{
					this.a--;
					if (this.a == 0)
					{
						this.OnKeyPressed(e);
						return;
					}
				}
				else if (!this.j)
				{
					if (this.g)
					{
						this.a(this.b(this.Focused));
						return;
					}
					this.Text = base.Text;
				}
			}
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00054444 File Offset: 0x00052644
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (!e.Handled && !base.ReadOnly && (!char.IsControl(e.KeyChar) || e.KeyChar == '\b'))
			{
				e.Handled = this.a(e.KeyChar);
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00054490 File Offset: 0x00052690
		internal bool a(char A_1)
		{
			bool result = false;
			this.l = (A_1 == '\b');
			if (A_1 != '\r' && A_1 != '\b')
			{
				this.a = 1;
			}
			else
			{
				this.a = -1;
			}
			if (this.g)
			{
				if (A_1 == '\b')
				{
					if (this.SelectionLength == 0)
					{
						int num = base.SelectionStart - 1;
						if (num >= 0)
						{
							this.b(num);
							base.Modified = true;
							this.a(this.b(true));
							if (num > 0 && this.a != null && this.a.Length > num)
							{
								int num2 = num;
								while (this.a[num2 - 1].g)
								{
									num2--;
									if (num2 < 1)
									{
										break;
									}
								}
								num = num2;
							}
							this.c(num);
						}
					}
					else
					{
						base.Modified = true;
						int selectionStart = base.SelectionStart;
						this.a(base.SelectionStart, this.SelectionLength);
						this.a(this.b(this.Focused));
						this.c(selectionStart);
					}
					result = true;
				}
				else
				{
					int num3 = base.SelectionStart;
					if (num3 >= 0 && num3 < this.a.Length)
					{
						if (this.SelectionLength > 0)
						{
							base.Modified = true;
							this.a(base.SelectionStart, this.SelectionLength);
							this.a(this.b(this.Focused));
							this.c(num3);
							this.SelectionLength = 0;
						}
						if (this.a[num3].g)
						{
							num3 = this.a(num3);
						}
						if (this.a(num3, A_1))
						{
							base.Modified = true;
							this.a(this.b(true));
							this.c(this.a(num3));
							this.SelectionLength = 0;
						}
					}
					result = true;
				}
			}
			else if (this.a && !char.IsDigit(A_1) && A_1 != '\b')
			{
				result = true;
			}
			if (base.TextAlign == HorizontalAlignment.Left && this.SelectedText.Length > 0)
			{
				this.a++;
			}
			return result;
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00054680 File Offset: 0x00052880
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x000546DB File Offset: 0x000528DB
		public new string SelectedText
		{
			get
			{
				int num = base.SelectionStart;
				int num2 = this.SelectionLength;
				if (num2 < 0)
				{
					num += num2;
					num2 *= -1;
				}
				if (num2 == 0)
				{
					return global::a.a("");
				}
				if (num >= this.Text.Length)
				{
					return global::a.a("");
				}
				return this.Text.Substring(num, num2);
			}
			set
			{
				base.SelectedText = value;
			}
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x000546E4 File Offset: 0x000528E4
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (this.g && e.KeyCode == Keys.Delete && !base.ReadOnly && !e.Handled)
			{
				int selectionStart = base.SelectionStart;
				this.a(base.SelectionStart, this.SelectionLength);
				this.a(this.b(this.Focused));
				this.c(selectionStart);
				this.SelectionLength = 0;
				e.Handled = true;
			}
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0005475A File Offset: 0x0005295A
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00054773 File Offset: 0x00052973
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0005478C File Offset: 0x0005298C
		protected internal virtual void OnKeyPressed(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x000547A3 File Offset: 0x000529A3
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.c)
			{
				if (keyData == Keys.Return)
				{
					this.OnReturnKey(EventArgs.Empty);
					return true;
				}
				if (keyData == Keys.Escape)
				{
					this.OnEscapeKey(EventArgs.Empty);
					return true;
				}
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x000547D8 File Offset: 0x000529D8
		private GridEX i()
		{
			Control control = JNSDI.b(this);
			while (control != null && !(control is GridEX))
			{
				control = JNSDI.b(control);
			}
			return (GridEX)control;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00054806 File Offset: 0x00052A06
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0005481F File Offset: 0x00052A1F
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00054838 File Offset: 0x00052A38
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnReturnKey(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0005484F File Offset: 0x00052A4F
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void e(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Combine(this.c, A_1);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00054868 File Offset: 0x00052A68
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void f(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Remove(this.c, A_1);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00054881 File Offset: 0x00052A81
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnEscapeKey(EventArgs e)
		{
			if (this.c != null)
			{
				this.c(this, e);
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00054898 File Offset: 0x00052A98
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			switch (m.Msg)
			{
			case 768:
				if (!this.k())
				{
					base.WndProc(ref m);
					return;
				}
				break;
			case 769:
				if (!this.g)
				{
					base.WndProc(ref m);
					return;
				}
				if (this.f)
				{
					Clipboard.SetDataObject(this.b(false));
					return;
				}
				Clipboard.SetDataObject(this.UnmaskedText);
				return;
			case 770:
				this.l();
				return;
			default:
				base.WndProc(ref m);
				break;
			}
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00054918 File Offset: 0x00052B18
		private bool j()
		{
			bool result;
			try
			{
				if (this.SelectionLength > 0 && this.g)
				{
					int selectionStart = base.SelectionStart;
					string text = global::a.a("");
					for (int i = base.SelectionStart; i < base.SelectionStart + this.SelectionLength; i++)
					{
						if (i < this.a.Length)
						{
							text += this.a[i].a;
						}
					}
					Clipboard.SetDataObject(text);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x000549AC File Offset: 0x00052BAC
		private bool k()
		{
			bool result;
			try
			{
				if (this.SelectionLength > 0 && this.g)
				{
					int selectionStart = base.SelectionStart;
					string text = global::a.a("");
					for (int i = base.SelectionStart; i < base.SelectionStart + this.SelectionLength; i++)
					{
						if (i < this.a.Length)
						{
							if (this.a[i].a == null || this.a[i].a.Length == 0)
							{
								text += this.a;
							}
							else
							{
								text += this.a[i].a;
							}
							this.b(i);
						}
					}
					Clipboard.SetDataObject(text);
					this.a(this.b(true));
					this.c(selectionStart);
					this.SelectionLength = 0;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00054AA8 File Offset: 0x00052CA8
		private void l()
		{
			if (base.ReadOnly)
			{
				return;
			}
			try
			{
				IDataObject dataObject = Clipboard.GetDataObject();
				if (dataObject != null && dataObject.GetDataPresent(typeof(string)))
				{
					string text = (string)dataObject.GetData(typeof(string));
					if (!this.Multiline)
					{
						text = text.Replace(global::a.a("ᑳ"), global::a.a("ᒉ"));
					}
					if (this.g)
					{
						for (int i = 0; i < text.Length; i++)
						{
							this.a(text[i]);
						}
					}
					else
					{
						if (this.a)
						{
							string text2 = global::a.a("");
							for (int j = 0; j < text.Length; j++)
							{
								if (!this.a(text[j]))
								{
									text2 += text[j];
								}
							}
							text = text2;
						}
						string text3 = this.Text;
						if (this.SelectionLength > 0)
						{
							text3 = text3.Substring(0, base.SelectionStart) + text + text3.Substring(base.SelectionStart + this.SelectionLength);
						}
						else
						{
							text3 = text3.Insert(base.SelectionStart, text);
						}
						if (this.MaxLength > 0 && text3.Length > this.MaxLength)
						{
							text3 = text3.Substring(0, this.MaxLength);
						}
						int a_ = base.SelectionStart + text.Length;
						this.Text = text3;
						this.c(a_);
						this.SelectionLength = 0;
						base.ScrollToCaret();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00054C58 File Offset: 0x00052E58
		private int m()
		{
			return base.SelectionStart;
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00054C60 File Offset: 0x00052E60
		private void c(int A_1)
		{
			this.d(A_1);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x00054C69 File Offset: 0x00052E69
		private void d(int A_1)
		{
			this.SelectionLength = 0;
			base.SelectionStart = A_1;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00054C79 File Offset: 0x00052E79
		internal void b(int A_1, int A_2)
		{
			JNSDB.a(base.Handle, 177, (IntPtr)A_1, (IntPtr)A_2);
			base.ScrollToCaret();
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00054C9E File Offset: 0x00052E9E
		protected override void OnTextAlignChanged(EventArgs e)
		{
			base.RecreateHandle();
			base.OnTextAlignChanged(e);
		}

		// Token: 0x040003ED RID: 1005
		internal static MaskEdit a;

		// Token: 0x040003EE RID: 1006
		private GridEXLicenseProvider.a a;

		// Token: 0x040003EF RID: 1007
		private bool a;

		// Token: 0x040003F0 RID: 1008
		internal bool b;

		// Token: 0x040003F1 RID: 1009
		private string a = global::a.a("");

		// Token: 0x040003F2 RID: 1010
		internal bool c;

		// Token: 0x040003F3 RID: 1011
		private bool d = true;

		// Token: 0x040003F4 RID: 1012
		private bool e = true;

		// Token: 0x040003F5 RID: 1013
		private MaskEdit.a[] a = new MaskEdit.a[0];

		// Token: 0x040003F6 RID: 1014
		private char a = '_';

		// Token: 0x040003F7 RID: 1015
		private bool f = true;

		// Token: 0x040003F8 RID: 1016
		private bool g;

		// Token: 0x040003F9 RID: 1017
		private bool h;

		// Token: 0x040003FA RID: 1018
		internal bool i;

		// Token: 0x040003FB RID: 1019
		private bool j;

		// Token: 0x040003FC RID: 1020
		internal bool k;

		// Token: 0x040003FD RID: 1021
		internal bool l;

		// Token: 0x040003FE RID: 1022
		private int a;

		// Token: 0x040003FF RID: 1023
		private EventHandler a;

		// Token: 0x04000400 RID: 1024
		private EventHandler b;

		// Token: 0x04000401 RID: 1025
		private EventHandler c;

		// Token: 0x02000192 RID: 402
		private struct a
		{
			// Token: 0x04000BA9 RID: 2985
			internal bool a;

			// Token: 0x04000BAA RID: 2986
			internal string a;

			// Token: 0x04000BAB RID: 2987
			internal bool b;

			// Token: 0x04000BAC RID: 2988
			internal bool c;

			// Token: 0x04000BAD RID: 2989
			internal bool d;

			// Token: 0x04000BAE RID: 2990
			internal bool e;

			// Token: 0x04000BAF RID: 2991
			internal bool f;

			// Token: 0x04000BB0 RID: 2992
			internal bool g;
		}
	}
}
