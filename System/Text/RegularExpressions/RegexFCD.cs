using System;
using System.Globalization;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000693 RID: 1683
	internal sealed class RegexFCD
	{
		// Token: 0x06003E93 RID: 16019 RVA: 0x0010428C File Offset: 0x0010248C
		internal static RegexPrefix FirstChars(RegexTree t)
		{
			RegexFCD regexFCD = new RegexFCD();
			RegexFC regexFC = regexFCD.RegexFCFromRegexTree(t);
			if (regexFC == null || regexFC._nullable)
			{
				return null;
			}
			CultureInfo culture = ((t._options & RegexOptions.CultureInvariant) != RegexOptions.None) ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture;
			return new RegexPrefix(regexFC.GetFirstChars(culture), regexFC.IsCaseInsensitive());
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x001042E4 File Offset: 0x001024E4
		internal static RegexPrefix Prefix(RegexTree tree)
		{
			RegexNode regexNode = null;
			int num = 0;
			RegexNode regexNode2 = tree._root;
			for (;;)
			{
				int type = regexNode2._type;
				switch (type)
				{
				case 3:
				case 6:
					goto IL_C3;
				case 4:
				case 5:
				case 7:
				case 8:
				case 10:
				case 11:
				case 13:
				case 17:
				case 22:
				case 24:
				case 26:
				case 27:
				case 29:
					goto IL_135;
				case 9:
					goto IL_FD;
				case 12:
					goto IL_11E;
				case 14:
				case 15:
				case 16:
				case 18:
				case 19:
				case 20:
				case 21:
				case 23:
				case 30:
				case 31:
					break;
				case 25:
					if (regexNode2.ChildCount() > 0)
					{
						regexNode = regexNode2;
						num = 0;
					}
					break;
				case 28:
				case 32:
					regexNode2 = regexNode2.Child(0);
					regexNode = null;
					continue;
				default:
					if (type != 41)
					{
						goto Block_2;
					}
					break;
				}
				if (regexNode == null || num >= regexNode.ChildCount())
				{
					goto IL_147;
				}
				regexNode2 = regexNode.Child(num++);
			}
			Block_2:
			goto IL_135;
			IL_C3:
			if (regexNode2._m > 0)
			{
				string prefix = string.Empty.PadRight(regexNode2._m, regexNode2._ch);
				return new RegexPrefix(prefix, (regexNode2._options & RegexOptions.IgnoreCase) > RegexOptions.None);
			}
			return RegexPrefix.Empty;
			IL_FD:
			return new RegexPrefix(regexNode2._ch.ToString(CultureInfo.InvariantCulture), (regexNode2._options & RegexOptions.IgnoreCase) > RegexOptions.None);
			IL_11E:
			return new RegexPrefix(regexNode2._str, (regexNode2._options & RegexOptions.IgnoreCase) > RegexOptions.None);
			IL_135:
			return RegexPrefix.Empty;
			IL_147:
			return RegexPrefix.Empty;
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x00104450 File Offset: 0x00102650
		internal static int Anchors(RegexTree tree)
		{
			RegexNode regexNode = null;
			int num = 0;
			int num2 = 0;
			RegexNode regexNode2 = tree._root;
			int type;
			for (;;)
			{
				type = regexNode2._type;
				switch (type)
				{
				case 14:
				case 15:
				case 16:
				case 18:
				case 19:
				case 20:
				case 21:
					goto IL_91;
				case 17:
				case 22:
				case 24:
				case 26:
				case 27:
				case 29:
					return num2;
				case 23:
				case 30:
				case 31:
					goto IL_A1;
				case 25:
					if (regexNode2.ChildCount() > 0)
					{
						regexNode = regexNode2;
						num = 0;
						goto IL_A1;
					}
					goto IL_A1;
				case 28:
				case 32:
					regexNode2 = regexNode2.Child(0);
					regexNode = null;
					continue;
				}
				break;
				IL_A1:
				if (regexNode == null || num >= regexNode.ChildCount())
				{
					return num2;
				}
				regexNode2 = regexNode.Child(num++);
			}
			if (type != 41)
			{
				return num2;
			}
			IL_91:
			return num2 | RegexFCD.AnchorFromType(regexNode2._type);
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x0010451C File Offset: 0x0010271C
		private static int AnchorFromType(int type)
		{
			switch (type)
			{
			case 14:
				return 2;
			case 15:
				return 8;
			case 16:
				return 64;
			case 17:
				break;
			case 18:
				return 1;
			case 19:
				return 4;
			case 20:
				return 16;
			case 21:
				return 32;
			default:
				if (type == 41)
				{
					return 128;
				}
				break;
			}
			return 0;
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x00104571 File Offset: 0x00102771
		private RegexFCD()
		{
			this._fcStack = new RegexFC[32];
			this._intStack = new int[32];
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x00104594 File Offset: 0x00102794
		private void PushInt(int I)
		{
			if (this._intDepth >= this._intStack.Length)
			{
				int[] array = new int[this._intDepth * 2];
				Array.Copy(this._intStack, 0, array, 0, this._intDepth);
				this._intStack = array;
			}
			int[] intStack = this._intStack;
			int intDepth = this._intDepth;
			this._intDepth = intDepth + 1;
			intStack[intDepth] = I;
		}

		// Token: 0x06003E99 RID: 16025 RVA: 0x001045F3 File Offset: 0x001027F3
		private bool IntIsEmpty()
		{
			return this._intDepth == 0;
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x00104600 File Offset: 0x00102800
		private int PopInt()
		{
			int[] intStack = this._intStack;
			int num = this._intDepth - 1;
			this._intDepth = num;
			return intStack[num];
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x00104628 File Offset: 0x00102828
		private void PushFC(RegexFC fc)
		{
			if (this._fcDepth >= this._fcStack.Length)
			{
				RegexFC[] array = new RegexFC[this._fcDepth * 2];
				Array.Copy(this._fcStack, 0, array, 0, this._fcDepth);
				this._fcStack = array;
			}
			RegexFC[] fcStack = this._fcStack;
			int fcDepth = this._fcDepth;
			this._fcDepth = fcDepth + 1;
			fcStack[fcDepth] = fc;
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x00104687 File Offset: 0x00102887
		private bool FCIsEmpty()
		{
			return this._fcDepth == 0;
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x00104694 File Offset: 0x00102894
		private RegexFC PopFC()
		{
			RegexFC[] fcStack = this._fcStack;
			int num = this._fcDepth - 1;
			this._fcDepth = num;
			return fcStack[num];
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x001046B9 File Offset: 0x001028B9
		private RegexFC TopFC()
		{
			return this._fcStack[this._fcDepth - 1];
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x001046CC File Offset: 0x001028CC
		private RegexFC RegexFCFromRegexTree(RegexTree tree)
		{
			RegexNode regexNode = tree._root;
			int num = 0;
			for (;;)
			{
				if (regexNode._children == null)
				{
					this.CalculateFC(regexNode._type, regexNode, 0);
				}
				else if (num < regexNode._children.Count && !this._skipAllChildren)
				{
					this.CalculateFC(regexNode._type | 64, regexNode, num);
					if (!this._skipchild)
					{
						regexNode = regexNode._children[num];
						this.PushInt(num);
						num = 0;
						continue;
					}
					num++;
					this._skipchild = false;
					continue;
				}
				this._skipAllChildren = false;
				if (this.IntIsEmpty())
				{
					goto IL_B9;
				}
				num = this.PopInt();
				regexNode = regexNode._next;
				this.CalculateFC(regexNode._type | 128, regexNode, num);
				if (this._failed)
				{
					break;
				}
				num++;
			}
			return null;
			IL_B9:
			if (this.FCIsEmpty())
			{
				return null;
			}
			return this.PopFC();
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x001047A2 File Offset: 0x001029A2
		private void SkipChild()
		{
			this._skipchild = true;
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x001047AC File Offset: 0x001029AC
		private void CalculateFC(int NodeType, RegexNode node, int CurIndex)
		{
			bool caseInsensitive = false;
			bool flag = false;
			if (NodeType <= 13)
			{
				if ((node._options & RegexOptions.IgnoreCase) != RegexOptions.None)
				{
					caseInsensitive = true;
				}
				if ((node._options & RegexOptions.RightToLeft) != RegexOptions.None)
				{
					flag = true;
				}
			}
			switch (NodeType)
			{
			case 3:
			case 6:
				this.PushFC(new RegexFC(node._ch, false, node._m == 0, caseInsensitive));
				return;
			case 4:
			case 7:
				this.PushFC(new RegexFC(node._ch, true, node._m == 0, caseInsensitive));
				return;
			case 5:
			case 8:
				this.PushFC(new RegexFC(node._str, node._m == 0, caseInsensitive));
				return;
			case 9:
			case 10:
				this.PushFC(new RegexFC(node._ch, NodeType == 10, false, caseInsensitive));
				return;
			case 11:
				this.PushFC(new RegexFC(node._str, false, caseInsensitive));
				return;
			case 12:
				if (node._str.Length == 0)
				{
					this.PushFC(new RegexFC(true));
					return;
				}
				if (!flag)
				{
					this.PushFC(new RegexFC(node._str[0], false, false, caseInsensitive));
					return;
				}
				this.PushFC(new RegexFC(node._str[node._str.Length - 1], false, false, caseInsensitive));
				return;
			case 13:
				this.PushFC(new RegexFC("\0\u0001\0\0", true, false));
				return;
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 41:
			case 42:
				this.PushFC(new RegexFC(true));
				return;
			case 23:
				this.PushFC(new RegexFC(true));
				return;
			case 24:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 40:
				break;
			default:
				switch (NodeType)
				{
				case 88:
				case 89:
				case 90:
				case 91:
				case 92:
				case 93:
				case 96:
				case 97:
					break;
				case 94:
				case 95:
					this.SkipChild();
					this.PushFC(new RegexFC(true));
					return;
				case 98:
					if (CurIndex == 0)
					{
						this.SkipChild();
						return;
					}
					break;
				default:
					switch (NodeType)
					{
					case 152:
					case 161:
						if (CurIndex != 0)
						{
							RegexFC fc = this.PopFC();
							RegexFC regexFC = this.TopFC();
							this._failed = !regexFC.AddFC(fc, false);
							return;
						}
						break;
					case 153:
						if (CurIndex != 0)
						{
							RegexFC fc2 = this.PopFC();
							RegexFC regexFC2 = this.TopFC();
							this._failed = !regexFC2.AddFC(fc2, true);
						}
						if (!this.TopFC()._nullable)
						{
							this._skipAllChildren = true;
							return;
						}
						break;
					case 154:
					case 155:
						if (node._m == 0)
						{
							this.TopFC()._nullable = true;
							return;
						}
						break;
					case 156:
					case 157:
					case 158:
					case 159:
					case 160:
						break;
					case 162:
						if (CurIndex > 1)
						{
							RegexFC fc3 = this.PopFC();
							RegexFC regexFC3 = this.TopFC();
							this._failed = !regexFC3.AddFC(fc3, false);
							return;
						}
						break;
					default:
						goto IL_312;
					}
					break;
				}
				return;
			}
			IL_312:
			throw new ArgumentException(SR.GetString("UnexpectedOpcode", new object[]
			{
				NodeType.ToString(CultureInfo.CurrentCulture)
			}));
		}

		// Token: 0x04002DA4 RID: 11684
		private int[] _intStack;

		// Token: 0x04002DA5 RID: 11685
		private int _intDepth;

		// Token: 0x04002DA6 RID: 11686
		private RegexFC[] _fcStack;

		// Token: 0x04002DA7 RID: 11687
		private int _fcDepth;

		// Token: 0x04002DA8 RID: 11688
		private bool _skipAllChildren;

		// Token: 0x04002DA9 RID: 11689
		private bool _skipchild;

		// Token: 0x04002DAA RID: 11690
		private bool _failed;

		// Token: 0x04002DAB RID: 11691
		private const int BeforeChild = 64;

		// Token: 0x04002DAC RID: 11692
		private const int AfterChild = 128;

		// Token: 0x04002DAD RID: 11693
		internal const int Beginning = 1;

		// Token: 0x04002DAE RID: 11694
		internal const int Bol = 2;

		// Token: 0x04002DAF RID: 11695
		internal const int Start = 4;

		// Token: 0x04002DB0 RID: 11696
		internal const int Eol = 8;

		// Token: 0x04002DB1 RID: 11697
		internal const int EndZ = 16;

		// Token: 0x04002DB2 RID: 11698
		internal const int End = 32;

		// Token: 0x04002DB3 RID: 11699
		internal const int Boundary = 64;

		// Token: 0x04002DB4 RID: 11700
		internal const int ECMABoundary = 128;
	}
}
