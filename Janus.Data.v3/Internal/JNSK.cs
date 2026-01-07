using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Janus.Data.Internal
{
	// Token: 0x02000065 RID: 101
	internal class JNSK
	{
		// Token: 0x060007AA RID: 1962 RVA: 0x000159FB File Offset: 0x000149FB
		internal JNSK(DataSourceManager manager)
		{
			this.a = manager;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00015A1D File Offset: 0x00014A1D
		internal void a(string A_1)
		{
			if (A_1 == null)
			{
				A_1 = global::a.a("");
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00015A4C File Offset: 0x00014A4C
		internal string a(object A_1)
		{
			string text = string.Concat(A_1);
			if (!this.b || text.Length == 0)
			{
				return text;
			}
			if (this.a(text))
			{
				return this.a();
			}
			return text;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00015A84 File Offset: 0x00014A84
		private void a()
		{
			int num = 0;
			num++;
			if (this.a.Length > 0)
			{
				bool flag = false;
				this.a = true;
				this.b = true;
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
				this.a = new JNSK.a[num2];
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
								goto IL_4D4;
							}
							if (<PrivateImplementationDetails>{0276E504-DDD2-403B-B1CE-F900AF0ED68D}.a == null)
							{
								<PrivateImplementationDetails>{0276E504-DDD2-403B-B1CE-F900AF0ED68D}.a = new Dictionary<string, int>(14)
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
							if (!<PrivateImplementationDetails>{0276E504-DDD2-403B-B1CE-F900AF0ED68D}.a.TryGetValue(key, out num4))
							{
								goto IL_4D4;
							}
							switch (num4)
							{
							case 0:
								this.a = false;
								goto IL_536;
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
								this.a[num3].a = this.a.CurrentCulture.NumberFormat.NumberDecimalSeparator;
								break;
							case 11:
								this.a[num3].g = true;
								this.a[num3].a = this.a.CurrentCulture.NumberFormat.NumberGroupSeparator;
								break;
							case 12:
								this.a[num3].g = true;
								this.a[num3].a = this.a.CurrentCulture.DateTimeFormat.TimeSeparator;
								break;
							case 13:
								this.a[num3].g = true;
								this.a[num3].a = this.a.CurrentCulture.DateTimeFormat.DateSeparator;
								break;
							default:
								goto IL_4D4;
							}
							IL_4FB:
							num3++;
							goto IL_536;
							IL_4D4:
							this.a[num3].g = true;
							this.a[num3].a = text2;
							goto IL_4FB;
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
					IL_536:;
				}
				return;
			}
			this.b = false;
			this.a = new JNSK.a[0];
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00015FF4 File Offset: 0x00014FF4
		private void b()
		{
			if (this.b)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					if (!this.a[i].g)
					{
						this.a[i].a = global::a.a("");
					}
				}
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0001604A File Offset: 0x0001504A
		private bool a(string A_1)
		{
			return this.b(A_1) || this.c(A_1);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00016064 File Offset: 0x00015064
		private bool b(string A_1)
		{
			if (A_1.Length > this.a.Length)
			{
				return false;
			}
			this.b();
			int num = 0;
			if (this.a)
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
						else if (!this.a(i, A_1[num]))
						{
							if (this.a[i].a)
							{
								return false;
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
						else if (!this.a(j, A_1[num]))
						{
							if (this.a[j].a)
							{
								return false;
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
			return this.a();
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x000161E8 File Offset: 0x000151E8
		private bool c(string A_1)
		{
			this.b();
			if (this.a)
			{
				int num = 0;
				for (int i = 0; i < this.a.Length; i++)
				{
					if (A_1.Length > num && !this.a[i].g)
					{
						if (!this.a(i, A_1[num]))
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
						if (!this.a(j, A_1[num]))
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
			return this.a();
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x000162E0 File Offset: 0x000152E0
		private string a()
		{
			char value = ' ';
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
			return stringBuilder.ToString();
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00016364 File Offset: 0x00015364
		private bool a(int A_1, char A_2)
		{
			return this.a[A_1].f || (this.a[A_1].c && char.GetUnicodeCategory(A_2) == UnicodeCategory.DecimalDigitNumber) || (this.a[A_1].b && (char.GetUnicodeCategory(A_2) == UnicodeCategory.LowercaseLetter || char.GetUnicodeCategory(A_2) == UnicodeCategory.UppercaseLetter)) || (this.a[A_1].d && char.GetUnicodeCategory(A_2) == UnicodeCategory.SpaceSeparator) || (this.a[A_1].e && (A_2.ToString(this.a.CurrentCulture) == global::a.a("ᒔ") || A_2.ToString(this.a.CurrentCulture) == global::a.a("ᒖ")));
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00016448 File Offset: 0x00015448
		private bool a()
		{
			if (this.b)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					if (!this.a[i].g)
					{
						if (this.a[i].a && this.a[i].a != null && this.a[i].a.Length == 0)
						{
							return false;
						}
						if (this.a[i].a != null && this.a[i].a.Length > 0 && !this.a(i, this.a[i].a[0]))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x040001C7 RID: 455
		private string a;

		// Token: 0x040001C8 RID: 456
		private DataSourceManager a;

		// Token: 0x040001C9 RID: 457
		private bool a = true;

		// Token: 0x040001CA RID: 458
		private JNSK.a[] a = new JNSK.a[0];

		// Token: 0x040001CB RID: 459
		private bool b;

		// Token: 0x02000071 RID: 113
		private struct a
		{
			// Token: 0x040001DF RID: 479
			internal bool a;

			// Token: 0x040001E0 RID: 480
			internal string a;

			// Token: 0x040001E1 RID: 481
			internal bool b;

			// Token: 0x040001E2 RID: 482
			internal bool c;

			// Token: 0x040001E3 RID: 483
			internal bool d;

			// Token: 0x040001E4 RID: 484
			internal bool e;

			// Token: 0x040001E5 RID: 485
			internal bool f;

			// Token: 0x040001E6 RID: 486
			internal bool g;
		}
	}
}
