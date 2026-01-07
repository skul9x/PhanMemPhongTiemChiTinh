using System;

namespace NetSpell.SpellChecker.Dictionary
{
	// Token: 0x02000017 RID: 23
	public class Word : IComparable
	{
		// Token: 0x06000115 RID: 277 RVA: 0x00006ACC File Offset: 0x00005ACC
		public Word()
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00006B18 File Offset: 0x00005B18
		public Word(string text, string affixKeys, string phoneticCode)
		{
			this._text = text;
			this._AffixKeys = affixKeys;
			this._PhoneticCode = phoneticCode;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00006B78 File Offset: 0x00005B78
		public Word(string text, string affixKeys)
		{
			this._text = text;
			this._AffixKeys = affixKeys;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00006BD0 File Offset: 0x00005BD0
		public Word(string text)
		{
			this._text = text;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006C20 File Offset: 0x00005C20
		internal Word(string text, int index, int height)
		{
			this._text = text;
			this._index = index;
			this._height = height;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00006C80 File Offset: 0x00005C80
		internal Word(string text, int editDistance)
		{
			this._text = text;
			this._EditDistance = editDistance;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006CD8 File Offset: 0x00005CD8
		public int CompareTo(object obj)
		{
			return this.EditDistance.CompareTo(((Word)obj).EditDistance);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00006D08 File Offset: 0x00005D08
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00006D1C File Offset: 0x00005D1C
		public string AffixKeys
		{
			get
			{
				return this._AffixKeys;
			}
			set
			{
				this._AffixKeys = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00006D30 File Offset: 0x00005D30
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00006D44 File Offset: 0x00005D44
		public int Index
		{
			get
			{
				return this._index;
			}
			set
			{
				this._index = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00006D58 File Offset: 0x00005D58
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00006D6C File Offset: 0x00005D6C
		public string PhoneticCode
		{
			get
			{
				return this._PhoneticCode;
			}
			set
			{
				this._PhoneticCode = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00006D80 File Offset: 0x00005D80
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00006D94 File Offset: 0x00005D94
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00006DA8 File Offset: 0x00005DA8
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00006DBC File Offset: 0x00005DBC
		internal int EditDistance
		{
			get
			{
				return this._EditDistance;
			}
			set
			{
				this._EditDistance = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00006DD0 File Offset: 0x00005DD0
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00006DE4 File Offset: 0x00005DE4
		internal int Height
		{
			get
			{
				return this._height;
			}
			set
			{
				this._height = value;
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00006DF8 File Offset: 0x00005DF8
		public override string ToString()
		{
			return this._text;
		}

		// Token: 0x04000053 RID: 83
		private string _AffixKeys = "";

		// Token: 0x04000054 RID: 84
		private int _EditDistance = 0;

		// Token: 0x04000055 RID: 85
		private int _height = 0;

		// Token: 0x04000056 RID: 86
		private int _index = 0;

		// Token: 0x04000057 RID: 87
		private string _PhoneticCode = "";

		// Token: 0x04000058 RID: 88
		private string _text = "";
	}
}
